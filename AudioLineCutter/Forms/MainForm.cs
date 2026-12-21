using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AudioLineCutter.Audio;
using AudioLineCutter.Controls;
using AudioLineCutter.Core;

namespace AudioLineCutter.Forms
{
	public partial class MainForm : Form
	{
		private const string ProjectFilter = "AudioLineCutterプロジェクト (*.alcproj)|*.alcproj|すべてのファイル (*.*)|*.*";

		private sealed class DirectProgress<T> : IProgress<T>
		{
			private readonly Action<T> _action;
			public DirectProgress(Action<T> action) { _action = action; }
			public void Report(T value) { _action(value); }
		}

		private ProjectSession _session;
		private AudioDoc _doc;
		private int _fileIndex = -1;
		private int _currentLine;

		private readonly RangePlayer _player = new RangePlayer();
		private LineListForm _listForm;
		private MatchReviewForm _matchForm;
		private readonly MatchParams _matchParams = new MatchParams();

		private Guid _editingTakeId = Guid.Empty;
		private int _lineBeforeEdit = -1;

		private bool _syncingScroll;
		private bool _syncingCombo;
		private bool _userScrolling;
		private int _scrollScale = 1;

		private readonly string _initialProject;

		// 表示中の音声ファイルの、無音検出の結果
		private SilenceResult _silence;

		// アプリ全体の設定(波形の表示設定など)
		private readonly AppSettings _app = AppSettings.Load();

		// 文字起こし(バックグラウンドで実行する)
		private System.Threading.CancellationTokenSource _transcribeCts;
		private Task _transcribeTask;
		private bool _transcribing;
		private readonly StringBuilder _whisperLog = new StringBuilder();

		// セリフ内容の表示フォント(枠に収まるよう、長いセリフでは自動で小さくする)
		private Font _lineFont;
		private string _fitText;
		private Size _fitSize;

		public MainForm(string initialProjectPath)
		{
			InitializeComponent();
			WindowPlacement.Attach(this, "MainForm");
			waveform.ClickSelectMode = _app.ClickSelectMode;
			menuClickSelect.Checked = _app.ClickSelectMode;
			ApplyDisplay();
			menuMiddleClickPlay.Checked = _app.MiddleClickPlay;
			UpdateSpeedMenu();
			menuProposalLogEnable.Checked = _app.LogProposals;
			_initialProject = initialProjectPath;
			_player.Stopped += Player_Stopped;

			_listForm = new LineListForm();
			_listForm.Owner = this;
			_listForm.LineActivated += OnListLineActivated;
			_listForm.GoToTakeRequested += GoToTake;
			_listForm.PlayTakeRequested += PlayTake;
			_listForm.EditTakeRequested += StartEditing;
			_listForm.ExportSelectedRequested += ExportSelected;
			_listForm.ExportChangedRequested += ExportChanged;
			_listForm.MainKeyHandler = OnListMainKey;

			panelHeader.MouseWheel += MouseWheelSerf;

			UpdateHeader();
			UpdateMenus();
			UpdateTitle();
			UpdateStatusLabels();
		}

		private void MainForm_Shown(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(_initialProject) && File.Exists(_initialProject))
				OpenProject(_initialProject);
		}

		// ============================================================ 共通ユーティリティ

		private void ShowError(string message, Exception ex)
		{
			MessageBox.Show(this, message + "\n\n" + ex.Message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}

		private void ShowWarnings(string title, List<string> warnings)
		{
			StringBuilder sb = new StringBuilder();
			int n = Math.Min(15, warnings.Count);
			for (int i = 0; i < n; i++) sb.AppendLine(warnings[i]);
			if (warnings.Count > n) sb.AppendLine("…ほか " + (warnings.Count - n) + " 件");
			MessageBox.Show(this, sb.ToString(), title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}

		private void SetStatus(string message)
		{
			toolStripStatusLabelMessage.Text = message;
		}

		private LineEntry CurrentLine
		{
			get
			{
				if (_session == null || _session.Lines.Lines.Count == 0) return null;
				int i = Math.Max(0, Math.Min(_currentLine, _session.Lines.Lines.Count - 1));
				return _session.Lines.Lines[i];
			}
		}

		private int Rate
		{
			get { return _doc != null ? _doc.Info.SampleRate : 44100; }
		}

		private void UpdateTitle()
		{
			string name = "(プロジェクトなし)";
			if (_session != null)
			{
				name = _session.ProjectPath != null ? Path.GetFileName(_session.ProjectPath) : "(未保存)";
				if (_session.Dirty) name += " *";
			}
			Text = "AudioLineCutter - " + name;
		}

		private void UpdateMenus()
		{
			bool hasSession = _session != null;
			bool hasDoc = _doc != null;
			menuSave.Enabled = hasSession;
			menuSaveAs.Enabled = hasSession;
			menuAddAudio.Enabled = hasSession;
			menuRemoveAudio.Enabled = hasSession && hasDoc;
			menuOutputFolder.Enabled = hasSession;
			menuExport.Enabled = hasSession;
			menuExportChanged.Enabled = hasSession;
			menuExportSelected.Enabled = hasSession;
			menuExportCurrent.Enabled = hasSession;
			menuUpdateTake.Enabled = hasDoc;
			menuSilence.Enabled = hasSession;
			menuTranscribeStart.Enabled = hasDoc && !_transcribing;
			menuTranscribeStop.Enabled = _transcribing;
			menuTranscribeClear.Enabled = hasDoc && !_transcribing;
			menuMatchRun.Enabled = hasDoc;
			menuProposeRange.Enabled = hasDoc;
			menuMatchShow.Enabled = hasSession && _matchForm != null;
			menuNextCandidate.Enabled = hasDoc;
			menuPrevCandidate.Enabled = hasDoc;
			menuFitSelection.Enabled = hasDoc;
			menuUndo.Enabled = hasSession && _session.CanUndo;
			menuRedo.Enabled = hasSession && _session.CanRedo;
			menuClearSelection.Enabled = hasDoc;
			menuZoomIn.Enabled = hasDoc;
			menuZoomOut.Enabled = hasDoc;
			menuZoomFull.Enabled = hasDoc;
			menuGoTo.Enabled = hasDoc;
			menuAmpUp.Enabled = hasDoc;
			menuAmpDown.Enabled = hasDoc;
			menuLineList.Enabled = hasSession;
			menuPlayStop.Enabled = hasDoc;


			tsbPrevLine.Enabled = hasSession;
			tsbNextLine.Enabled = hasSession;
			toolStripComboBoxFile.Enabled = hasSession && _session.Audio.Count > 0;
		}

		private void UpdateStatusLabels()
		{
			// 位置(カーソル)
			if (_doc != null && waveform.CursorFrame >= 0)
				toolStripStatusLabelPos.Text = "位置: " + TimeFormat.Both(waveform.CursorFrame, Rate);
			else
				toolStripStatusLabelPos.Text = "位置: -";

			// 選択範囲
			if (_doc != null && waveform.HasSelection)
			{
				toolStripStatusLabelSel.Text = "選択: " + TimeFormat.Both(waveform.SelStart, Rate) + " ～ " +
					TimeFormat.Both(waveform.SelEnd, Rate) + "  長さ " + TimeFormat.Time(waveform.SelEnd - waveform.SelStart, Rate);
			}
			else
			{
				toolStripStatusLabelSel.Text = "選択なし";
			}

			// 形式・全長は、音声ファイルのコンボボックスに表示する(ステータスバーには、出さない)
			toolStripStatusLabelFormat.Text = "";
		}

		private void UpdateHeader()
		{
			if (_session == null)
			{
				labelVoice.Text = "プロジェクトがありません";
				labelLineText.Text = "[ファイル]メニューから、新規プロジェクトを作成するか、プロジェクトを開いてください。";
				labelProgress.Text = "";
				labelTakeInfo.Text = "";
				//labelHint.Text = "";
				FitLineText();
				return;
			}

			LineEntry line = CurrentLine;
			int count = _session.Lines.Lines.Count;
			labelVoice.Text = line.VoiceName;
			labelLineText.Text = line.Text;
			labelProgress.Text = (line.Index + 1) + " / " + count + "    割り当て済み " + _session.AssignedLineCount;

			IList<Take> takes = _session.TakesFor(line.VoiceName);
			if (_editingTakeId != Guid.Empty)
			{
				labelVoice.Text = "【範囲の編集中】 " + line.VoiceName;
				labelTakeInfo.ForeColor = Color.FromArgb(255, 200, 90);
				labelTakeInfo.Text = "波形上の選択範囲を調整して Enter で確定 / Esc で取り消し";
			}
			else if (takes.Count == 0)
			{
				labelTakeInfo.ForeColor = Color.FromArgb(150, 210, 255);
				labelTakeInfo.Text = "このセリフ: 未割り当て";
			}
			else
			{
				Take adopted = _session.AdoptedTake(line.VoiceName);
				labelTakeInfo.ForeColor = Color.FromArgb(255, 190, 90);
				labelTakeInfo.Text = "このセリフ: すでにテイクが " + takes.Count + " 件あります(採用: テイク" +
									 (takes.IndexOf(adopted) + 1) + ")。確定するとリテイクとして追加されます";
			}

			FitLineText();
		}

		/// <summary>
		/// セリフ内容を、ボイス名と同じ大きさ(20pt)で表示する。枠に収まらない長いセリフは、収まる大きさまで小さくする。
		/// </summary>
		private void FitLineText()
		{
			string text = labelLineText.Text;
			Size box = labelLineText.ClientSize;
			if (box.Width <= 8 || box.Height <= 8) return;
			if (_lineFont != null && text == _fitText && box == _fitSize) return;

			Font chosen = null;
			Size bounds = new Size(box.Width - 8, int.MaxValue);
			for (float size = 28f; size >= 11f; size -= 1f)
			{
				Font candidate = new Font("Yu Gothic UI", size);
				Size measured = TextRenderer.MeasureText(text, candidate, bounds, TextFormatFlags.WordBreak);
				if (measured.Height <= box.Height)
				{
					chosen = candidate;
					break;
				}
				if (size - 1f < 11f) chosen = candidate; // 最小サイズ(収まらない場合はこのまま)
				else candidate.Dispose();
			}

			Font old = _lineFont;
			_lineFont = chosen;
			labelLineText.Font = chosen;
			if (old != null) old.Dispose();
			_fitText = text;
			_fitSize = box;
		}

		private void labelLineText_SizeChanged(object sender, EventArgs e)
		{
			FitLineText();
		}

		private void SetCurrentLine(int index)
		{
			if (_session == null) return;
			int count = _session.Lines.Lines.Count;
			if (count == 0) return;
			if (index < 0) index = 0;
			if (index >= count) index = count - 1;
			_currentLine = index;
			_session.Data.CurrentLineIndex = index;
			UpdateHeader();
			if (_listForm != null) _listForm.SetCurrentLine(index);
		}

		private void MoveLine(int delta)
		{
			if (_session == null) return;
			if (_editingTakeId != Guid.Empty) CancelEditing();
			int target = _currentLine + delta;
			if (target >= _session.Lines.Lines.Count)
			{
				SetStatus("最後のセリフです。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}
			if (target < 0)
			{
				SetStatus("最初のセリフです。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}
			SetCurrentLine(target);

			OnListLineActivated(target);
		}

		// ============================================================ プロジェクト

		private bool ConfirmDiscard()
		{
			if (_session == null || !_session.Dirty) return true;
			DialogResult r = MessageBox.Show(this, "プロジェクトに未保存の変更があります。保存しますか?", "AudioLineCutter",
				MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
			if (r == DialogResult.Cancel) return false;
			if (r == DialogResult.Yes) return SaveProject();
			return true;
		}

		private void CaptureViewState()
		{
			if (_session == null) return;
			_session.Data.CurrentFileIndex = Math.Max(0, _fileIndex);
			_session.Data.CurrentLineIndex = _currentLine;
			if (_doc != null)
			{
				_session.Data.ViewStart = waveform.ViewStart;
				_session.Data.FramesPerPixel = waveform.FramesPerPixel;
			}
		}

		private bool SaveProject()
		{
			if (_session == null) return false;
			if (_session.ProjectPath == null) return SaveProjectAs();
			try
			{
				CaptureViewState();
				_session.Save(_session.ProjectPath);
				UpdateTitle();
				SetStatus("保存しました: " + _session.ProjectPath);
				return true;
			}
			catch (Exception ex)
			{
				ShowError("プロジェクトを保存できませんでした。", ex);
				return false;
			}
		}

		private bool SaveProjectAs()
		{
			if (_session == null) return false;
			using (SaveFileDialog sfd = new SaveFileDialog())
			{
				sfd.Title = "プロジェクトを保存";
				sfd.Filter = ProjectFilter;
				sfd.DefaultExt = "alcproj";
				sfd.AddExtension = true;
				if (_session.ProjectPath != null)
				{
					sfd.InitialDirectory = Path.GetDirectoryName(_session.ProjectPath);
					sfd.FileName = Path.GetFileName(_session.ProjectPath);
				}
				if (sfd.ShowDialog(this) != DialogResult.OK) return false;

				try
				{
					CaptureViewState();
					_session.Save(sfd.FileName);
					UpdateTitle();
					SetStatus("保存しました: " + sfd.FileName);
					return true;
				}
				catch (Exception ex)
				{
					ShowError("プロジェクトを保存できませんでした。", ex);
					return false;
				}
			}
		}

		private void NewProject()
		{
			if (!ConfirmDiscard()) return;

			string listPath;
			using (OpenFileDialog ofd = new OpenFileDialog())
			{
				ofd.Title = "セリフ一覧(一覧.txt)を選択";
				ofd.Filter = "テキストファイル (*.txt)|*.txt|すべてのファイル (*.*)|*.*";
				if (ofd.ShowDialog(this) != DialogResult.OK) return;
				listPath = ofd.FileName;
			}

			LineListData lines;
			try
			{
				lines = LineListLoader.Load(listPath);
			}
			catch (Exception ex)
			{
				ShowError("セリフ一覧を読み込めませんでした。", ex);
				return;
			}
			if (lines.Warnings.Count > 0) ShowWarnings("セリフ一覧の読み込みに関する警告", lines.Warnings);

			string projectPath;
			using (SaveFileDialog sfd = new SaveFileDialog())
			{
				sfd.Title = "プロジェクトファイルの保存先を指定";
				sfd.Filter = ProjectFilter;
				sfd.DefaultExt = "alcproj";
				sfd.AddExtension = true;
				sfd.InitialDirectory = Path.GetDirectoryName(listPath);
				sfd.FileName = Path.GetFileNameWithoutExtension(listPath) + ".alcproj";
				if (sfd.ShowDialog(this) != DialogResult.OK) return;
				projectPath = sfd.FileName;
			}

			ProjectSession s = ProjectSession.CreateNew(lines);
			try
			{
				s.Save(projectPath);
			}
			catch (Exception ex)
			{
				s.Dispose();
				ShowError("プロジェクトを保存できませんでした。", ex);
				return;
			}
			AttachSession(s);
			SetStatus("新規プロジェクトを作成しました。[ファイル]→[音声ファイルを追加]で、長尺の音声を読み込んでください。");
		}

		private void OpenProject(string path)
		{
			ProjectSession s;
			try
			{
				s = ProjectSession.Load(path, ResolveMissingFile);
			}
			catch (OperationCanceledException)
			{
				return;
			}
			catch (Exception ex)
			{
				ShowError("プロジェクトを開けませんでした。", ex);
				return;
			}
			AttachSession(s);
			if (s.LoadWarnings.Count > 0) ShowWarnings("プロジェクトの読み込みに関する警告", s.LoadWarnings);
			SetStatus("プロジェクトを開きました: " + path);
		}

		private string ResolveMissingFile(string kind, string lastKnownPath)
		{
			string name = string.IsNullOrEmpty(lastKnownPath) ? "" : Path.GetFileName(lastKnownPath);
			DialogResult r = MessageBox.Show(this,
				kind + "が見つかりません。\n" + lastKnownPath + "\n\n場所を指定しますか?",
				"ファイルが見つかりません", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (r != DialogResult.Yes) return null;

			using (OpenFileDialog ofd = new OpenFileDialog())
			{
				ofd.Title = kind + "の場所を指定: " + name;
				if (kind == "音声ファイル") ofd.Filter = "WAVファイル (*.wav)|*.wav|すべてのファイル (*.*)|*.*";
				else ofd.Filter = "テキストファイル (*.txt)|*.txt|すべてのファイル (*.*)|*.*";
				if (ofd.ShowDialog(this) != DialogResult.OK) return null;
				return ofd.FileName;
			}
		}

		private void AttachSession(ProjectSession s)
		{
			StopPlayback();
			CancelTranscriptionAndWait();
			_editingTakeId = Guid.Empty;
			_lineBeforeEdit = -1;

			waveform.SetDocument(null, true);
			overview.SetDocument(null);
			_doc = null;
			_silence = null;
			_fileIndex = -1;

			if (_session != null)
			{
				_session.Changed -= Session_Changed;
				_session.TranscriptChanged -= Session_TranscriptChanged;
				_session.Dispose();
			}
			if (_matchForm != null)
			{
				_matchForm.Dispose();
				_matchForm = null;
			}
			if (_inspectForm != null)
			{
				_inspectForm.Dispose();
				_inspectForm = null;
			}
			_session = s;
			RefreshTranscriptLane();
			_currentLine = 0;
			SyncSilenceMenus();

			if (s != null)
			{
				s.Changed += Session_Changed;
				s.TranscriptChanged += Session_TranscriptChanged;
				_listForm.SetSession(s);
				if (!_listForm.Visible)
				{
					_listForm.StartPosition = FormStartPosition.Manual;
					_listForm.Location = new Point(Math.Max(0, Left + 60), Math.Max(0, Top + 140));
					_listForm.Show(this);
				}
			}
			else
			{
				_listForm.SetSession(null);
			}

			RefreshFileCombo();
			if (s != null && s.Audio.Count > 0)
			{
				int idx = Math.Max(0, Math.Min(s.Data.CurrentFileIndex, s.Audio.Count - 1));
				ActivateFile(idx, true);
			}
			if (s != null) SetCurrentLine(s.Data.CurrentLineIndex);

			UpdateTitle();
			UpdateMenus();
			UpdateHeader();
			UpdateStatusLabels();
		}

		private void Session_Changed(object sender, EventArgs e)
		{
			_proposal = null;
			if (_editingTakeId != Guid.Empty && _session.FindTake(_editingTakeId) == null)
			{
				_editingTakeId = Guid.Empty;
				_lineBeforeEdit = -1;
			}
			UpdateMarks();
			if (_listForm != null) _listForm.RefreshAll();
			UpdateHeader();
			UpdateTitle();
			UpdateMenus();
		}

		// ============================================================ 音声ファイル

		private void RefreshFileCombo()
		{
			_syncingCombo = true;
			try
			{
				toolStripComboBoxFile.Items.Clear();
				if (_session != null)
				{
					for (int i = 0; i < _session.Audio.Count; i++)
					{
						AudioDoc ad = _session.Audio[i];
						string label = (i + 1) + ": " + ad.DisplayName;
						if (ad.Info != null)
							label += "   [" + ad.Info.FormatDescription + " / 全長 " + TimeFormat.Time(ad.Info.FrameCount, ad.Info.SampleRate) + "]";
						toolStripComboBoxFile.Items.Add(label);
					}
					if (_fileIndex >= 0 && _fileIndex < toolStripComboBoxFile.Items.Count)
						toolStripComboBoxFile.SelectedIndex = _fileIndex;
				}
			}
			finally
			{
				_syncingCombo = false;
			}
		}

		private bool ActivateFile(int index, bool restoreView)
		{
			if (_session == null || index < 0 || index >= _session.Audio.Count) return false;
			StopPlayback();

			AudioDoc doc = _session.Audio[index];
			if (doc.Peaks == null)
			{
				bool ok;
				try
				{
					ok = ProgressForm.Run(this, "波形を解析しています",
						doc.DisplayName + " の波形データを作成しています。\n長い音声では時間がかかりますが、2回目以降は短時間で開けます。",
						(progress, ct) => Task.Run(delegate
						{
							doc.EnsurePeaks(new DirectProgress<double>(delegate (double f)
							{
								progress.Report(new ProgressForm.ProgressInfo(f, (f * 100.0).ToString("0") + "%"));
							}), ct);
						}, ct));
				}
				catch (Exception ex)
				{
					ShowError("波形データを作成できませんでした。", ex);
					RefreshFileCombo();
					return false;
				}
				if (!ok)
				{
					RefreshFileCombo();
					return false;
				}
			}

			if (_editingTakeId != Guid.Empty && _fileIndex != index) ClearEditingSilently();

			_fileIndex = index;
			_doc = doc;
			_session.Data.CurrentFileIndex = index;

			waveform.SetDocument(doc, true);
			overview.SetDocument(doc);
			if (restoreView && _session.Data.FramesPerPixel > 0)
				waveform.SetView(_session.Data.ViewStart, _session.Data.FramesPerPixel);

			RefreshFileCombo();
			UpdateMarks();
			RecomputeSilence();
			RefreshTranscriptLane();
			UpdateScrollBar();
			UpdateMenus();
			UpdateStatusLabels();
			waveform.Focus();
			return true;
		}

		private void UpdateMarks()
		{
			List<TakeMark> marks = new List<TakeMark>();
			if (_session != null && _doc != null)
			{
				foreach (Take t in _session.Data.Takes)
				{
					if (t.FileIndex != _fileIndex) continue;
					IList<Take> takes = _session.TakesFor(t.Voice);
					bool adopted = ReferenceEquals(t, _session.AdoptedTake(t.Voice));

					string label = t.Voice; // ボイス名の全体を表示する
					if (takes.Count > 1)
						label += " T" + (takes.IndexOf(t) + 1) + (adopted ? "★" : "");

					TakeMark m = new TakeMark();
					m.Id = t.Id;
					m.Start = t.Start;
					m.End = t.End;
					m.Label = label;
					m.IsAdopted = adopted;
					marks.Add(m);
				}
			}
			waveform.SetMarks(marks);
			overview.SetMarks(marks);
		}

		private void AddAudioFiles()
		{
			if (_session == null) return;
			using (OpenFileDialog ofd = new OpenFileDialog())
			{
				ofd.Title = "長尺の音声ファイル(WAV)を選択";
				ofd.Filter = "WAVファイル (*.wav)|*.wav|すべてのファイル (*.*)|*.*";
				ofd.Multiselect = true;
				if (ofd.ShowDialog(this) != DialogResult.OK) return;

				int last = -1;
				foreach (string path in ofd.FileNames)
				{
					WavInfo info;
					try
					{
						info = WavParser.Parse(path);
					}
					catch (Exception ex)
					{
						ShowError(Path.GetFileName(path) + " を読み込めませんでした。", ex);
						continue;
					}
					last = _session.AddAudio(info);
				}
				RefreshFileCombo();
				if (last >= 0) ActivateFile(last, false);
			}
		}

		private void RemoveCurrentAudio()
		{
			if (_session == null || _doc == null) return;
			if (_transcribing)
			{
				MessageBox.Show(this, "文字起こしの実行中は、音声ファイルを外せません。先に、文字起こしを中止してください。",
					"音声ファイルを外す", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			int index = _fileIndex;
			foreach (Take t in _session.Data.Takes)
			{
				if (t.FileIndex == index)
				{
					MessageBox.Show(this, "この音声ファイルには、切り出し済みのテイクがあるため、プロジェクトから外せません。\n先にテイクを削除してください。",
						"音声ファイルを外す", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}
			}
			DialogResult r = MessageBox.Show(this, "「" + _doc.DisplayName + "」をプロジェクトから外します(ファイル自体は削除されません)。",
				"音声ファイルを外す", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
			if (r != DialogResult.OK) return;

			StopPlayback();
			waveform.SetDocument(null, true);
			overview.SetDocument(null);
			_doc = null;
			_silence = null;
			_fileIndex = -1;
			_session.RemoveAudio(index);
			RefreshFileCombo();
			if (_session.Audio.Count > 0) ActivateFile(Math.Min(index, _session.Audio.Count - 1), false);
			UpdateMenus();
			UpdateStatusLabels();
		}

		private void toolStripComboBoxFile_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (_syncingCombo || _session == null) return;
			int idx = toolStripComboBoxFile.SelectedIndex;
			if (idx >= 0 && idx != _fileIndex) ActivateFile(idx, false);
			waveform.Focus();
		}

		// ============================================================ 範囲の確定・編集

		private void ConfirmSelection(bool advance)
		{
			if (_session == null) return;
			if (_doc == null)
			{
				SetStatus("音声ファイルが読み込まれていません。");
				return;
			}
			if (!waveform.HasSelection)
			{
				SetStatus("範囲が指定されていません。波形上をドラッグして範囲を選んでください。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}

			long s = waveform.SelStart;
			long e = waveform.SelEnd;

			// 既存の範囲との重なりチェック(取り違え防止)
			Guid exclude = _editingTakeId;
			List<Take> overlaps = _session.FindOverlaps(_fileIndex, s, e, exclude);
			if (overlaps.Count > 0)
			{
				StringBuilder sb = new StringBuilder();
				sb.AppendLine("選択範囲が、次の既存の範囲と重なっています:");
				for (int i = 0; i < Math.Min(3, overlaps.Count); i++) sb.AppendLine("  " + overlaps[i].Voice);
				if (overlaps.Count > 3) sb.AppendLine("  …ほか " + (overlaps.Count - 3) + " 件");
				sb.AppendLine();
				sb.Append("このまま確定しますか?");
				DialogResult r = MessageBox.Show(this, sb.ToString(), "範囲の重なり", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
				if (r != DialogResult.Yes) return;
			}

			if (_editingTakeId != Guid.Empty)
			{
				_session.UpdateTakeRange(_editingTakeId, s, e);
				SetStatus("範囲を更新しました。");
				ClearEditingSilently();
				waveform.ClearSelection();
				RestoreLineAfterEdit();
				return;
			}

			LineEntry line = CurrentLine;
			if (line == null) return;

			ProposalLogEntry logEntry = BuildProposalLogEntry(s, e);
			_session.AddTake(line.VoiceName, _fileIndex, s, e);
			if (logEntry != null) WriteProposalLog(logEntry);
			int n = _session.TakesFor(line.VoiceName).Count;
			SetStatus("「" + line.VoiceName + "」に範囲を追加しました(テイク" + n + ", 長さ " + TimeFormat.Time(e - s, Rate) + ")");
			waveform.ClearSelection();
			waveform.CursorFrame = e; // 確定した範囲の終わりを基準位置にする(「次の候補」は、ここより後ろから探す)

			if (advance)
			{
				MoveLineAfterConfirm();
				if (_session.Data.Silence.AutoSelectNext) SelectCandidate(true);
				if (menuAutoPropose.Checked) ProposeRange(1);
			}
			else
			{
				UpdateHeader();
			}
		}

		/// <summary>
		/// Ctrl+Enter: 選択範囲を、「ひとつ前のセリフ」の追加のテイク(リテイク)として登録して、いまのセリフに戻る。
		/// (確定して次へ進んだあとで、直前のセリフの、録り直しだと気づいたとき用)
		/// </summary>
		private void ConfirmSelectionToPreviousLine()
		{
			if (_session == null) return;
			if (_doc == null)
			{
				SetStatus("音声ファイルが読み込まれていません。");
				return;
			}
			if (_editingTakeId != Guid.Empty)
			{
				SetStatus("範囲の編集中は、前のセリフへの追加はできません(Esc で、編集を取り消してください)。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}
			if (!waveform.HasSelection)
			{
				SetStatus("範囲が指定されていません。波形上をドラッグして範囲を選んでください。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}
			int original = _currentLine;
			int target = original - 1;
			if (target < 0)
			{
				SetStatus("最初のセリフです。前のセリフがありません。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}

			string voice = _session.Lines.Lines[target].VoiceName;
			int before = _session.TakesFor(voice).Count;

			SetCurrentLine(target);
			ConfirmSelection(false);
			bool added = _session.TakesFor(voice).Count > before;
			SetCurrentLine(original);

			if (added)
			{
				int n = _session.TakesFor(voice).Count;
				SetStatus("前のセリフ「" + voice + "」に、追加のテイク(テイク" + n + ")として登録しました。いまのセリフに戻りました。");
				if (_session.Data.Silence.AutoSelectNext) SelectCandidate(true);
				if (menuAutoPropose.Checked) ProposeRange(1);
			}
		}

		private void MoveLineAfterConfirm()
		{
			int target = _currentLine + 1;
			if (target >= _session.Lines.Lines.Count)
			{
				SetStatus("最後のセリフまで割り当てました。");
				UpdateHeader();
				return;
			}
			SetCurrentLine(target);
		}

		private void StartEditing(Take t)
		{
			if (_session == null || t == null) return;
			if (t.FileIndex != _fileIndex)
			{
				if (!ActivateFile(t.FileIndex, false)) return;
			}
			if (_editingTakeId == Guid.Empty) _lineBeforeEdit = _currentLine;
			_editingTakeId = t.Id;

			int li = _session.LineIndexOf(t.Voice);
			if (li >= 0) SetCurrentLine(li);
			waveform.SetSelection(t.Start, t.End);
			waveform.EnsureVisible(t.Start, t.End);
			UpdateHeader();
			waveform.Focus();
		}

		private void ClearEditingSilently()
		{
			_editingTakeId = Guid.Empty;
		}

		private void RestoreLineAfterEdit()
		{
			if (_lineBeforeEdit >= 0) SetCurrentLine(_lineBeforeEdit);
			_lineBeforeEdit = -1;
			UpdateHeader();
		}

		private void CancelEditing()
		{
			if (_editingTakeId == Guid.Empty) return;
			_editingTakeId = Guid.Empty;
			waveform.ClearSelection();
			RestoreLineAfterEdit();
			SetStatus("範囲の編集を取り消しました。");
		}

		// ============================================================ セリフ一覧との連携

		/// <summary>セリフ一覧の選択行が変わった: そのセリフを「いま指定するセリフ」にして、採用テイクがあれば、波形をそこへ移動する。</summary>
		private void OnListLineActivated(int lineIndex)
		{
			if (_session == null || lineIndex < 0 || lineIndex >= _session.Lines.Lines.Count) return;
			if (_editingTakeId != Guid.Empty) CancelEditing();
			SetCurrentLine(lineIndex);

			Take t = _session.AdoptedTake(_session.Lines.Lines[lineIndex].VoiceName);
			if (t != null) GoToTake(t);
		}

		private void GoToTake(Take t)
		{
			if (_session == null || t == null) return;
			if (t.FileIndex != _fileIndex)
			{
				if (!ActivateFile(t.FileIndex, false)) return;
			}
			waveform.EnsureVisible(t.Start, t.End);
		}

		private void PlayTake(Take t)
		{
			if (_session == null || t == null) return;
			if (t.FileIndex != _fileIndex)
			{
				if (!ActivateFile(t.FileIndex, false)) return;
			}
			ShowRangeKeepZoom(t.Start, t.End);
			StartPlay(t.Start, t.End);
		}

		// ============================================================ 再生

		private void TogglePlay()
		{
			if (_doc == null) return;
			if (_player.IsPlaying)
			{
				StopPlayback();
				return;
			}
			long s;
			long e;
			if (waveform.HasSelection)
			{
				s = waveform.SelStart;
				e = waveform.SelEnd;
			}
			else
			{
				s = waveform.CursorFrame >= 0 ? waveform.CursorFrame : waveform.ViewStart;
				e = _doc.Info.FrameCount;
			}
			StartPlay(s, e);
		}

		private void StartPlay(long start, long end)
		{
			if (_doc == null) return;
			try
			{
				_player.Play(_doc.Info, start, end, _app.PlaybackSpeed, _app.PitchHold);
				timerPlay.Start();
			}
			catch (Exception ex)
			{
				ShowError("再生できませんでした。", ex);
			}
		}

		// ============================================================ 再生速度

		private void menuSpeedItem_Click(object sender, EventArgs e)
		{
			ToolStripMenuItem item = sender as ToolStripMenuItem;
			if (item == null) return;
			double v;
			if (!double.TryParse(item.Tag as string, System.Globalization.NumberStyles.Float,
					System.Globalization.CultureInfo.InvariantCulture, out v)) return;
			SetPlaybackSpeed(v);
		}

		/// <summary>再生速度を、1.0～2.0倍の範囲で変える。再生中でも、すぐに反映される。</summary>
		private void SetPlaybackSpeed(double v)
		{
			if (v < 1.0) v = 1.0;
			if (v > 2.0) v = 2.0;
			_app.PlaybackSpeed = v;
			_app.Save();
			_player.SetSpeed(v);
			UpdateSpeedMenu();
			SetStatus("再生速度: " + v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + " 倍" +
					  (_app.PitchHold ? "" : "(音の高さも変わります)"));
		}

		private void menuPitchHold_Click(object sender, EventArgs e)
		{
			_app.PitchHold = menuPitchHold.Checked;
			_app.Save();
			_player.SetPitchHold(_app.PitchHold);
			SetStatus("速くしたときの、音の高さ: " + (_app.PitchHold ? "保つ" : "保たない(速くした分、高くなる)"));
		}

		private void ChangePlaybackSpeed(double delta)
		{
			double v = Math.Round((_app.PlaybackSpeed + delta) * 10.0) / 10.0;
			SetPlaybackSpeed(v);
		}

		private void UpdateSpeedMenu()
		{
			double v = _app.PlaybackSpeed;
			if (v < 1.0) v = 1.0;
			if (v > 2.0) v = 2.0;
			foreach (ToolStripItem item in menuPlaySpeed.DropDownItems)
			{
				ToolStripMenuItem mi = item as ToolStripMenuItem;
				if (mi == null) continue;
				double tag;
				if (double.TryParse(mi.Tag as string, System.Globalization.NumberStyles.Float,
						System.Globalization.CultureInfo.InvariantCulture, out tag))
					mi.Checked = Math.Abs(v - tag) < 0.001;
			}
			menuPitchHold.Checked = _app.PitchHold;
			toolStripStatusLabelSpeed.Text = "再生速度 " + v.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture) + " 倍";
		}

		private void StopPlayback()
		{
			timerPlay.Stop();
			_player.Stop();
			waveform.PlayFrame = -1;
		}

		private void Player_Stopped(object sender, EventArgs e)
		{
			timerPlay.Stop();
			waveform.PlayFrame = -1;
		}

		private void timerPlay_Tick(object sender, EventArgs e)
		{
			long f = _player.PositionFrame;
			if (f < 0) return;
			waveform.PlayFrame = f;

			long viewEnd = waveform.ViewStart + waveform.ViewFrames;
			if (f < waveform.ViewStart || f > viewEnd - waveform.ViewFrames / 20)
				waveform.ScrollToFrame(f - waveform.ViewFrames / 10);
		}

		// ============================================================ 書き出し

		private string ChooseOutputFolder()
		{
			using (FolderBrowserDialog fbd = new FolderBrowserDialog())
			{
				fbd.Description = "切り出した音声の出力先フォルダを選択";
				fbd.UseDescriptionForTitle = true;
				if (!string.IsNullOrEmpty(_session.Data.OutputFolder) && Directory.Exists(_session.Data.OutputFolder))
					fbd.SelectedPath = _session.Data.OutputFolder;
				if (fbd.ShowDialog(this) != DialogResult.OK) return null;
				_session.SetOutputFolder(fbd.SelectedPath);
				return fbd.SelectedPath;
			}
		}

		private void ExportAll()
		{
			ExportVoices("すべてのセリフ", null);
		}

		/// <summary>前回の書き出し以降に、範囲や採用を変更した(または、まだ書き出していない)セリフだけを書き出す。</summary>
		private void ExportChanged()
		{
			if (_session == null) return;
			HashSet<string> set = new HashSet<string>();
			foreach (LineEntry l in _session.Lines.Lines)
			{
				if (_session.GetExportStatus(l.VoiceName) == ExportStatus.Pending) set.Add(l.VoiceName);
			}
			if (set.Count == 0)
			{
				MessageBox.Show(this, "前回の書き出し以降に変更されたセリフはありません。", "変更分だけ書き出し",
					MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			ExportVoices("変更分のみ(" + set.Count + " セリフ)", set);
		}

		/// <summary>指定したボイス名のセリフだけを書き出す。</summary>
		private void ExportSelected(List<string> voices)
		{
			if (_session == null) return;
			if (voices == null || voices.Count == 0)
			{
				MessageBox.Show(this, "セリフ一覧で、書き出したいセリフを選択してください。\n(Ctrl / Shift を押しながらクリックすると、複数選択できます)",
					"選択したセリフだけ書き出し", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			HashSet<string> set = new HashSet<string>();
			int noTake = 0;
			foreach (string v in voices)
			{
				if (_session.TakesFor(v).Count > 0) set.Add(v);
				else noTake++;
			}
			if (set.Count == 0)
			{
				MessageBox.Show(this, "選択したセリフには、切り出し範囲がありません。", "選択したセリフだけ書き出し",
					MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			string label = "選択したセリフ(" + set.Count + " セリフ)";
			if (noTake > 0) label += "  ※範囲のない " + noTake + " 件は除く";
			ExportVoices(label, set);
		}

		/// <param name="voices">書き出すセリフのボイス名。nullなら、すべて。</param>
		private void ExportVoices(string scopeLabel, HashSet<string> voices)
		{
			if (_session == null) return;
			if (_session.Data.Takes.Count == 0)
			{
				MessageBox.Show(this, "書き出す範囲がまだありません。", "書き出し", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			string outDir = _session.Data.OutputFolder;
			if (string.IsNullOrEmpty(outDir) || !Directory.Exists(outDir))
			{
				outDir = ChooseOutputFolder();
				if (outDir == null) return;
			}

			List<ExportItem> plan;
			try
			{
				plan = _session.BuildExportPlan(outDir, voices);
			}
			catch (InvalidOperationException ex)
			{
				MessageBox.Show(this, ex.Message, "書き出しできません", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			if (plan.Count == 0)
			{
				MessageBox.Show(this, "書き出し対象のテイクがありません。", "書き出し", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			int adoptedCount = 0;
			int existing = 0;
			Dictionary<string, int> plannedByVoice = new Dictionary<string, int>();
			foreach (ExportItem item in plan)
			{
				if (item.IsAdopted) adoptedCount++;
				if (File.Exists(item.Path)) existing++;
				int n;
				plannedByVoice.TryGetValue(item.Take.Voice, out n);
				plannedByVoice[item.Take.Voice] = n + 1;
			}

			string summary = "次のとおり書き出します。\n\n" +
							 "対象: " + scopeLabel + "\n" +
							 "出力先: " + outDir + "\n" +
							 "ファイル数: " + plan.Count + "(採用テイク " + adoptedCount + " / リテイク(_take付き) " + (plan.Count - adoptedCount) + ")\n";
			if (voices == null && _session.OrphanTakeCount > 0)
				summary += "※セリフ一覧にないボイス名のテイク " + _session.OrphanTakeCount + " 件は書き出されません。\n";
			DialogResult confirm = MessageBox.Show(this, summary, "書き出しの確認", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
			if (confirm != DialogResult.OK) return;

			bool overwrite = true;
			if (existing > 0)
			{
				DialogResult r = MessageBox.Show(this,
					"出力先に、同じ名前のファイルが " + existing + " 件あります。\n\n" +
					"[はい]  上書きする\n[いいえ]  既存のファイルはスキップする\n[キャンセル]  書き出しを中止する",
					"同名ファイルの扱い", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
				if (r == DialogResult.Cancel) return;
				overwrite = r == DialogResult.Yes;
			}

			int written = 0;
			int skipped = 0;
			List<string> errors = new List<string>();
			Dictionary<string, int> doneByVoice = new Dictionary<string, int>();
			bool completed;
			try
			{
				Directory.CreateDirectory(outDir);
				completed = ProgressForm.Run(this, "書き出し中", "音声ファイルを書き出しています...",
					(progress, ct) => Task.Run(delegate
					{
						for (int i = 0; i < plan.Count; i++)
						{
							ct.ThrowIfCancellationRequested();
							ExportItem item = plan[i];
							progress.Report(new ProgressForm.ProgressInfo((double)i / plan.Count, (i + 1) + " / " + plan.Count + "  " + item.FileName));

							if (File.Exists(item.Path) && !overwrite)
							{
								skipped++;
								continue;
							}
							try
							{
								WavExporter.ExportRange(item.Doc.Info, item.Take.Start, item.Take.End, item.Path);
								written++;
								int done;
								doneByVoice.TryGetValue(item.Take.Voice, out done);
								doneByVoice[item.Take.Voice] = done + 1;
							}
							catch (Exception ex)
							{
								errors.Add(item.FileName + ": " + ex.Message);
							}
						}
						progress.Report(new ProgressForm.ProgressInfo(1.0, "完了"));
					}, ct));
			}
			catch (Exception ex)
			{
				ShowError("書き出し中にエラーが発生しました。", ex);
				return;
			}

			// すべてのテイクを書き出せたセリフだけを、「書き出し済み」として記録する(中止・スキップ・失敗したセリフは、記録しない)
			List<string> doneVoices = new List<string>();
			foreach (KeyValuePair<string, int> kv in plannedByVoice)
			{
				int d;
				if (doneByVoice.TryGetValue(kv.Key, out d) && d == kv.Value) doneVoices.Add(kv.Key);
			}
			if (doneVoices.Count > 0) _session.MarkExported(doneVoices, outDir);

			StringBuilder sb = new StringBuilder();
			sb.AppendLine(completed ? "書き出しが完了しました。" : "書き出しを中止しました。");
			sb.AppendLine("書き出し: " + written + " 件");
			if (skipped > 0) sb.AppendLine("スキップ: " + skipped + " 件");
			if (errors.Count > 0)
			{
				sb.AppendLine("失敗: " + errors.Count + " 件");
				for (int i = 0; i < Math.Min(8, errors.Count); i++) sb.AppendLine("  " + errors[i]);
			}
			MessageBox.Show(this, sb.ToString(), "書き出し結果", MessageBoxButtons.OK,
				errors.Count > 0 || !completed ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
			SetStatus("書き出し: " + written + " 件" + (errors.Count > 0 ? "(失敗 " + errors.Count + " 件)" : ""));
		}

		// ============================================================ 波形の表示設定

		private void ApplyDisplay()
		{
			DisplaySettings d = _app.Display;
			waveform.ApplyDisplay(d);
			overview.ApplyDisplay(d);

			// 波形の上のツールバー: 表示のOn/Off と、色の見本(凡例)
			tsbShowAdopted.Checked = d.ShowAdoptedTakes;
			tsbShowOther.Checked = d.ShowOtherTakes;
			tsbShowCut.Checked = d.ShowCandidateCut;
			tsbShowSpeech.Checked = d.ShowCandidateSpeech;
			tsbShowLabels.Checked = d.ShowTakeLabels;
			tsbShowTranscript.Checked = d.ShowTranscript;
			transcriptLane.Visible = d.ShowTranscript;
			transcriptLane.ApplyDisplay(d);
			SetSwatchImage(tsbShowTranscript, d.TranscriptColor);
			SetSwatchImage(tsbShowAdopted, d.AdoptedColor);
			SetSwatchImage(tsbShowOther, d.OtherColor);
			SetSwatchImage(tsbShowCut, d.CandidateCutColor);
			SetSwatchImage(tsbShowSpeech, d.CandidateSpeechColor);
		}

		/// <summary>ツールバーのボタンに、その範囲の色を示す、小さな四角い見本を付ける。</summary>
		private static void SetSwatchImage(ToolStripButton button, int rgb)
		{
			Bitmap bmp = new Bitmap(14, 14);
			using (Graphics g = Graphics.FromImage(bmp))
			{
				using (SolidBrush b = new SolidBrush(ColorUtil.FromRgb(rgb, 255)))
					g.FillRectangle(b, 0, 0, 14, 14);
				using (Pen p = new Pen(Color.FromArgb(120, 120, 120)))
					g.DrawRectangle(p, 0, 0, 13, 13);
			}
			Image old = button.Image;
			button.Image = bmp;
			if (old != null) old.Dispose();
		}

		private void OnDisplayToggled()
		{
			ApplyDisplay();
			_app.Save();
		}

		private void tsbShowAdopted_Click(object sender, EventArgs e)
		{
			_app.Display.ShowAdoptedTakes = tsbShowAdopted.Checked;
			OnDisplayToggled();
		}

		private void tsbShowOther_Click(object sender, EventArgs e)
		{
			_app.Display.ShowOtherTakes = tsbShowOther.Checked;
			OnDisplayToggled();
		}

		private void tsbShowCut_Click(object sender, EventArgs e)
		{
			_app.Display.ShowCandidateCut = tsbShowCut.Checked;
			OnDisplayToggled();
		}

		private void tsbShowSpeech_Click(object sender, EventArgs e)
		{
			_app.Display.ShowCandidateSpeech = tsbShowSpeech.Checked;
			OnDisplayToggled();
		}

		private void tsbShowLabels_Click(object sender, EventArgs e)
		{
			_app.Display.ShowTakeLabels = tsbShowLabels.Checked;
			OnDisplayToggled();
		}

		private void tsbShowTranscript_Click(object sender, EventArgs e)
		{
			_app.Display.ShowTranscript = tsbShowTranscript.Checked;
			OnDisplayToggled();
		}

		/// <summary>数字キー(1～5)で、各種範囲の表示を切り替える。</summary>
		private void ToggleDisplay(int number)
		{
			DisplaySettings d = _app.Display;
			switch (number)
			{
				case 1: d.ShowAdoptedTakes = !d.ShowAdoptedTakes; break;
				case 2: d.ShowOtherTakes = !d.ShowOtherTakes; break;
				case 3: d.ShowCandidateCut = !d.ShowCandidateCut; break;
				case 4: d.ShowCandidateSpeech = !d.ShowCandidateSpeech; break;
				case 5: d.ShowTakeLabels = !d.ShowTakeLabels; break;
				case 6: d.ShowTranscript = !d.ShowTranscript; break;
				default: return;
			}
			OnDisplayToggled();
		}

		private void menuDisplaySettings_Click(object sender, EventArgs e)
		{
			DisplaySettings original = _app.Display.Clone();
			bool ok;
			DisplaySettings result = null;
			using (DisplaySettingsForm f = new DisplaySettingsForm(original, delegate (DisplaySettings d)
			{
				_app.Display.CopyFrom(d);
				ApplyDisplay();
			}))
			{
				ok = f.ShowDialog(this) == DialogResult.OK;
				if (ok) result = f.Result;
			}

			if (ok)
			{
				_app.Display.CopyFrom(result);
				ApplyDisplay();
				_app.Save();
				SetStatus("波形の表示設定を保存しました。");
			}
			else
			{
				_app.Display.CopyFrom(original);
				ApplyDisplay();
			}
		}

		// ============================================================ 文字起こし(whisper.cpp)

		/// <summary>画面がまだ有効なときだけ、UIスレッドで処理を実行する(別スレッドからの通知用)。</summary>
		private void PostToUi(Action action)
		{
			try
			{
				if (!IsDisposed && IsHandleCreated) BeginInvoke(action);
			}
			catch (InvalidOperationException)
			{
				// ObjectDisposedException(画面が閉じられたあと)も、InvalidOperationException の派生なので、ここで受ける
			}
		}

		private void AppendWhisperLog(string message)
		{
			_whisperLog.Append(DateTime.Now.ToString("HH:mm:ss")).Append("  ").AppendLine(message);
			if (_whisperLog.Length > 200000) _whisperLog.Remove(0, _whisperLog.Length - 150000);
		}

		private void UpdateTranscribeStatus(string text)
		{
			toolStripStatusLabelTranscribe.Text = text;
		}

		private void RefreshTranscriptLane()
		{
			if (_session != null && _doc != null)
				transcriptLane.SetSegments(_session.TranscriptOf(_fileIndex));
			else
				transcriptLane.SetSegments(null);
			transcriptLane.SetView(waveform.ViewStart, waveform.FramesPerPixel);
		}

		private void Session_TranscriptChanged(object sender, int fileIndex)
		{
			if (fileIndex == _fileIndex) RefreshTranscriptLane();
			UpdateTitle();
		}

		private bool ShowWhisperSettings()
		{
			using (WhisperSettingsForm f = new WhisperSettingsForm(_app.Whisper))
			{
				if (f.ShowDialog(this) != DialogResult.OK) return false;
				_app.Whisper = f.GetSettings();
				_app.Save();
				return true;
			}
		}

		private void menuWhisperSettings_Click(object sender, EventArgs e)
		{
			ShowWhisperSettings();
		}

		private void menuTranscribeStart_Click(object sender, EventArgs e)
		{
			StartTranscription();
		}

		private void menuTranscribeStop_Click(object sender, EventArgs e)
		{
			if (_transcribing && _transcribeCts != null)
			{
				UpdateTranscribeStatus("文字起こし: 中止しています...");
				_transcribeCts.Cancel();
			}
		}

		private void menuTranscribeClear_Click(object sender, EventArgs e)
		{
			if (_session == null || _doc == null || _transcribing) return;
			DialogResult r = MessageBox.Show(this,
				"「" + _doc.DisplayName + "」の書き起こしを、すべて消去します。\n(音声ファイルや、切り出し範囲は、変更されません)",
				"書き起こしの消去", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
			if (r != DialogResult.OK) return;
			_session.ClearTranscript(_fileIndex);
			UpdateTranscribeStatus("");
			SetStatus("書き起こしを消去しました。");
		}

		private void menuTranscribeLog_Click(object sender, EventArgs e)
		{
			using (TextViewForm f = new TextViewForm("文字起こしのログ", _whisperLog.Length > 0 ? _whisperLog.ToString() : "(まだ、ログはありません)"))
			{
				f.ShowDialog(this);
			}
		}

		private void transcriptLane_SegmentDoubleClicked(object sender, TranscriptSegment seg)
		{
			if (_doc == null) return;
			waveform.SetSelection(seg.Start, seg.End);
			SetStatus("書き起こしの区間を、選択範囲にしました。F キーで、前後の無音を、トリミングできます。");
		}

		/// <summary>表示中の音声ファイルの文字起こしを、バックグラウンドで開始する(途中まで済んでいれば、続きから再開する)。</summary>
		private void StartTranscription()
		{
			if (_session == null || _doc == null)
			{
				SetStatus("先に、音声ファイルを読み込んでください。");
				return;
			}
			if (_transcribing)
			{
				MessageBox.Show(this, "すでに、文字起こしを実行中です。", "文字起こし", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			string problem = WhisperRunner.Validate(_app.Whisper);
			if (problem != null)
			{
				MessageBox.Show(this, problem + "\n\n文字起こしの設定を開きます。", "文字起こし", MessageBoxButtons.OK, MessageBoxIcon.Information);
				if (!ShowWhisperSettings()) return;
				problem = WhisperRunner.Validate(_app.Whisper);
				if (problem != null)
				{
					MessageBox.Show(this, problem, "文字起こし", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
			}

			ProjectSession session = _session;
			AudioDoc doc = _doc;
			int fileIndex = _fileIndex;
			long total = doc.Info.FrameCount;
			long upTo = session.TranscribedUpTo(fileIndex);

			if (upTo >= total - doc.Info.SampleRate)
			{
				DialogResult r = MessageBox.Show(this,
					"この音声ファイルは、最後まで文字起こし済みです。\n最初からやり直しますか?(いまの書き起こしは、消去されます)",
					"文字起こし", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (r != DialogResult.Yes) return;
				session.ClearTranscript(fileIndex);
				upTo = 0;
			}
			else if (upTo > 0)
			{
				SetStatus("文字起こしを、" + TimeFormat.Time(upTo, doc.Info.SampleRate) + " から再開します。");
			}

			doc.EnsureAnalyzer(); // 区切り位置の決定と、無音区間の判定に使う(波形データができたあとなので、すぐ終わる)

			WhisperSettings st = _app.Whisper.Clone();
			long startFrame = upTo;
			int rate = doc.Info.SampleRate;

			_transcribeCts = new System.Threading.CancellationTokenSource();
			System.Threading.CancellationToken ct = _transcribeCts.Token;
			_transcribing = true;
			AppendWhisperLog("--- 文字起こしを開始: " + doc.DisplayName + "(" + TimeFormat.Time(startFrame, rate) + " から)---");
			UpdateTranscribeStatus("文字起こし: 準備中...");
			UpdateMenus();

			_transcribeTask = Task.Run(delegate
			{
				Exception error = null;
				bool canceled = false;
				try
				{
					WhisperRunner.Run(st, doc, startFrame,
						delegate (ChunkResult cr)
						{
							PostToUi(delegate { OnTranscriptionChunk(session, fileIndex, rate, cr); });
						},
						delegate (string message)
						{
							PostToUi(delegate { AppendWhisperLog(message); });
						},
						ct);
				}
				catch (OperationCanceledException)
				{
					canceled = true;
				}
				catch (Exception ex)
				{
					error = ex;
				}
				PostToUi(delegate { OnTranscriptionFinished(session, canceled, error); });
			});
		}

		private void OnTranscriptionChunk(ProjectSession session, int fileIndex, int rate, ChunkResult cr)
		{
			if (!ReferenceEquals(session, _session) || fileIndex >= session.Audio.Count) return;
			session.AppendTranscript(fileIndex, cr.Segments, cr.End);
			UpdateTranscribeStatus("文字起こし: " + (cr.Index + 1) + " / " + cr.Count + " 区間(" + TimeFormat.Time(cr.End, rate) + " まで)");
		}

		private void OnTranscriptionFinished(ProjectSession session, bool canceled, Exception error)
		{
			if (_transcribeCts != null)
			{
				_transcribeCts.Dispose();
				_transcribeCts = null;
			}
			_transcribeTask = null;
			_transcribing = false;
			UpdateMenus();

			if (!ReferenceEquals(session, _session)) return;

			if (error != null)
			{
				AppendWhisperLog("エラー: " + error.Message);
				UpdateTranscribeStatus("文字起こし: エラーで停止しました");
				MessageBox.Show(this, "文字起こしが、エラーで停止しました。\nここまでの結果は、保存されています(続きから再開できます)。\n\n" + error.Message,
					"文字起こし", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			else if (canceled)
			{
				AppendWhisperLog("中止しました。");
				UpdateTranscribeStatus("文字起こし: 中止しました(続きから再開できます)");
			}
			else
			{
				AppendWhisperLog("完了しました。");
				UpdateTranscribeStatus("文字起こし: 完了");
				SetStatus("文字起こしが完了しました。");
			}
		}

		/// <summary>実行中の文字起こしを中止し、終わるまで少し待つ(プロジェクトを切り替えるときや、終了時に使う)。</summary>
		private void CancelTranscriptionAndWait()
		{
			if (!_transcribing) return;
			try
			{
				if (_transcribeCts != null) _transcribeCts.Cancel();
				if (_transcribeTask != null) _transcribeTask.Wait(5000);
			}
			catch (AggregateException) { }
			catch (OperationCanceledException) { }

			if (_transcribeCts != null)
			{
				_transcribeCts.Dispose();
				_transcribeCts = null;
			}
			_transcribeTask = null;
			_transcribing = false;
			UpdateTranscribeStatus("");
		}

		// ============================================================ セリフ一覧との照合

		private void EnsureMatchForm()
		{
			if (_matchForm != null) return;
			_matchForm = new MatchReviewForm();
			_matchForm.Owner = this;
			_matchForm.ItemSelected += OnMatchItemSelected;
			_matchForm.PlayRequested += OnMatchPlayRequested;
			_matchForm.RerunRequested += OnMatchRerunRequested;
			_matchForm.ApplyRequested += OnMatchApplyRequested;
			_matchForm.MainKeyHandler = OnMatchMainKey;
		}

		private void menuMatchRun_Click(object sender, EventArgs e)
		{
			_matchParams.IgnoreExisting = false;
			RunMatch(true);
		}

		// ============================================================ 確定したテイクの検品

		private InspectionForm _inspectForm;

		private void menuInspect_Click(object sender, EventArgs e)
		{
			RunInspection();
		}

		private void RunInspection()
		{
			if (_session == null) return;

			List<InspectionItem> items;
			string note;
			Cursor previous = Cursor.Current;
			Cursor.Current = Cursors.WaitCursor;
			try
			{
				string readingNote;
				ReadingConverter reader = GetReadingConverter(out readingNote);
				items = TakeInspector.Inspect(_session, _doc != null ? Rate : 44100, reader, out note);
				if (readingNote.Length > 0) note = readingNote;
			}
			catch (Exception ex)
			{
				ShowError("検品に失敗しました。", ex);
				return;
			}
			finally
			{
				Cursor.Current = previous;
			}

			string[] names = new string[_session.Data.Audio.Count];
			for (int i = 0; i < names.Length; i++)
			{
				string p = _session.Data.Audio[i].AbsolutePath;
				names[i] = string.IsNullOrEmpty(p) ? "" : System.IO.Path.GetFileName(p);
			}

			if (_inspectForm == null)
			{
				_inspectForm = new InspectionForm();
				_inspectForm.Owner = this;
				_inspectForm.ItemSelected += OnInspectionItemSelected;
				_inspectForm.RecheckRequested += RunInspection;
				_inspectForm.MainKeyHandler = OnMatchMainKey;
			}
			_inspectForm.SetItems(items, names, _doc != null ? Rate : 44100, note);
			if (!_inspectForm.Visible)
			{
				_inspectForm.StartPosition = FormStartPosition.Manual;
				_inspectForm.Location = new Point(Math.Max(0, Left + 30), Math.Max(0, Top + 80));
				_inspectForm.Show(this);
			}
			_inspectForm.BringToFront();
			SetStatus("検品しました。確認したほうがよい点: " + items.Count + " 件");
		}

		private void OnInspectionItemSelected(InspectionItem item)
		{
			if (_session == null || item == null) return;
			if (_editingTakeId != Guid.Empty) CancelEditing();

			Take take = null;
			if (item.TakeId != Guid.Empty)
			{
				foreach (Take t in _session.Data.Takes)
				{
					if (t.Id == item.TakeId)
					{
						take = t;
						break;
					}
				}
			}
			if (take != null)
			{
				if (take.FileIndex != _fileIndex)
				{
					if (!ActivateFile(take.FileIndex, false)) return;
				}
				waveform.SetSelection(take.Start, take.End);
				ShowRangeKeepZoom(take.Start, take.End);
			}
			if (item.LineIndex >= 0) SetCurrentLine(item.LineIndex);
		}

		// ============================================================ 範囲案の採用ログ

		private void menuProposalLogShow_Click(object sender, EventArgs e)
		{
			using (ProposalLogForm f = new ProposalLogForm())
			{
				f.ShowDialog(this);
			}
		}

		private void menuProposalLogEnable_Click(object sender, EventArgs e)
		{
			_app.LogProposals = menuProposalLogEnable.Checked;
			_app.Save();
			SetStatus("範囲案の採用ログ: " + (_app.LogProposals ? "記録する" : "記録しない"));
		}

		private static long OverlapFrames(long a0, long a1, long b0, long b1)
		{
			long o = Math.Min(a1, b1) - Math.Max(a0, b0);
			return o > 0 ? o : 0;
		}

		/// <summary>
		/// 範囲を確定する直前に、範囲案の状況(案を出していたか、どの案を使ったか、手直ししたか)を、記録用にまとめる。
		/// (確定すると、案の情報は消えるため、確定する前に呼ぶ)
		/// </summary>
		private ProposalLogEntry BuildProposalLogEntry(long s, long e)
		{
			if (!_app.LogProposals || _session == null || _doc == null) return null;
			LineEntry line = CurrentLine;
			if (line == null) return null;

			int rate = Math.Max(1, Rate);
			ProposalLogEntry en = new ProposalLogEntry();
			en.Time = DateTime.Now;
			en.Project = string.IsNullOrEmpty(_session.ProjectPath) ? "" : System.IO.Path.GetFileNameWithoutExtension(_session.ProjectPath);
			en.FileIndex = _fileIndex;
			en.Voice = line.VoiceName;
			en.LineNumber = _currentLine + 1;
			en.StartSec = (double)s / rate;
			en.EndSec = (double)e / rate;
			en.UsedReading = _proposal != null && _proposal.UsedReading;

			bool has = _proposal != null && _proposalLine == _currentLine && _proposalFile == _fileIndex;
			if (!has)
			{
				en.Outcome = "案の提示なし";
				return en;
			}

			List<RangeProposal> list = _proposal.Proposals;
			en.ProposalCount = list.Count;
			if (list.Count == 0)
			{
				en.Outcome = "案なし";
				return en;
			}

			RangeProposal first = list[0];
			en.FirstScore = first.Score;
			en.FirstTextScore = first.TextScore;
			en.FirstKind = first.Kind;
			en.FirstNote = first.Note;
			en.StartDiffSec = (double)(s - first.Start) / rate;
			en.EndDiffSec = (double)(e - first.End) / rate;
			en.ShownIndex = _proposalIndex + 1;

			long tol = (long)Math.Round(0.05 * rate);
			int exact = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (Math.Abs(s - list[i].Start) <= tol && Math.Abs(e - list[i].End) <= tol)
				{
					exact = i;
					break;
				}
			}
			if (exact >= 0)
			{
				en.Outcome = "採用";
				en.AdoptedIndex = exact + 1;
				return en;
			}

			// 表示していた案を基に、手直ししたか(重なりが、半分以上)
			int based = -1;
			int shownIdx = Math.Min(Math.Max(_proposalIndex, 0), list.Count - 1);
			long len = Math.Max(1L, e - s);
			RangeProposal shown = list[shownIdx];
			long ov = OverlapFrames(s, e, shown.Start, shown.End);
			if (ov * 2 >= Math.Max(len, shown.End - shown.Start)) based = shownIdx;
			if (based < 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					long o = OverlapFrames(s, e, list[i].Start, list[i].End);
					if (o * 2 >= Math.Max(len, list[i].End - list[i].Start))
					{
						based = i;
						break;
					}
				}
			}
			if (based >= 0)
			{
				en.Outcome = "手直し";
				en.AdoptedIndex = based + 1;
			}
			else
			{
				en.Outcome = "別の範囲";
			}
			return en;
		}

		private void WriteProposalLog(ProposalLogEntry entry)
		{
			try
			{
				ProposalLog.Append(entry);
			}
			catch (Exception)
			{
				// ログに書けなくても、作業は、止めない
			}
		}

		// ============================================================ 範囲案の提示(テスト機能)

		private ReadingConverter _reading;
		private string _readingKey = "";

		/// <summary>
		/// 読み仮名の変換(MeCab)を返す。設定がオフ、または、設定に問題があるときは null(note に、理由を入れる)。
		/// 設定が変わらない間は、同じものを使い回す(変換した結果を、覚えているため)。
		/// </summary>
		private ReadingConverter GetReadingConverter(out string note)
		{
			note = "";
			ReadingSettings rs = _app.Reading;
			if (rs == null || !rs.Enabled)
			{
				_reading = null;
				_readingKey = "";
				return null;
			}
			string problem = ReadingConverter.Validate(rs);
			if (problem != null)
			{
				note = "読み仮名の設定に問題があるため、文字のまま処理しました: " + problem;
				return null;
			}
			string key = rs.Key();
			if (_reading == null || !string.Equals(_readingKey, key, StringComparison.Ordinal))
			{
				try
				{
					_reading = new ReadingConverter(rs);
					_readingKey = key;
				}
				catch (Exception ex)
				{
					_reading = null;
					_readingKey = "";
					note = "読み仮名の準備に失敗したため、文字のまま処理しました: " + ex.Message;
					return null;
				}
			}
			return _reading;
		}

		private void menuReadingSettings_Click(object sender, EventArgs e)
		{
			using (ReadingSettingsForm f = new ReadingSettingsForm(_app.Reading))
			{
				if (f.ShowDialog(this) != DialogResult.OK) return;
				_app.Reading = f.GetSettings();
				_app.Save();
				_reading = null;
				_readingKey = "";
				_proposal = null;
			}
		}

		private RangeProposalResult _proposal;
		private int _proposalIndex;
		private int _proposalLine = -1;
		private int _proposalFile = -1;

		private void menuProposeRange_Click(object sender, EventArgs e)
		{
			ProposeRange(1);
		}

		/// <summary>
		/// 選択中のセリフの、切り出し範囲の案を提示して、波形上で選択する。
		/// 同じセリフで続けて呼ぶと、次の案(step=-1 のときは、前の案)に切り替わる。
		/// </summary>
		private void ProposeRange(int step)
		{
			if (_session == null || _doc == null) return;
			if (_silence == null)
			{
				SetStatus("無音検出の結果がありません。波形の解析が終わってから、もう一度実行してください。");
				return;
			}
			if (_editingTakeId != Guid.Empty)
			{
				SetStatus("範囲の編集中は、範囲案を提示できません(Esc で編集を取り消してください)。");
				return;
			}
			LineEntry line = CurrentLine;
			if (line == null) return;

			bool reuse = _proposal != null && _proposalLine == _currentLine && _proposalFile == _fileIndex &&
						 _proposal.Proposals.Count > 0;
			if (reuse)
			{
				int count = _proposal.Proposals.Count;
				_proposalIndex = ((_proposalIndex + step) % count + count) % count;
			}
			else
			{
				RangeProposalResult r;
				Cursor previous = Cursor.Current;
				Cursor.Current = Cursors.WaitCursor;
				try
				{
					string readingNote1;
					ReadingConverter reader = GetReadingConverter(out readingNote1);
					r = RangeProposer.Propose(_session, _fileIndex, _silence, _currentLine, 6, reader);
					if (readingNote1.Length > 0) r.ReadingNote = readingNote1;
				}
				catch (Exception ex)
				{
					ShowError("範囲案の作成に失敗しました。", ex);
					return;
				}
				finally
				{
					Cursor.Current = previous;
				}
				_proposal = r;
				_proposalLine = _currentLine;
				_proposalFile = _fileIndex;
				_proposalIndex = 0;
				if (r.Proposals.Count == 0)
				{
					SetStatus(r.Message.Length > 0 ? r.Message : "範囲案が見つかりません。");
					System.Media.SystemSounds.Beep.Play();
					return;
				}
			}

			RangeProposal p = _proposal.Proposals[_proposalIndex];
			waveform.SetSelection(p.Start, p.End);
			ShowRangeKeepZoom(p.Start, p.End);

			StringBuilder sb = new StringBuilder();
			sb.Append("範囲案 ").Append(_proposalIndex + 1).Append('/').Append(_proposal.Proposals.Count);
			sb.Append("(総合 ").Append((int)Math.Round(p.Score * 100.0)).Append("%・文字 ")
			  .Append((int)Math.Round(p.TextScore * 100.0)).Append("%・").Append(p.Kind).Append(")");
			if (p.Transcript.Length > 0)
			{
				string t = p.Transcript;
				if (t.Length > 40) t = t.Substring(0, 40) + "…";
				sb.Append(": ").Append(t);
			}
			if (p.Note.Length > 0) sb.Append("   ⚠ ").Append(p.Note);
			if (_proposal.ReadingNote.Length > 0) sb.Append("   ※ ").Append(_proposal.ReadingNote);
			sb.Append("   [G: 次の案 / Shift+G: 前の案 / Enter: 確定]");
			SetStatus(sb.ToString());
		}

		private void menuMatchShow_Click(object sender, EventArgs e)
		{
			if (_matchForm == null) return;
			if (!_matchForm.Visible) _matchForm.Show(this);
			_matchForm.BringToFront();
		}

		private void OnMatchRerunRequested(bool ignoreExisting, bool registerEarlier)
		{
			_matchParams.IgnoreExisting = ignoreExisting;
			_matchParams.RegisterEarlier = registerEarlier;
			RunMatch(false);
		}

		/// <summary>前の音声ファイルの、最後のセリフの次を、この音声ファイルの最初のセリフとして期待する番号を返す。わからなければ-1。</summary>
		private int StartHintForFile(int fileIndex)
		{
			int bestFile = -1;
			foreach (Take t in _session.Data.Takes)
			{
				if (t.FileIndex < fileIndex && t.FileIndex > bestFile) bestFile = t.FileIndex;
			}
			if (bestFile < 0) return -1;
			int maxLine = -1;
			foreach (Take t in _session.Data.Takes)
			{
				if (t.FileIndex != bestFile) continue;
				int li = _session.LineIndexOf(t.Voice);
				if (li > maxLine) maxLine = li;
			}
			return maxLine >= 0 ? maxLine + 1 : -1;
		}

		private void RunMatch(bool askAboutPartial)
		{
			if (_session == null || _doc == null) return;
			if (_silence == null)
			{
				MessageBox.Show(this, "無音検出の結果がありません。音声ファイルの波形の解析が終わってから、もう一度実行してください。",
					"照合", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			if (_transcribing)
			{
				MessageBox.Show(this, "文字起こしの実行中です。終わってから(または、中止してから)照合してください。",
					"照合", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			IList<TranscriptSegment> tr = _session.TranscriptOf(_fileIndex);
			if (tr.Count == 0)
			{
				MessageBox.Show(this, "この音声ファイルには、書き起こしがありません。\n[文字起こし]メニューから、文字起こしを実行してください。",
					"照合", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			if (askAboutPartial && _session.TranscribedUpTo(_fileIndex) < _doc.Info.FrameCount)
			{
				DialogResult dr = MessageBox.Show(this,
					"この音声ファイルの文字起こしは、最後まで終わっていません。\n書き起こしのない部分は、「該当なし」になります。このまま照合しますか?",
					"照合", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (dr != DialogResult.Yes) return;
			}

			MatchResult result;
			Cursor previous = Cursor.Current;
			Cursor.Current = Cursors.WaitCursor;
			try
			{
				string readingNote0;
				ReadingConverter reader = GetReadingConverter(out readingNote0);
				result = LineMatcher.Run(_session, _fileIndex, _silence, _matchParams, StartHintForFile(_fileIndex), reader);
				if (readingNote0.Length > 0) result.ReadingNote = readingNote0;
			}
			catch (Exception ex)
			{
				ShowError("照合に失敗しました。", ex);
				return;
			}
			finally
			{
				Cursor.Current = previous;
			}

			EnsureMatchForm();
			_matchForm.SetResult(result, _session, _matchParams, Rate);
			if (!_matchForm.Visible)
			{
				_matchForm.StartPosition = FormStartPosition.Manual;
				_matchForm.Location = new Point(Math.Max(0, Left + 30), Math.Max(0, Top + 80));
				_matchForm.Show(this);
			}
			_matchForm.BringToFront();
			UpdateMenus();
			SetStatus("照合しました。区切り候補 " + result.CandidateCount + " 件(話す速さの推定: 1文字あたり " +
					  result.RatePerChar.ToString("0.00") + " 秒" + (result.UsedReading ? "・読み仮名でも比較" : "") +
					  ")。結果の画面で確認して、テイクに登録してください。" +
					  (result.ReadingNote.Length > 0 ? "  ※ " + result.ReadingNote : ""));
		}

		/// <summary>
		/// セリフ一覧の画面から渡された、メインウインドウと共通のキーを処理する。
		/// Space: 試聴/停止。停止中は、いまのセリフの採用テイクを試聴する(採用テイクがなければ、メインウインドウの Space と同じ)。
		/// </summary>
		private bool OnListMainKey(Keys key)
		{
			if (_session == null) return false;
			if (key == Keys.Space)
			{
				if (_player.IsPlaying)
				{
					StopPlayback();
					return true;
				}
				LineEntry cur = CurrentLine;
				Take adopted = cur != null ? _session.AdoptedTake(cur.VoiceName) : null;
				if (adopted != null) PlayTake(adopted);
				else TogglePlay();
				return true;
			}
			if (key == Keys.Escape && _player.IsPlaying)
			{
				StopPlayback();
				return true;
			}
			return false;
		}

		/// <summary>照合の結果の画面から渡された、メインウインドウと共通のキーを処理する。</summary>
		private bool OnMatchMainKey(Keys key)
		{
			if (_session == null) return false;
			if (key == Keys.Space)
			{
				TogglePlay();
				return true;
			}
			if (key == Keys.Escape && _player.IsPlaying)
			{
				StopPlayback();
				return true;
			}
			return false;
		}

		private void OnMatchItemSelected(MatchItem item)
		{
			if (_session == null || item == null) return;
			if (_editingTakeId != Guid.Empty) CancelEditing();
			if (item.FileIndex != _fileIndex)
			{
				if (!ActivateFile(item.FileIndex, false)) return;
			}
			waveform.SetSelection(item.Start, item.End);
			ShowRangeKeepZoom(item.Start, item.End);
			// 「いま指定するセリフ」と、セリフ一覧の選択も、この行のセリフに合わせる
			if (item.LineIndex >= 0) SetCurrentLine(item.LineIndex);
		}

		/// <summary>拡大率は変えずに、範囲が見えるようにスクロールする(すでに見えているときは、動かさない)。</summary>
		private void ShowRangeKeepZoom(long a, long b)
		{
			long viewStart = waveform.ViewStart;
			long viewFrames = waveform.ViewFrames;
			if (a >= viewStart && b <= viewStart + viewFrames) return;
			long target;
			if (b - a >= viewFrames) target = a - viewFrames / 10;
			else target = a + (b - a) / 2 - viewFrames / 2;
			waveform.ScrollToFrame(target);
		}

		private void OnMatchPlayRequested(MatchItem item)
		{
			if (_session == null || item == null) return;
			if (item.FileIndex != _fileIndex)
			{
				if (!ActivateFile(item.FileIndex, false)) return;
			}
			if (_player.IsPlaying) StopPlayback();
			ShowRangeKeepZoom(item.Start, item.End);
			StartPlay(item.Start, item.End);
		}

		private void OnMatchApplyRequested(List<MatchItem> items)
		{
			if (_session == null || items == null || items.Count == 0) return;

			List<NewTake> specs = new List<NewTake>();
			List<MatchItem> accepted = new List<MatchItem>();
			int overlapped = 0;
			foreach (MatchItem it in items)
			{
				if (it.LineIndex < 0 || it.LineIndex >= _session.Lines.Lines.Count) continue;
				if (_session.FindOverlaps(it.FileIndex, it.Start, it.End, Guid.Empty).Count > 0)
				{
					overlapped++;
					continue;
				}
				NewTake nt = new NewTake();
				nt.Voice = _session.Lines.Lines[it.LineIndex].VoiceName;
				nt.FileIndex = it.FileIndex;
				nt.Start = it.Start;
				nt.End = it.End;
				specs.Add(nt);
				accepted.Add(it);
			}

			if (specs.Count == 0)
			{
				MessageBox.Show(this, "登録できる範囲がありません(既存のテイクと重なる範囲は、登録しません)。",
					"テイクに登録", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			string msg = specs.Count + " 件を、テイクとして登録します。" +
						 (overlapped > 0 ? "\n(既存のテイクと重なる " + overlapped + " 件は、登録しません)" : "") +
						 "\n\n登録のあとも、Ctrl+Z で、まとめて元に戻せます。";
			if (MessageBox.Show(this, msg, "テイクに登録", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;

			_session.AddTakes(specs);
			if (_matchForm != null) _matchForm.MarkApplied(accepted);
			SetStatus(specs.Count + " 件を、テイクとして登録しました。(Ctrl+Z で元に戻せます)");
		}

		// ============================================================ 無音検出・区切り候補

		private void RecomputeSilence()
		{
			_silence = null;
			if (_session != null && _doc != null && _doc.Peaks != null)
			{
				SilenceAnalyzer analyzer = _doc.EnsureAnalyzer();
				if (analyzer != null) _silence = analyzer.Analyze(_session.Data.Silence);
			}
			if (_session != null)
			{
				SilenceParams sp = _session.Data.Silence;
				waveform.SetSilence(_silence, sp.SnapEnabled);
			}
		}

		private void SyncSilenceMenus()
		{
			if (_session == null) return;
			SilenceParams sp = _session.Data.Silence;
			menuSnap.Checked = sp.SnapEnabled;
			menuSkipAssigned.Checked = sp.SkipAssigned;
			menuAutoSelectNext.Checked = sp.AutoSelectNext;
			tsbAutoFitNew.Checked = sp.AutoFitNew;
			tsbAutoFitEdge.Checked = sp.AutoFitEdge;
		}

		/// <summary>設定ダイアログからのプレビュー: 設定を反映して、検出結果の説明文を返す。</summary>
		private string PreviewSilence(SilenceParams p)
		{
			if (_session == null) return "";
			SilenceParams live = _session.Data.Silence;
			live.AutoThreshold = p.AutoThreshold;
			live.MarginDb = p.MarginDb;
			live.ThresholdDb = p.ThresholdDb;
			live.MinSilenceSec = p.MinSilenceSec;
			live.MinSpeechSec = p.MinSpeechSec;
			live.GapBeforeSec = p.GapBeforeSec;
			live.GapAfterSec = p.GapAfterSec;
			live.SnapMinSilenceSec = p.SnapMinSilenceSec;
			RecomputeSilence();

			if (_silence == null) return "音声ファイルを読み込むと、ここに、検出結果が表示されます。";
			return "推定した雑音レベル: " + _silence.NoiseFloorDb.ToString("0.0") + " dBFS\n" +
				   "使用するしきい値: " + _silence.ThresholdDb.ToString("0.0") + " dBFS\n" +
				   "区切り候補: " + _silence.Segments.Count + " 件    スナップ対象の発話区間: " + _silence.FineStarts.Length + " 件";
		}

		private void menuSilenceSettings_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			SilenceParams original = _session.Data.Silence.Clone();
			bool ok;
			using (SilenceSettingsForm f = new SilenceSettingsForm(original, PreviewSilence))
			{
				ok = f.ShowDialog(this) == DialogResult.OK;
			}
			if (ok)
			{
				_session.TouchSettings();
				UpdateTitle();
				SetStatus("無音検出の設定を更新しました。");
			}
			else
			{
				_session.Data.Silence = original;
				RecomputeSilence();
				SyncSilenceMenus();
			}
		}

		private void ApplySilenceToggle()
		{
			if (_session == null) return;
			_session.TouchSettings();
			RecomputeSilence();
			UpdateTitle();
		}

		private void menuClickSelect_Click(object sender, EventArgs e)
		{
			waveform.ClickSelectMode = menuClickSelect.Checked;
			_app.ClickSelectMode = menuClickSelect.Checked;
			_app.Save();
			SetStatus(menuClickSelect.Checked
				? "クリックで範囲を指定するモード: オン(左クリック=開始位置 / 右クリック=終了位置。ドラッグでの指定も使えます。右クリックのメニューは Shift+右クリック)"
				: "クリックで範囲を指定するモード: オフ");
		}

		private void menuSnap_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			_session.Data.Silence.SnapEnabled = menuSnap.Checked;
			ApplySilenceToggle();
		}

		private void menuSkipAssigned_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			_session.Data.Silence.SkipAssigned = menuSkipAssigned.Checked;
			_session.TouchSettings();
			UpdateTitle();
		}

		private void menuAutoSelectNext_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			_session.Data.Silence.AutoSelectNext = menuAutoSelectNext.Checked;
			_session.TouchSettings();
			UpdateTitle();
		}

		private void menuNextCandidate_Click(object sender, EventArgs e) { SelectCandidate(true); waveform.Focus(); }
		private void menuPrevCandidate_Click(object sender, EventArgs e) { SelectCandidate(false); waveform.Focus(); }
		private void menuFitSelection_Click(object sender, EventArgs e) { FitSelectionToSilence(); waveform.Focus(); }
		private void tsbNextCandidate_Click(object sender, EventArgs e) { SelectCandidate(true); waveform.Focus(); }
		private void tsbFit_Click(object sender, EventArgs e) { FitSelectionToSilence(); waveform.Focus(); }

		/// <summary>
		/// 区切り候補(ギャップ付きの切り出し範囲)を、選択範囲にする。
		/// 基準位置は、選択範囲があればその終わり(前へ戻るときは始まり)、なければカーソル位置、それもなければ表示の左端。
		/// </summary>
		private void SelectCandidate(bool forward)
		{
			if (_session == null || _doc == null) return;
			if (_silence == null || _silence.Segments.Count == 0)
			{
				SetStatus("区切り候補がありません。[無音検出]→[無音検出の設定]で、しきい値や無音の長さを調整してください。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}

			long refFrame;
			if (waveform.HasSelection) refFrame = forward ? waveform.SelEnd : waveform.SelStart;
			else if (waveform.CursorFrame >= 0) refFrame = waveform.CursorFrame;
			else refFrame = waveform.ViewStart;

			Func<SilenceSegment, bool> skip = null;
			if (_session.Data.Silence.SkipAssigned)
			{
				int fileIndex = _fileIndex;
				skip = delegate (SilenceSegment seg)
				{
					return _session.FindOverlaps(fileIndex, seg.SpeechStart, seg.SpeechEnd, Guid.Empty).Count > 0;
				};
			}

			int idx = forward ? _silence.NextSegmentIndex(refFrame, skip) : _silence.PrevSegmentIndex(refFrame, skip);
			if (idx < 0)
			{
				SetStatus(forward ? "これ以降に、候補はありません。" : "これより前に、候補はありません。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}

			SilenceSegment found = _silence.Segments[idx];
			waveform.SetSelection(found.CutStart, found.CutEnd);
			waveform.ScrollIntoView(found.CutStart, found.CutEnd);
			SetStatus("候補 " + (idx + 1) + " / " + _silence.Segments.Count + "  長さ " +
					  TimeFormat.Time(found.CutEnd - found.CutStart, Rate) + "(発話 " +
					  TimeFormat.Time(found.SpeechEnd - found.SpeechStart, Rate) + " + 前後のギャップ)");
		}

		/// <summary>選択範囲に含まれる発話を探し、その前後にギャップを付けた範囲に、選択範囲を置き換える。</summary>
		/// <param name="auto">ドラッグ後の自動フィットから呼ばれた場合は、見つからなくても、音を鳴らさない。</param>
		private void FitSelectionToSilence(bool auto = false)
		{
			if (_session == null || _doc == null) return;
			if (!waveform.HasSelection)
			{
				SetStatus("先に、範囲を選択してください。(おおまかな範囲で構いません)");
				if (!auto) System.Media.SystemSounds.Beep.Play();
				return;
			}
			if (_silence == null)
			{
				SetStatus("無音検出の結果がありません。");
				return;
			}

			long ns;
			long ne;
			// 自動のときも、F キーのときも、範囲を広げず、範囲の中の前後の無音を、トリミングするだけにする
			if (!_silence.Fit(waveform.SelStart, waveform.SelEnd, out ns, out ne, true))
			{
				SetStatus("選択範囲に、音のある区間が見つかりません。(しきい値が高すぎる可能性があります)");
				if (!auto) System.Media.SystemSounds.Beep.Play();
				return;
			}
			waveform.SetSelection(ns, ne);
			SetStatus("選択範囲の中の、前後の無音を、トリミングしました(前 " + _session.Data.Silence.GapBeforeSec.ToString("0.##") + "秒 / 後ろ " +
					  _session.Data.Silence.GapAfterSec.ToString("0.##") + "秒のギャップを残しています)。");
		}

		/// <summary>選択範囲の、開始だけ(または、終了だけ)を、無音+ギャップの位置に合わせる。</summary>
		private void FitSelectionEdge(bool start)
		{
			if (_session == null || _doc == null || _silence == null || !waveform.HasSelection) return;
			long s = waveform.SelStart;
			long e = waveform.SelEnd;
			long fitted;
			if (start)
			{
				if (!_silence.FitStart(s, e, out fitted))
				{
					SetStatus("範囲の中に、音のある区間が見つかりません。");
					return;
				}
				waveform.SetSelection(fitted, e);
				SetStatus(fitted == s
					? "開始位置は、そのままです(すでに発話の手前にあるか、発話の途中です)。"
					: "開始位置を、範囲の中の最初の発話の手前まで進めました(無音のトリミング)。");
			}
			else
			{
				if (!_silence.FitEnd(e, s, out fitted))
				{
					SetStatus("範囲の中に、音のある区間が見つかりません。");
					return;
				}
				waveform.SetSelection(s, fitted);
				SetStatus(fitted == e
					? "終了位置は、そのままです(すでに発話の後ろにあるか、発話の途中です)。"
					: "終了位置を、範囲の中の最後の発話の後ろまで戻しました(無音のトリミング)。");
			}
		}

		/// <summary>ドラッグ(新規作成・端の調整)が終わったとき、設定に応じて、自動で無音+ギャップの位置にフィットさせる。</summary>
		private void waveform_SelectionDragCompleted(object sender, DragKind kind)
		{
			if (_session == null || _doc == null || _silence == null) return;
			// Shiftを押している間は、スナップと同様に、自動フィットもしない
			if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift) return;

			SilenceParams sp = _session.Data.Silence;
			switch (kind)
			{
				case DragKind.NewSelection:
					if (sp.AutoFitNew) FitSelectionToSilence(true);
					break;
				case DragKind.StartEdge:
					if (sp.AutoFitEdge) FitSelectionEdge(true);
					break;
				case DragKind.EndEdge:
					if (sp.AutoFitEdge) FitSelectionEdge(false);
					break;
			}
		}

		private void tsbAutoFitNew_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			_session.Data.Silence.AutoFitNew = tsbAutoFitNew.Checked;
			_session.TouchSettings();
			UpdateTitle();
		}

		private void tsbAutoFitEdge_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			_session.Data.Silence.AutoFitEdge = tsbAutoFitEdge.Checked;
			_session.TouchSettings();
			UpdateTitle();
		}

		/// <summary>数字キー 7 / 8 で、自動フィットのOn/Offを切り替える。</summary>
		private void ToggleAutoFit(int number)
		{
			if (_session == null) return;
			SilenceParams sp = _session.Data.Silence;
			if (number == 7)
			{
				sp.AutoFitNew = !sp.AutoFitNew;
				SetStatus("ドラッグで新規範囲を作ったときの自動フィット: " + (sp.AutoFitNew ? "オン" : "オフ"));
			}
			else
			{
				sp.AutoFitEdge = !sp.AutoFitEdge;
				SetStatus("範囲の端を調整したときの自動フィット: " + (sp.AutoFitEdge ? "オン" : "オフ"));
			}
			SyncSilenceMenus();
			_session.TouchSettings();
			UpdateTitle();
		}

		// ============================================================ 中クリックでの再生

		private void waveform_MiddleClicked(object sender, long frame)
		{
			if (!_app.MiddleClickPlay || _doc == null) return;
			// 範囲を選択中でも、クリックした位置から(音声の最後まで)再生する
			waveform.CursorFrame = frame;
			StopPlayback();
			StartPlay(frame, _doc.Info.FrameCount);
		}

		private void menuMiddleClickPlay_Click(object sender, EventArgs e)
		{
			_app.MiddleClickPlay = menuMiddleClickPlay.Checked;
			_app.Save();
			SetStatus("中クリックで、その位置から再生: " + (_app.MiddleClickPlay ? "オン" : "オフ"));
		}

		// ============================================================ 既存の範囲の更新・右クリックメニュー

		private string TakeLabel(Take t)
		{
			IList<Take> takes = _session.TakesFor(t.Voice);
			string no = takes.Count > 1 ? " T" + (takes.IndexOf(t) + 1) : "";
			return t.Voice + no + "  " + TimeFormat.Time(t.Start, Rate) + "–" + TimeFormat.Time(t.End, Rate);
		}

		private bool ConfirmOverlaps(List<Take> overlaps)
		{
			if (overlaps.Count == 0) return true;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("選択範囲が、次の既存の範囲と重なっています:");
			for (int i = 0; i < Math.Min(3, overlaps.Count); i++) sb.AppendLine("  " + overlaps[i].Voice);
			if (overlaps.Count > 3) sb.AppendLine("  …ほか " + (overlaps.Count - 3) + " 件");
			sb.AppendLine();
			sb.Append("このまま確定しますか?");
			return MessageBox.Show(this, sb.ToString(), "範囲の重なり", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
		}

		/// <summary>
		/// 選択中の範囲で、既存のテイクの範囲を置き換える。
		/// 対象は、選択範囲と重なる既存のテイクのうち、いま指定中のセリフのもの → なければ重なるもの全般 → それもなければ、指定中のセリフのテイク。
		/// 対象が複数ある場合は、メニューで選ぶ。
		/// </summary>
		private void UpdateTakeWithSelection()
		{
			if (_session == null || _doc == null) return;

			// 範囲の編集中は、Enterと同じ(編集中のテイクを更新する)
			if (_editingTakeId != Guid.Empty)
			{
				ConfirmSelection(false);
				return;
			}

			if (!waveform.HasSelection)
			{
				SetStatus("更新するには、先に、新しい範囲を波形上で選択してください。");
				System.Media.SystemSounds.Beep.Play();
				return;
			}

			LineEntry cur = CurrentLine;
			List<Take> overlapping = _session.FindOverlaps(_fileIndex, waveform.SelStart, waveform.SelEnd, Guid.Empty);

			List<Take> candidates = new List<Take>();
			if (cur != null)
			{
				foreach (Take t in overlapping)
				{
					if (t.Voice == cur.VoiceName) candidates.Add(t);
				}
			}
			if (candidates.Count == 0) candidates.AddRange(overlapping);
			if (candidates.Count == 0 && cur != null)
			{
				foreach (Take t in _session.TakesFor(cur.VoiceName))
				{
					if (t.FileIndex == _fileIndex) candidates.Add(t);
				}
			}

			if (candidates.Count == 0)
			{
				SetStatus("更新できる範囲がありません。(選択範囲と重なる既存の範囲も、指定中のセリフの範囲もありません)");
				System.Media.SystemSounds.Beep.Play();
				return;
			}
			if (candidates.Count == 1)
			{
				ApplyUpdate(candidates[0]);
				return;
			}
			ShowUpdateMenu(candidates);
		}

		private void ApplyUpdate(Take t)
		{
			if (_session == null || _doc == null || t == null) return;
			if (!waveform.HasSelection)
			{
				SetStatus("更新するには、先に、新しい範囲を波形上で選択してください。");
				return;
			}
			if (t.FileIndex != _fileIndex)
			{
				SetStatus("別の音声ファイルのテイクは、ここでは更新できません。");
				return;
			}

			long s = waveform.SelStart;
			long e = waveform.SelEnd;
			if (!ConfirmOverlaps(_session.FindOverlaps(_fileIndex, s, e, t.Id))) return;

			string before = TakeLabel(t);
			_session.UpdateTakeRange(t.Id, s, e);
			waveform.ClearSelection();
			SetStatus("範囲を更新しました: " + before + "  →  " + TimeFormat.Time(s, Rate) + "–" + TimeFormat.Time(e, Rate) +
					  "(Ctrl+Zで元に戻せます)");
		}

		private void ShowUpdateMenu(List<Take> candidates)
		{
			ContextMenuStrip menu = new ContextMenuStrip();
			ToolStripMenuItem head = new ToolStripMenuItem("選択範囲で更新するテイクを選んでください");
			head.Enabled = false;
			menu.Items.Add(head);
			foreach (Take t in candidates)
			{
				Take target = t;
				ToolStripItem item = menu.Items.Add(TakeLabel(t));
				item.Click += delegate { ApplyUpdate(target); };
			}
			ShowPopup(menu);
		}

		private void ShowPopup(ContextMenuStrip menu)
		{
			menu.Closed += delegate { BeginInvoke(new Action(delegate { menu.Dispose(); })); };
			menu.Show(System.Windows.Forms.Cursor.Position);
		}

		private void waveform_RightClicked(object sender, long frame)
		{
			ShowWaveContextMenu(frame);
		}

		private void ShowWaveContextMenu(long frame)
		{
			if (_session == null || _doc == null) return;

			ContextMenuStrip menu = new ContextMenuStrip();

			// クリック位置にあるテイク
			List<Take> under = new List<Take>();
			foreach (Take t in _session.Data.Takes)
			{
				if (t.FileIndex == _fileIndex && frame >= t.Start && frame < t.End) under.Add(t);
			}

			if (waveform.HasSelection)
			{
				List<Take> candidates = new List<Take>(under);
				foreach (Take t in _session.FindOverlaps(_fileIndex, waveform.SelStart, waveform.SelEnd, Guid.Empty))
				{
					if (!candidates.Contains(t)) candidates.Add(t);
				}
				foreach (Take t in candidates)
				{
					Take target = t;
					ToolStripItem item = menu.Items.Add("選択範囲で更新: " + TakeLabel(t));
					item.Click += delegate { ApplyUpdate(target); };
				}

				LineEntry cur = CurrentLine;
				if (cur != null)
				{
					ToolStripItem addNext = menu.Items.Add("選択範囲を「" + cur.VoiceName + "」に追加して次へ");
					addNext.Click += delegate { ConfirmSelection(true); };
					ToolStripItem addRetake = menu.Items.Add("選択範囲を「" + cur.VoiceName + "」にリテイクとして追加");
					addRetake.Click += delegate { ConfirmSelection(false); };
				}
				if (under.Count > 0) menu.Items.Add(new ToolStripSeparator());
			}

			if (under.Count == 1)
			{
				AddTakeActions(menu.Items, under[0]);
			}
			else
			{
				foreach (Take t in under)
				{
					ToolStripMenuItem root = new ToolStripMenuItem("テイク: " + TakeLabel(t));
					AddTakeActions(root.DropDownItems, t);
					menu.Items.Add(root);
				}
			}

			if (menu.Items.Count == 0)
			{
				ToolStripMenuItem none = new ToolStripMenuItem("(ここにテイクはありません。範囲をドラッグして選んでください)");
				none.Enabled = false;
				menu.Items.Add(none);
			}
			ShowPopup(menu);
		}

		private void AddTakeActions(ToolStripItemCollection items, Take t)
		{
			ToolStripItem play = items.Add("試聴");
			play.Click += delegate { PlayTake(t); };

			ToolStripItem edit = items.Add("範囲を編集(波形上で調整して Enter)");
			edit.Click += delegate { StartEditing(t); };

			if (!ReferenceEquals(t, _session.AdoptedTake(t.Voice)))
			{
				ToolStripItem adopt = items.Add("このテイクを採用にする");
				adopt.Click += delegate { _session.SetAdopted(t.Voice, t.Id); };
			}

			ToolStripItem export = items.Add("このセリフだけ書き出し...");
			export.Click += delegate
			{
				HashSet<string> one = new HashSet<string>();
				one.Add(t.Voice);
				ExportVoices("「" + t.Voice + "」", one);
			};

			items.Add(new ToolStripSeparator());

			ToolStripItem del = items.Add("このテイクを削除");
			del.Click += delegate
			{
				DialogResult r = MessageBox.Show(this,
					"このテイクの範囲を削除します(音声ファイル自体は変更されません)。\n\n" + TakeLabel(t),
					"テイクの削除", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
				if (r == DialogResult.OK) _session.DeleteTake(t.Id);
			};
		}

		// ============================================================ 波形・スクロールバー・概要

		private void waveform_ViewChanged(object sender, EventArgs e)
		{
			overview.SetView(waveform.ViewStart, waveform.ViewFrames);
			transcriptLane.SetView(waveform.ViewStart, waveform.FramesPerPixel);
			if (!_userScrolling) UpdateScrollBar();
			UpdateStatusLabels();
		}

		private void waveform_SelectionChanged(object sender, EventArgs e)
		{
			UpdateStatusLabels();
		}

		private void waveform_CursorFrameChanged(object sender, EventArgs e)
		{
			UpdateStatusLabels();
		}

		private void waveform_HoverFrameChanged(object sender, long frame)
		{
			if (_doc == null) return;
			if (frame >= 0)
				toolStripStatusLabelPos.Text = "位置: " + TimeFormat.Both(frame, Rate);
			else
				UpdateStatusLabels();
		}

		private void waveform_TakeDoubleClicked(object sender, Guid id)
		{
			if (_session == null) return;
			Take t = _session.FindTake(id);
			if (t != null) StartEditing(t);
		}

		private void overview_NavigateRequested(object sender, long centerFrame)
		{
			waveform.CenterOn(centerFrame);
		}

		private void UpdateScrollBar()
		{
			if (_doc == null)
			{
				hScrollBar1.Enabled = false;
				return;
			}
			long total = _doc.Info.FrameCount;
			_scrollScale = (int)Math.Max(1L, total / 1000000L + 1);
			int max = (int)Math.Max(1L, total / _scrollScale);
			int large = (int)Math.Max(1L, Math.Min((long)max, waveform.ViewFrames / _scrollScale));

			_syncingScroll = true;
			try
			{
				hScrollBar1.Minimum = 0;
				hScrollBar1.Maximum = max;
				hScrollBar1.LargeChange = large;
				hScrollBar1.SmallChange = Math.Max(1, large / 10);
				int maxValue = Math.Max(0, hScrollBar1.Maximum - hScrollBar1.LargeChange + 1);
				int val = (int)(waveform.ViewStart / _scrollScale);
				if (val > maxValue) val = maxValue;
				if (val < 0) val = 0;
				hScrollBar1.Value = val;
				hScrollBar1.Enabled = true;
			}
			finally
			{
				_syncingScroll = false;
			}
		}

		private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
		{
			if (_syncingScroll || _doc == null) return;
			_userScrolling = true;
			try
			{
				waveform.ScrollToFrame((long)e.NewValue * _scrollScale);
			}
			finally
			{
				_userScrolling = false;
			}
		}

		// ============================================================ キー操作

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (_session != null && !toolStripComboBoxFile.DroppedDown)
			{
				switch (keyData)
				{
					case Keys.Enter:
						ConfirmSelection(true);
						return true;
					case Keys.Enter | Keys.Shift:
						ConfirmSelection(false);
						return true;
					case Keys.Enter | Keys.Control:
						ConfirmSelectionToPreviousLine();
						return true;
					//case Keys.OemOpenBrackets:
					case Keys.OemOpenBrackets:
					case Keys.F5:
						ChangePlaybackSpeed(-0.1);
						return true;
					case Keys.OemCloseBrackets:
					case Keys.F6:
						ChangePlaybackSpeed(0.1);
						return true;
					case Keys.Space:
						TogglePlay();
						return true;
					case Keys.U:
						UpdateTakeWithSelection();
						return true;
					case Keys.D1:
					case Keys.NumPad1:
						ToggleDisplay(1);
						return true;
					case Keys.D2:
					case Keys.NumPad2:
						ToggleDisplay(2);
						return true;
					case Keys.D3:
					case Keys.NumPad3:
						ToggleDisplay(3);
						return true;
					case Keys.D4:
					case Keys.NumPad4:
						ToggleDisplay(4);
						return true;
					case Keys.D5:
					case Keys.NumPad5:
						ToggleDisplay(5);
						return true;
					case Keys.D6:
					case Keys.NumPad6:
						ToggleDisplay(6);
						return true;
					case Keys.D7:
					case Keys.NumPad7:
						ToggleAutoFit(7);
						return true;
					case Keys.D8:
					case Keys.NumPad8:
						ToggleAutoFit(8);
						return true;
					case Keys.F4:
					case Keys.N:
						SelectCandidate(true);
						return true;
					case Keys.F3:
					case Keys.P:
						SelectCandidate(false);
						return true;
					case Keys.F:
						FitSelectionToSilence();
						return true;
					case Keys.G:
						ProposeRange(1);
						return true;
					case Keys.G | Keys.Shift:
						ProposeRange(-1);
						return true;
					case Keys.Escape:
						HandleEscape();
						return true;
					case Keys.Left:
						waveform.ScrollPages(-0.1);
						return true;
					case Keys.Right:
						waveform.ScrollPages(0.1);
						return true;
					case Keys.Left | Keys.Shift:
						waveform.ScrollPages(-0.9);
						return true;
					case Keys.Right | Keys.Shift:
						waveform.ScrollPages(0.9);
						return true;
					case Keys.F1:
					case Keys.Left | Keys.Control:
						MoveLine(-1);
						return true;
					case Keys.F2:
					case Keys.Right | Keys.Control:
						MoveLine(1);
						return true;
					case Keys.Up:
						waveform.AdjustAmplitude(1.25);
						return true;
					case Keys.Down:
						waveform.AdjustAmplitude(0.8);
						return true;
					case Keys.Home:
						waveform.ScrollToFrame(0);
						return true;
					case Keys.End:
						if (_doc != null) waveform.ScrollToFrame(_doc.Info.FrameCount);
						return true;
					case Keys.PageUp:
						waveform.ScrollPages(-0.9);
						return true;
					case Keys.PageDown:
						waveform.ScrollPages(0.9);
						return true;
					case Keys.Add:
					case Keys.Oemplus:
					case Keys.Oemplus | Keys.Shift:
						waveform.ZoomBy(0.6);
						return true;
					case Keys.Subtract:
					case Keys.OemMinus:
						waveform.ZoomBy(1.0 / 0.6);
						return true;
				}
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		private void HandleEscape()
		{
			if (_player.IsPlaying) { StopPlayback(); return; }
			if (_editingTakeId != Guid.Empty) { CancelEditing(); return; }
			waveform.ClearSelection();
		}

		// ============================================================ メニュー・ツールバー

		private void menuNew_Click(object sender, EventArgs e) { NewProject(); }

		private void menuOpen_Click(object sender, EventArgs e)
		{
			if (!ConfirmDiscard()) return;
			using (OpenFileDialog ofd = new OpenFileDialog())
			{
				ofd.Title = "プロジェクトを開く";
				ofd.Filter = ProjectFilter;
				if (ofd.ShowDialog(this) != DialogResult.OK) return;
				OpenProject(ofd.FileName);
			}
		}

		private void menuSave_Click(object sender, EventArgs e) { SaveProject(); }
		private void menuSaveAs_Click(object sender, EventArgs e) { SaveProjectAs(); }
		private void menuAddAudio_Click(object sender, EventArgs e) { AddAudioFiles(); }
		private void menuRemoveAudio_Click(object sender, EventArgs e) { RemoveCurrentAudio(); }

		private void menuOutputFolder_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			string dir = ChooseOutputFolder();
			if (dir != null) SetStatus("出力先: " + dir);
		}

		private void menuExport_Click(object sender, EventArgs e) { ExportAll(); }
		private void menuExportChanged_Click(object sender, EventArgs e) { ExportChanged(); }

		private void menuExportSelected_Click(object sender, EventArgs e)
		{
			if (_listForm == null) return;
			ExportSelected(_listForm.GetSelectedVoices());
		}

		private void menuExportCurrent_Click(object sender, EventArgs e)
		{
			LineEntry cur = CurrentLine;
			if (cur == null) return;
			List<string> one = new List<string>();
			one.Add(cur.VoiceName);
			ExportSelected(one);
		}

		private void menuUpdateTake_Click(object sender, EventArgs e) { UpdateTakeWithSelection(); }
		private void menuExit_Click(object sender, EventArgs e) { Close(); }

		private void menuUndo_Click(object sender, EventArgs e)
		{
			if (_session != null && _session.Undo()) SetStatus("元に戻しました。");
		}

		private void menuRedo_Click(object sender, EventArgs e)
		{
			if (_session != null && _session.Redo()) SetStatus("やり直しました。");
		}

		private void menuClearSelection_Click(object sender, EventArgs e) { HandleEscape(); }
		private void menuZoomIn_Click(object sender, EventArgs e) { waveform.ZoomBy(0.6); }
		private void menuZoomOut_Click(object sender, EventArgs e) { waveform.ZoomBy(1.0 / 0.6); }
		private void menuZoomFull_Click(object sender, EventArgs e) { waveform.ZoomFull(); }
		private void menuAmpUp_Click(object sender, EventArgs e) { waveform.AdjustAmplitude(1.25); }
		private void menuAmpDown_Click(object sender, EventArgs e) { waveform.AdjustAmplitude(0.8); }

		private void menuGoTo_Click(object sender, EventArgs e)
		{
			if (_doc == null) return;
			long cur = waveform.CursorFrame >= 0 ? waveform.CursorFrame : waveform.ViewStart;
			using (GoToForm f = new GoToForm(_doc.Info.SampleRate, _doc.Info.FrameCount, cur))
			{
				if (f.ShowDialog(this) != DialogResult.OK) return;
				waveform.CursorFrame = f.ResultFrame;
				waveform.CenterOn(f.ResultFrame);
			}
		}

		private void menuLineList_Click(object sender, EventArgs e)
		{
			if (_session == null) return;
			if (_listForm.Visible) _listForm.Hide();
			else
			{
				_listForm.Show(this);
				_listForm.BringToFront();
			}
		}

		private void menuPlayStop_Click(object sender, EventArgs e) { TogglePlay(); }
		private void tsbConfirm_Click(object sender, EventArgs e) { ConfirmSelection(true); waveform.Focus(); }
		private void tsbRetake_Click(object sender, EventArgs e) { ConfirmSelection(false); waveform.Focus(); }
		private void tsbUpdate_Click(object sender, EventArgs e) { UpdateTakeWithSelection(); waveform.Focus(); }
		private void tsbPrevLine_Click(object sender, EventArgs e) { MoveLine(-1); waveform.Focus(); }
		private void tsbNextLine_Click(object sender, EventArgs e) { MoveLine(1); waveform.Focus(); }

		private void menuShortcuts_Click(object sender, EventArgs e)
		{
			string text =
				"【範囲の指定】\n" +
				"  波形上をドラッグ ......... 範囲を選択\n" +
				"  選択範囲の端をドラッグ ... 範囲の微調整\n" +
				"  クリック ................. カーソル位置を移動\n" +
				"  テイクの帯をダブルクリック . その範囲を編集\n\n" +
				"【確定・セリフの切り替え】\n" +
				"  Enter .................... 確定して次のセリフへ\n" +
				"  Shift+Enter .............. リテイクとして追加(次へ進まない)\n" +
				"  Ctrl+Enter ............... 前のセリフの、追加のテイク(リテイク)として登録して、いまのセリフに戻る\n" +
				"  F5 / F6 (または [ / ]) ......... 再生速度を、遅く / 速く(0.1倍ずつ。1.0～2.0倍。再生中でも変えられます)\n" +
				"  F1 or Ctrl+← / F2 or Ctrl+→ .......... 前/次のセリフ(確定せずに移動)\n" +
				"  セリフ表示の上でマウスホイール .. 前 / 次のセリフ(確定せずに移動)\n" +
				"  F4 or N / F3 or P ...................... 次 / 前の区切り候補(無音検出)を、選択範囲にする\n" +
				"  F ........................ 選択範囲の中の、前後の無音を、トリミングする(ギャップを残す。範囲は、広げない)\n" +
				"  7 / 8 ................... 自動フィットの On/Off(7: 新規ドラッグ後 / 8: 範囲の端を調整した後、その端だけ)\n" +
				"                             自動フィットは、範囲の中の前後の無音を、トリミングします(範囲は、広げません)\n" +
				"  中クリック ............... その位置から再生(範囲を選択中でも、その位置から)\n" +
				"  (クリックで範囲指定モード) ... 左クリック=開始位置 / 右クリック=終了位置(メニューは Shift+右クリック)\n" +
				"  1 / 2 / 3 / 4 / 5 / 6 .. 波形上の、採用テイク / リテイク / 候補の切り出し範囲 / 候補の音のある区間 / ラベル / 書き起こし の表示を切り替え\n" +
				"  書き起こしの文字をダブルクリック ... その区間を、選択範囲にする(Fで、無音+ギャップに合わせられます)\n" +
				"  候補をダブルクリック ..... その候補を選択範囲にする\n" +
				"  ドラッグ中、Shiftを押す ... 無音へのスナップを、一時的に無効にする\n" +
				"  U ........................ 選択範囲で、既存の範囲を更新(重なる範囲、なければ指定中のセリフの範囲)\n" +
				"  右クリック ............... メニュー(選択範囲での更新、採用、削除、書き出しなど)\n" +
				"  Esc ...................... 再生停止 / 編集の取り消し / 選択解除\n" +
				"  Ctrl+Z / Ctrl+Y .......... 元に戻す / やり直し\n\n" +
				"【表示】\n" +
				"  マウスホイール ........... 左右にスクロール(Shiftで大きく)\n" +
				"  Ctrl+ホイール ............ カーソル位置を中心に拡大縮小\n" +
				"  右ドラッグ ............... 波形をつかんで移動\n" +
				"  + / - .................... 拡大 / 縮小\n" +
				"  ← / → ................... スクロール\n" +
				"  ↑ / ↓ ................... 波形の振幅を拡大/縮小\n" +
				"  Home / End ............... 先頭 / 末尾へ\n" +
				"  Ctrl+G ................... 位置を指定して移動\n" +
				"  F9 ....................... セリフ一覧の表示/非表示\n\n" +
				"【セリフ一覧】\n" +
				"  選択行を変える ........... そのセリフを「いま指定するセリフ」にして、波形も移動\n" +
				"  ダブルクリック ........... 採用テイクを試聴\n" +
				"  中クリック ............... 採用テイクの範囲を編集\n" +
				"  Del ...................... 選択したセリフのテイクを削除(複数選択可)\n\n" +
				"【再生】\n" +
				"  Space .................... 選択範囲を再生(選択がなければカーソル位置から)/ 停止";
			MessageBox.Show(this, text, "ショートカット一覧", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		/// <summary>プロジェクトのバージョン(AudioLineCutter.csproj の Version)から、「ver1.2」の形の文字列を作る。</summary>
		private static string VersionText()
		{
			Version v = typeof(MainForm).Assembly.GetName().Version;
			if (v == null) return "";
			return "ver" + v.Major + "." + v.Minor;
		}

		private void menuAbout_Click(object sender, EventArgs e)
		{
			MessageBox.Show(this,
				"AudioLineCutter " + VersionText() + "\n\n長尺の収録音声を、セリフ単位で範囲指定して書き出すツールです。",
				"バージョン情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		// ============================================================ タイマー・終了処理

		private void timerAutoSave_Tick(object sender, EventArgs e)
		{
			if (_session == null || !_session.Dirty || _session.ProjectPath == null) return;
			try
			{
				CaptureViewState();
				_session.Save(_session.ProjectPath);
				UpdateTitle();
				SetStatus("自動保存しました。(" + DateTime.Now.ToString("HH:mm:ss") + ")");
			}
			catch
			{
				// 自動保存の失敗は無視する(手動保存時にエラーが表示される)
			}
		}

		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!ConfirmDiscard())
			{
				e.Cancel = true;
				return;
			}
			CancelTranscriptionAndWait();
			StopPlayback();
			_player.Dispose();
			timerPlay.Stop();
			timerAutoSave.Stop();
			foreach (ToolStripButton b in new ToolStripButton[] { tsbShowAdopted, tsbShowOther, tsbShowCut, tsbShowSpeech, tsbShowTranscript })
			{
				if (b.Image != null)
				{
					Image img = b.Image;
					b.Image = null;
					img.Dispose();
				}
			}
			if (_lineFont != null)
			{
				labelLineText.Font = Font;
				_lineFont.Dispose();
				_lineFont = null;
			}
			if (_listForm != null)
			{
				_listForm.Owner = null;
				_listForm.Dispose();
				_listForm = null;
			}
			if (_session != null)
			{
				_session.Changed -= Session_Changed;
				_session.TranscriptChanged -= Session_TranscriptChanged;
				waveform.SetDocument(null, true);
				overview.SetDocument(null);
				_session.Dispose();
				_session = null;
			}
		}

		private void waveform_Click(object sender, EventArgs e)
		{

		}

		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			StartTranscription();
		}


		private void MouseWheelSerf(object? sender, MouseEventArgs e)
		{
			int notches = e.Delta / 120; // 上回転: 正、下回転: 負
			if (e.Delta > 0)
			{
				// 上スクロー
				MoveLine(-1);
			}
			else if (e.Delta< 0)
			{
				// 下スクロール
				MoveLine(1); 
			}
			waveform.Focus();
		}

	}
}
