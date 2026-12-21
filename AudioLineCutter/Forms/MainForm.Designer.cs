namespace AudioLineCutter.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			menuStrip1 = new System.Windows.Forms.MenuStrip();
			menuFile = new System.Windows.Forms.ToolStripMenuItem();
			menuNew = new System.Windows.Forms.ToolStripMenuItem();
			menuOpen = new System.Windows.Forms.ToolStripMenuItem();
			menuSave = new System.Windows.Forms.ToolStripMenuItem();
			menuSaveAs = new System.Windows.Forms.ToolStripMenuItem();
			menuSep1 = new System.Windows.Forms.ToolStripSeparator();
			menuAddAudio = new System.Windows.Forms.ToolStripMenuItem();
			menuRemoveAudio = new System.Windows.Forms.ToolStripMenuItem();
			menuSep2 = new System.Windows.Forms.ToolStripSeparator();
			menuOutputFolder = new System.Windows.Forms.ToolStripMenuItem();
			menuExport = new System.Windows.Forms.ToolStripMenuItem();
			menuExportChanged = new System.Windows.Forms.ToolStripMenuItem();
			menuExportSelected = new System.Windows.Forms.ToolStripMenuItem();
			menuExportCurrent = new System.Windows.Forms.ToolStripMenuItem();
			menuSep3 = new System.Windows.Forms.ToolStripSeparator();
			menuExit = new System.Windows.Forms.ToolStripMenuItem();
			menuEdit = new System.Windows.Forms.ToolStripMenuItem();
			menuUndo = new System.Windows.Forms.ToolStripMenuItem();
			menuRedo = new System.Windows.Forms.ToolStripMenuItem();
			menuUpdateTake = new System.Windows.Forms.ToolStripMenuItem();
			menuClearSelection = new System.Windows.Forms.ToolStripMenuItem();
			menuView = new System.Windows.Forms.ToolStripMenuItem();
			menuZoomIn = new System.Windows.Forms.ToolStripMenuItem();
			menuZoomOut = new System.Windows.Forms.ToolStripMenuItem();
			menuZoomFull = new System.Windows.Forms.ToolStripMenuItem();
			menuGoTo = new System.Windows.Forms.ToolStripMenuItem();
			menuAmpUp = new System.Windows.Forms.ToolStripMenuItem();
			menuAmpDown = new System.Windows.Forms.ToolStripMenuItem();
			menuDisplaySettings = new System.Windows.Forms.ToolStripMenuItem();
			menuSep4 = new System.Windows.Forms.ToolStripSeparator();
			menuLineList = new System.Windows.Forms.ToolStripMenuItem();
			menuSilence = new System.Windows.Forms.ToolStripMenuItem();
			menuSilenceSettings = new System.Windows.Forms.ToolStripMenuItem();
			menuSnap = new System.Windows.Forms.ToolStripMenuItem();
			menuClickSelect = new System.Windows.Forms.ToolStripMenuItem();
			menuSkipAssigned = new System.Windows.Forms.ToolStripMenuItem();
			menuAutoSelectNext = new System.Windows.Forms.ToolStripMenuItem();
			menuSep5 = new System.Windows.Forms.ToolStripSeparator();
			menuNextCandidate = new System.Windows.Forms.ToolStripMenuItem();
			menuPrevCandidate = new System.Windows.Forms.ToolStripMenuItem();
			menuFitSelection = new System.Windows.Forms.ToolStripMenuItem();
			menuTranscribe = new System.Windows.Forms.ToolStripMenuItem();
			menuWhisperSettings = new System.Windows.Forms.ToolStripMenuItem();
			menuTranscribeStart = new System.Windows.Forms.ToolStripMenuItem();
			menuTranscribeStop = new System.Windows.Forms.ToolStripMenuItem();
			menuTranscribeClear = new System.Windows.Forms.ToolStripMenuItem();
			menuSep6 = new System.Windows.Forms.ToolStripSeparator();
			menuTranscribeLog = new System.Windows.Forms.ToolStripMenuItem();
			menuMatch = new System.Windows.Forms.ToolStripMenuItem();
			menuMatchRun = new System.Windows.Forms.ToolStripMenuItem();
			menuMatchShow = new System.Windows.Forms.ToolStripMenuItem();
			menuProposeRange = new System.Windows.Forms.ToolStripMenuItem();
			menuAutoPropose = new System.Windows.Forms.ToolStripMenuItem();
			menuReadingSettings = new System.Windows.Forms.ToolStripMenuItem();
			menuInspect = new System.Windows.Forms.ToolStripMenuItem();
			menuProposalLogShow = new System.Windows.Forms.ToolStripMenuItem();
			menuProposalLogEnable = new System.Windows.Forms.ToolStripMenuItem();
			menuPlay = new System.Windows.Forms.ToolStripMenuItem();
			menuPlayStop = new System.Windows.Forms.ToolStripMenuItem();
			menuMiddleClickPlay = new System.Windows.Forms.ToolStripMenuItem();
			menuPlaySpeed = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed10 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed11 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed12 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed13 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed14 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed15 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed16 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed17 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed18 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed19 = new System.Windows.Forms.ToolStripMenuItem();
			menuSpeed20 = new System.Windows.Forms.ToolStripMenuItem();
			menuPitchHold = new System.Windows.Forms.ToolStripMenuItem();
			menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			menuShortcuts = new System.Windows.Forms.ToolStripMenuItem();
			menuAbout = new System.Windows.Forms.ToolStripMenuItem();
			toolStrip1 = new System.Windows.Forms.ToolStrip();
			toolStripLabelFile = new System.Windows.Forms.ToolStripLabel();
			toolStripComboBoxFile = new System.Windows.Forms.ToolStripComboBox();
			toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
			tsbPrevLine = new System.Windows.Forms.ToolStripButton();
			toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
			tsbNextLine = new System.Windows.Forms.ToolStripButton();
			toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
			toolStripButton1 = new System.Windows.Forms.ToolStripButton();
			statusStrip1 = new System.Windows.Forms.StatusStrip();
			toolStripStatusLabelMessage = new System.Windows.Forms.ToolStripStatusLabel();
			toolStripStatusLabelTranscribe = new System.Windows.Forms.ToolStripStatusLabel();
			toolStripStatusLabelPos = new System.Windows.Forms.ToolStripStatusLabel();
			toolStripStatusLabelSel = new System.Windows.Forms.ToolStripStatusLabel();
			toolStripStatusLabelZoom = new System.Windows.Forms.ToolStripStatusLabel();
			toolStripStatusLabelFormat = new System.Windows.Forms.ToolStripStatusLabel();
			toolStripStatusLabelSpeed = new System.Windows.Forms.ToolStripStatusLabel();
			panelHeader = new System.Windows.Forms.Panel();
			labelProgress = new System.Windows.Forms.Label();
			labelLineText = new System.Windows.Forms.Label();
			labelTakeInfo = new System.Windows.Forms.Label();
			labelVoice = new System.Windows.Forms.Label();
			panelCenter = new System.Windows.Forms.Panel();
			waveform = new AudioLineCutter.Controls.WaveformControl();
			transcriptLane = new AudioLineCutter.Controls.TranscriptLane();
			overview = new AudioLineCutter.Controls.OverviewControl();
			hScrollBar1 = new System.Windows.Forms.HScrollBar();
			toolStripView = new System.Windows.Forms.ToolStrip();
			toolStripLabelView = new System.Windows.Forms.ToolStripLabel();
			tsbShowAdopted = new System.Windows.Forms.ToolStripButton();
			tsbShowOther = new System.Windows.Forms.ToolStripButton();
			tsbShowCut = new System.Windows.Forms.ToolStripButton();
			tsbShowSpeech = new System.Windows.Forms.ToolStripButton();
			tsbShowLabels = new System.Windows.Forms.ToolStripButton();
			tsbShowTranscript = new System.Windows.Forms.ToolStripButton();
			toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
			toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
			tsbAutoFitNew = new System.Windows.Forms.ToolStripButton();
			tsbAutoFitEdge = new System.Windows.Forms.ToolStripButton();
			timerPlay = new System.Windows.Forms.Timer(components);
			timerAutoSave = new System.Windows.Forms.Timer(components);
			menuStrip1.SuspendLayout();
			toolStrip1.SuspendLayout();
			statusStrip1.SuspendLayout();
			panelHeader.SuspendLayout();
			panelCenter.SuspendLayout();
			toolStripView.SuspendLayout();
			SuspendLayout();
			// 
			// menuStrip1
			// 
			menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { menuFile, menuEdit, menuView, menuSilence, menuTranscribe, menuMatch, menuPlay, menuHelp });
			menuStrip1.Location = new System.Drawing.Point(0, 0);
			menuStrip1.Name = "menuStrip1";
			menuStrip1.Size = new System.Drawing.Size(1280, 24);
			menuStrip1.TabIndex = 0;
			// 
			// menuFile
			// 
			menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuNew, menuOpen, menuSave, menuSaveAs, menuSep1, menuAddAudio, menuRemoveAudio, menuSep2, menuOutputFolder, menuExport, menuExportChanged, menuExportSelected, menuExportCurrent, menuSep3, menuExit });
			menuFile.Name = "menuFile";
			menuFile.Size = new System.Drawing.Size(67, 20);
			menuFile.Text = "ファイル(&F)";
			// 
			// menuNew
			// 
			menuNew.Name = "menuNew";
			menuNew.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
			menuNew.Size = new System.Drawing.Size(292, 22);
			menuNew.Text = "新規プロジェクト(セリフ一覧を選択)...";
			menuNew.Click += menuNew_Click;
			// 
			// menuOpen
			// 
			menuOpen.Name = "menuOpen";
			menuOpen.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
			menuOpen.Size = new System.Drawing.Size(292, 22);
			menuOpen.Text = "プロジェクトを開く...";
			menuOpen.Click += menuOpen_Click;
			// 
			// menuSave
			// 
			menuSave.Name = "menuSave";
			menuSave.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
			menuSave.Size = new System.Drawing.Size(292, 22);
			menuSave.Text = "プロジェクトを保存";
			menuSave.Click += menuSave_Click;
			// 
			// menuSaveAs
			// 
			menuSaveAs.Name = "menuSaveAs";
			menuSaveAs.Size = new System.Drawing.Size(292, 22);
			menuSaveAs.Text = "名前を付けて保存...";
			menuSaveAs.Click += menuSaveAs_Click;
			// 
			// menuSep1
			// 
			menuSep1.Name = "menuSep1";
			menuSep1.Size = new System.Drawing.Size(289, 6);
			// 
			// menuAddAudio
			// 
			menuAddAudio.Name = "menuAddAudio";
			menuAddAudio.Size = new System.Drawing.Size(292, 22);
			menuAddAudio.Text = "音声ファイルを追加...";
			menuAddAudio.Click += menuAddAudio_Click;
			// 
			// menuRemoveAudio
			// 
			menuRemoveAudio.Name = "menuRemoveAudio";
			menuRemoveAudio.Size = new System.Drawing.Size(292, 22);
			menuRemoveAudio.Text = "表示中の音声ファイルをプロジェクトから外す";
			menuRemoveAudio.Click += menuRemoveAudio_Click;
			// 
			// menuSep2
			// 
			menuSep2.Name = "menuSep2";
			menuSep2.Size = new System.Drawing.Size(289, 6);
			// 
			// menuOutputFolder
			// 
			menuOutputFolder.Name = "menuOutputFolder";
			menuOutputFolder.Size = new System.Drawing.Size(292, 22);
			menuOutputFolder.Text = "出力先フォルダを設定...";
			menuOutputFolder.Click += menuOutputFolder_Click;
			// 
			// menuExport
			// 
			menuExport.Name = "menuExport";
			menuExport.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E;
			menuExport.Size = new System.Drawing.Size(292, 22);
			menuExport.Text = "すべて書き出し...";
			menuExport.Click += menuExport_Click;
			// 
			// menuExportChanged
			// 
			menuExportChanged.Name = "menuExportChanged";
			menuExportChanged.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.E;
			menuExportChanged.Size = new System.Drawing.Size(292, 22);
			menuExportChanged.Text = "変更分だけ書き出し...";
			menuExportChanged.Visible = false;
			menuExportChanged.Click += menuExportChanged_Click;
			// 
			// menuExportSelected
			// 
			menuExportSelected.Name = "menuExportSelected";
			menuExportSelected.Size = new System.Drawing.Size(292, 22);
			menuExportSelected.Text = "セリフ一覧で選択したセリフだけ書き出し...";
			menuExportSelected.Click += menuExportSelected_Click;
			// 
			// menuExportCurrent
			// 
			menuExportCurrent.Name = "menuExportCurrent";
			menuExportCurrent.Size = new System.Drawing.Size(292, 22);
			menuExportCurrent.Text = "いま指定中のセリフだけ書き出し...";
			menuExportCurrent.Visible = false;
			menuExportCurrent.Click += menuExportCurrent_Click;
			// 
			// menuSep3
			// 
			menuSep3.Name = "menuSep3";
			menuSep3.Size = new System.Drawing.Size(289, 6);
			// 
			// menuExit
			// 
			menuExit.Name = "menuExit";
			menuExit.Size = new System.Drawing.Size(292, 22);
			menuExit.Text = "終了";
			menuExit.Click += menuExit_Click;
			// 
			// menuEdit
			// 
			menuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuUndo, menuRedo, menuUpdateTake, menuClearSelection, menuClickSelect });
			menuEdit.Name = "menuEdit";
			menuEdit.Size = new System.Drawing.Size(57, 20);
			menuEdit.Text = "編集(&E)";
			// 
			// menuUndo
			// 
			menuUndo.Name = "menuUndo";
			menuUndo.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z;
			menuUndo.Size = new System.Drawing.Size(246, 22);
			menuUndo.Text = "元に戻す";
			menuUndo.Click += menuUndo_Click;
			// 
			// menuRedo
			// 
			menuRedo.Name = "menuRedo";
			menuRedo.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y;
			menuRedo.Size = new System.Drawing.Size(246, 22);
			menuRedo.Text = "やり直し";
			menuRedo.Click += menuRedo_Click;
			// 
			// menuUpdateTake
			// 
			menuUpdateTake.Name = "menuUpdateTake";
			menuUpdateTake.ShortcutKeyDisplayString = "U";
			menuUpdateTake.Size = new System.Drawing.Size(246, 22);
			menuUpdateTake.Text = "選択範囲で、既存の範囲を更新";
			menuUpdateTake.Click += menuUpdateTake_Click;
			// 
			// menuClearSelection
			// 
			menuClearSelection.Name = "menuClearSelection";
			menuClearSelection.ShortcutKeyDisplayString = "Esc";
			menuClearSelection.Size = new System.Drawing.Size(246, 22);
			menuClearSelection.Text = "選択範囲を解除";
			menuClearSelection.Click += menuClearSelection_Click;
			// 
			// menuView
			// 
			menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuZoomIn, menuZoomOut, menuZoomFull, menuGoTo, menuAmpUp, menuAmpDown, menuDisplaySettings, menuSep4, menuLineList });
			menuView.Name = "menuView";
			menuView.Size = new System.Drawing.Size(58, 20);
			menuView.Text = "表示(&V)";
			// 
			// menuZoomIn
			// 
			menuZoomIn.Name = "menuZoomIn";
			menuZoomIn.ShortcutKeyDisplayString = "+";
			menuZoomIn.Size = new System.Drawing.Size(222, 22);
			menuZoomIn.Text = "拡大";
			menuZoomIn.Click += menuZoomIn_Click;
			// 
			// menuZoomOut
			// 
			menuZoomOut.Name = "menuZoomOut";
			menuZoomOut.ShortcutKeyDisplayString = "-";
			menuZoomOut.Size = new System.Drawing.Size(222, 22);
			menuZoomOut.Text = "縮小";
			menuZoomOut.Click += menuZoomOut_Click;
			// 
			// menuZoomFull
			// 
			menuZoomFull.Name = "menuZoomFull";
			menuZoomFull.Size = new System.Drawing.Size(222, 22);
			menuZoomFull.Text = "全体を表示";
			menuZoomFull.Click += menuZoomFull_Click;
			// 
			// menuGoTo
			// 
			menuGoTo.Name = "menuGoTo";
			menuGoTo.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G;
			menuGoTo.Size = new System.Drawing.Size(222, 22);
			menuGoTo.Text = "位置を指定して移動...";
			menuGoTo.Click += menuGoTo_Click;
			// 
			// menuAmpUp
			// 
			menuAmpUp.Name = "menuAmpUp";
			menuAmpUp.ShortcutKeyDisplayString = "↑";
			menuAmpUp.Size = new System.Drawing.Size(222, 22);
			menuAmpUp.Text = "波形の振幅を拡大";
			menuAmpUp.Click += menuAmpUp_Click;
			// 
			// menuAmpDown
			// 
			menuAmpDown.Name = "menuAmpDown";
			menuAmpDown.ShortcutKeyDisplayString = "↓";
			menuAmpDown.Size = new System.Drawing.Size(222, 22);
			menuAmpDown.Text = "波形の振幅を縮小";
			menuAmpDown.Click += menuAmpDown_Click;
			// 
			// menuDisplaySettings
			// 
			menuDisplaySettings.Name = "menuDisplaySettings";
			menuDisplaySettings.Size = new System.Drawing.Size(222, 22);
			menuDisplaySettings.Text = "波形の色の設定...";
			menuDisplaySettings.Click += menuDisplaySettings_Click;
			// 
			// menuSep4
			// 
			menuSep4.Name = "menuSep4";
			menuSep4.Size = new System.Drawing.Size(219, 6);
			// 
			// menuLineList
			// 
			menuLineList.Name = "menuLineList";
			menuLineList.ShortcutKeys = System.Windows.Forms.Keys.F9;
			menuLineList.Size = new System.Drawing.Size(222, 22);
			menuLineList.Text = "セリフ一覧の表示/非表示";
			menuLineList.Click += menuLineList_Click;
			// 
			// menuSilence
			// 
			menuSilence.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuSilenceSettings, menuSnap, menuSkipAssigned, menuAutoSelectNext, menuSep5, menuNextCandidate, menuPrevCandidate, menuFitSelection });
			menuSilence.Name = "menuSilence";
			menuSilence.Size = new System.Drawing.Size(81, 20);
			menuSilence.Text = "無音検出(&S)";
			// 
			// menuSilenceSettings
			// 
			menuSilenceSettings.Name = "menuSilenceSettings";
			menuSilenceSettings.Size = new System.Drawing.Size(382, 22);
			menuSilenceSettings.Text = "無音検出の設定...";
			menuSilenceSettings.Click += menuSilenceSettings_Click;
			// 
			// menuSnap
			// 
			menuSnap.Checked = true;
			menuSnap.CheckOnClick = true;
			menuSnap.CheckState = System.Windows.Forms.CheckState.Checked;
			menuSnap.Name = "menuSnap";
			menuSnap.Size = new System.Drawing.Size(382, 22);
			menuSnap.Text = "ドラッグ時に、無音+ギャップの位置へ吸着(Shiftで一時的に無効)";
			menuSnap.Click += menuSnap_Click;
			// 
			// menuClickSelect
			// 
			menuClickSelect.CheckOnClick = true;
			menuClickSelect.Name = "menuClickSelect";
			menuClickSelect.Size = new System.Drawing.Size(382, 22);
			menuClickSelect.Text = "クリックで範囲を指定(左クリック: 開始 / 右クリック: 終了)";
			menuClickSelect.Click += menuClickSelect_Click;
			// 
			// menuSkipAssigned
			// 
			menuSkipAssigned.Checked = true;
			menuSkipAssigned.CheckOnClick = true;
			menuSkipAssigned.CheckState = System.Windows.Forms.CheckState.Checked;
			menuSkipAssigned.Name = "menuSkipAssigned";
			menuSkipAssigned.Size = new System.Drawing.Size(382, 22);
			menuSkipAssigned.Text = "「次の候補」で、割り当て済みの候補を飛ばす";
			menuSkipAssigned.Click += menuSkipAssigned_Click;
			// 
			// menuAutoSelectNext
			// 
			menuAutoSelectNext.CheckOnClick = true;
			menuAutoSelectNext.Name = "menuAutoSelectNext";
			menuAutoSelectNext.Size = new System.Drawing.Size(382, 22);
			menuAutoSelectNext.Text = "確定したあと、次の候補を自動で選択";
			menuAutoSelectNext.Click += menuAutoSelectNext_Click;
			// 
			// menuSep5
			// 
			menuSep5.Name = "menuSep5";
			menuSep5.Size = new System.Drawing.Size(379, 6);
			// 
			// menuNextCandidate
			// 
			menuNextCandidate.Name = "menuNextCandidate";
			menuNextCandidate.ShortcutKeyDisplayString = "N";
			menuNextCandidate.Size = new System.Drawing.Size(382, 22);
			menuNextCandidate.Text = "次の候補を選択";
			menuNextCandidate.Click += menuNextCandidate_Click;
			// 
			// menuPrevCandidate
			// 
			menuPrevCandidate.Name = "menuPrevCandidate";
			menuPrevCandidate.ShortcutKeyDisplayString = "P";
			menuPrevCandidate.Size = new System.Drawing.Size(382, 22);
			menuPrevCandidate.Text = "前の候補を選択";
			menuPrevCandidate.Click += menuPrevCandidate_Click;
			// 
			// menuFitSelection
			// 
			menuFitSelection.Name = "menuFitSelection";
			menuFitSelection.ShortcutKeyDisplayString = "F";
			menuFitSelection.Size = new System.Drawing.Size(382, 22);
			menuFitSelection.Text = "選択範囲の前後の無音を、トリミングする";
			menuFitSelection.Click += menuFitSelection_Click;
			// 
			// menuTranscribe
			// 
			menuTranscribe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuWhisperSettings, menuTranscribeStart, menuTranscribeStop, menuTranscribeClear, menuSep6, menuTranscribeLog });
			menuTranscribe.Name = "menuTranscribe";
			menuTranscribe.Size = new System.Drawing.Size(85, 20);
			menuTranscribe.Text = "文字起こし(&T)";
			// 
			// menuWhisperSettings
			// 
			menuWhisperSettings.Name = "menuWhisperSettings";
			menuWhisperSettings.Size = new System.Drawing.Size(308, 22);
			menuWhisperSettings.Text = "文字起こしの設定...";
			menuWhisperSettings.Click += menuWhisperSettings_Click;
			// 
			// menuTranscribeStart
			// 
			menuTranscribeStart.Name = "menuTranscribeStart";
			menuTranscribeStart.Size = new System.Drawing.Size(308, 22);
			menuTranscribeStart.Text = "表示中の音声ファイルの文字起こしを開始 / 再開";
			menuTranscribeStart.Click += menuTranscribeStart_Click;
			// 
			// menuTranscribeStop
			// 
			menuTranscribeStop.Name = "menuTranscribeStop";
			menuTranscribeStop.Size = new System.Drawing.Size(308, 22);
			menuTranscribeStop.Text = "文字起こしを中止";
			menuTranscribeStop.Click += menuTranscribeStop_Click;
			// 
			// menuTranscribeClear
			// 
			menuTranscribeClear.Name = "menuTranscribeClear";
			menuTranscribeClear.Size = new System.Drawing.Size(308, 22);
			menuTranscribeClear.Text = "表示中の音声ファイルの書き起こしを消去...";
			menuTranscribeClear.Click += menuTranscribeClear_Click;
			// 
			// menuSep6
			// 
			menuSep6.Name = "menuSep6";
			menuSep6.Size = new System.Drawing.Size(305, 6);
			// 
			// menuTranscribeLog
			// 
			menuTranscribeLog.Name = "menuTranscribeLog";
			menuTranscribeLog.Size = new System.Drawing.Size(308, 22);
			menuTranscribeLog.Text = "文字起こしのログを表示...";
			menuTranscribeLog.Click += menuTranscribeLog_Click;
			// 
			// menuMatch
			// 
			menuMatch.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuMatchRun, menuMatchShow, menuProposeRange, menuAutoPropose, menuReadingSettings, menuInspect, menuProposalLogShow, menuProposalLogEnable });
			menuMatch.Name = "menuMatch";
			menuMatch.Size = new System.Drawing.Size(62, 20);
			menuMatch.Text = "照合(&M)";
			// 
			// menuMatchRun
			// 
			menuMatchRun.Name = "menuMatchRun";
			menuMatchRun.Size = new System.Drawing.Size(298, 22);
			menuMatchRun.Text = "表示中の音声ファイルを、セリフ一覧と照合...";
			menuMatchRun.Click += menuMatchRun_Click;
			// 
			// menuMatchShow
			// 
			menuMatchShow.Name = "menuMatchShow";
			menuMatchShow.Size = new System.Drawing.Size(298, 22);
			menuMatchShow.Text = "照合の結果の画面を表示";
			menuMatchShow.Click += menuMatchShow_Click;
			// 
			// menuProposeRange
			// 
			menuProposeRange.Name = "menuProposeRange";
			menuProposeRange.ShortcutKeyDisplayString = "G";
			menuProposeRange.Size = new System.Drawing.Size(298, 22);
			menuProposeRange.Text = "選択中のセリフの範囲案を提示(テスト機能)";
			menuProposeRange.Click += menuProposeRange_Click;
			// 
			// menuAutoPropose
			// 
			menuAutoPropose.CheckOnClick = true;
			menuAutoPropose.Name = "menuAutoPropose";
			menuAutoPropose.Size = new System.Drawing.Size(298, 22);
			menuAutoPropose.Text = "確定したら、次のセリフの範囲案を自動で提示";
			// 
			// menuReadingSettings
			// 
			menuReadingSettings.Name = "menuReadingSettings";
			menuReadingSettings.Size = new System.Drawing.Size(298, 22);
			menuReadingSettings.Text = "読み仮名の設定(MeCab)...";
			menuReadingSettings.Click += menuReadingSettings_Click;
			// 
			// menuInspect
			// 
			menuInspect.Name = "menuInspect";
			menuInspect.Size = new System.Drawing.Size(298, 22);
			menuInspect.Text = "確定したテイクの検品...";
			menuInspect.Click += menuInspect_Click;
			// 
			// menuProposalLogShow
			// 
			menuProposalLogShow.Name = "menuProposalLogShow";
			menuProposalLogShow.Size = new System.Drawing.Size(298, 22);
			menuProposalLogShow.Text = "範囲案の採用ログを表示...";
			menuProposalLogShow.Click += menuProposalLogShow_Click;
			// 
			// menuProposalLogEnable
			// 
			menuProposalLogEnable.Checked = true;
			menuProposalLogEnable.CheckOnClick = true;
			menuProposalLogEnable.CheckState = System.Windows.Forms.CheckState.Checked;
			menuProposalLogEnable.Name = "menuProposalLogEnable";
			menuProposalLogEnable.Size = new System.Drawing.Size(298, 22);
			menuProposalLogEnable.Text = "範囲案の採用ログを記録する";
			menuProposalLogEnable.Click += menuProposalLogEnable_Click;
			// 
			// menuPlay
			// 
			menuPlay.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuPlayStop, menuMiddleClickPlay, menuPlaySpeed, menuPitchHold });
			menuPlay.Name = "menuPlay";
			menuPlay.Size = new System.Drawing.Size(58, 20);
			menuPlay.Text = "再生(&P)";
			menuPlay.Visible = false;
			// 
			// menuPlayStop
			// 
			menuPlayStop.Name = "menuPlayStop";
			menuPlayStop.ShortcutKeyDisplayString = "Space";
			menuPlayStop.Size = new System.Drawing.Size(287, 22);
			menuPlayStop.Text = "再生 / 停止";
			menuPlayStop.Click += menuPlayStop_Click;
			// 
			// menuMiddleClickPlay
			// 
			menuMiddleClickPlay.Checked = true;
			menuMiddleClickPlay.CheckOnClick = true;
			menuMiddleClickPlay.CheckState = System.Windows.Forms.CheckState.Checked;
			menuMiddleClickPlay.Name = "menuMiddleClickPlay";
			menuMiddleClickPlay.Size = new System.Drawing.Size(287, 22);
			menuMiddleClickPlay.Text = "波形を中クリックしたら、その位置から再生";
			menuMiddleClickPlay.Click += menuMiddleClickPlay_Click;
			// 
			// menuPlaySpeed
			// 
			menuPlaySpeed.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuSpeed10, menuSpeed11, menuSpeed12, menuSpeed13, menuSpeed14, menuSpeed15, menuSpeed16, menuSpeed17, menuSpeed18, menuSpeed19, menuSpeed20 });
			menuPlaySpeed.Name = "menuPlaySpeed";
			menuPlaySpeed.Size = new System.Drawing.Size(287, 22);
			menuPlaySpeed.Text = "再生速度  ( [ : 遅く  /  ] : 速く  ※0.1倍ずつ )";
			// 
			// menuSpeed10
			// 
			menuSpeed10.Name = "menuSpeed10";
			menuSpeed10.Size = new System.Drawing.Size(104, 22);
			menuSpeed10.Tag = "1.0";
			menuSpeed10.Text = "1.0 倍";
			menuSpeed10.Click += menuSpeedItem_Click;
			// 
			// menuSpeed11
			// 
			menuSpeed11.Name = "menuSpeed11";
			menuSpeed11.Size = new System.Drawing.Size(104, 22);
			menuSpeed11.Tag = "1.1";
			menuSpeed11.Text = "1.1 倍";
			menuSpeed11.Click += menuSpeedItem_Click;
			// 
			// menuSpeed12
			// 
			menuSpeed12.Name = "menuSpeed12";
			menuSpeed12.Size = new System.Drawing.Size(104, 22);
			menuSpeed12.Tag = "1.2";
			menuSpeed12.Text = "1.2 倍";
			menuSpeed12.Click += menuSpeedItem_Click;
			// 
			// menuSpeed13
			// 
			menuSpeed13.Name = "menuSpeed13";
			menuSpeed13.Size = new System.Drawing.Size(104, 22);
			menuSpeed13.Tag = "1.3";
			menuSpeed13.Text = "1.3 倍";
			menuSpeed13.Click += menuSpeedItem_Click;
			// 
			// menuSpeed14
			// 
			menuSpeed14.Name = "menuSpeed14";
			menuSpeed14.Size = new System.Drawing.Size(104, 22);
			menuSpeed14.Tag = "1.4";
			menuSpeed14.Text = "1.4 倍";
			menuSpeed14.Click += menuSpeedItem_Click;
			// 
			// menuSpeed15
			// 
			menuSpeed15.Name = "menuSpeed15";
			menuSpeed15.Size = new System.Drawing.Size(104, 22);
			menuSpeed15.Tag = "1.5";
			menuSpeed15.Text = "1.5 倍";
			menuSpeed15.Click += menuSpeedItem_Click;
			// 
			// menuSpeed16
			// 
			menuSpeed16.Name = "menuSpeed16";
			menuSpeed16.Size = new System.Drawing.Size(104, 22);
			menuSpeed16.Tag = "1.6";
			menuSpeed16.Text = "1.6 倍";
			menuSpeed16.Click += menuSpeedItem_Click;
			// 
			// menuSpeed17
			// 
			menuSpeed17.Name = "menuSpeed17";
			menuSpeed17.Size = new System.Drawing.Size(104, 22);
			menuSpeed17.Tag = "1.7";
			menuSpeed17.Text = "1.7 倍";
			menuSpeed17.Click += menuSpeedItem_Click;
			// 
			// menuSpeed18
			// 
			menuSpeed18.Name = "menuSpeed18";
			menuSpeed18.Size = new System.Drawing.Size(104, 22);
			menuSpeed18.Tag = "1.8";
			menuSpeed18.Text = "1.8 倍";
			menuSpeed18.Click += menuSpeedItem_Click;
			// 
			// menuSpeed19
			// 
			menuSpeed19.Name = "menuSpeed19";
			menuSpeed19.Size = new System.Drawing.Size(104, 22);
			menuSpeed19.Tag = "1.9";
			menuSpeed19.Text = "1.9 倍";
			menuSpeed19.Click += menuSpeedItem_Click;
			// 
			// menuSpeed20
			// 
			menuSpeed20.Name = "menuSpeed20";
			menuSpeed20.Size = new System.Drawing.Size(104, 22);
			menuSpeed20.Tag = "2.0";
			menuSpeed20.Text = "2.0 倍";
			menuSpeed20.Click += menuSpeedItem_Click;
			// 
			// menuPitchHold
			// 
			menuPitchHold.Checked = true;
			menuPitchHold.CheckOnClick = true;
			menuPitchHold.CheckState = System.Windows.Forms.CheckState.Checked;
			menuPitchHold.Name = "menuPitchHold";
			menuPitchHold.Size = new System.Drawing.Size(287, 22);
			menuPitchHold.Text = "速くしても、音の高さを保つ";
			menuPitchHold.Click += menuPitchHold_Click;
			// 
			// menuHelp
			// 
			menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuShortcuts, menuAbout });
			menuHelp.Name = "menuHelp";
			menuHelp.Size = new System.Drawing.Size(65, 20);
			menuHelp.Text = "ヘルプ(&H)";
			// 
			// menuShortcuts
			// 
			menuShortcuts.Name = "menuShortcuts";
			menuShortcuts.Size = new System.Drawing.Size(186, 22);
			menuShortcuts.Text = "操作・ショートカット一覧";
			menuShortcuts.Click += menuShortcuts_Click;
			// 
			// menuAbout
			// 
			menuAbout.Name = "menuAbout";
			menuAbout.Size = new System.Drawing.Size(186, 22);
			menuAbout.Text = "バージョン情報";
			menuAbout.Click += menuAbout_Click;
			// 
			// toolStrip1
			// 
			toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripLabelFile, toolStripComboBoxFile, toolStripSeparator1, toolStripSeparator4, tsbPrevLine, toolStripSeparator3, tsbNextLine, toolStripSeparator5, toolStripButton1 });
			toolStrip1.Location = new System.Drawing.Point(0, 24);
			toolStrip1.Name = "toolStrip1";
			toolStrip1.Size = new System.Drawing.Size(1280, 25);
			toolStrip1.TabIndex = 1;
			// 
			// toolStripLabelFile
			// 
			toolStripLabelFile.Name = "toolStripLabelFile";
			toolStripLabelFile.Size = new System.Drawing.Size(68, 22);
			toolStripLabelFile.Text = "音声ファイル:";
			// 
			// toolStripComboBoxFile
			// 
			toolStripComboBoxFile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			toolStripComboBoxFile.DropDownWidth = 640;
			toolStripComboBoxFile.Name = "toolStripComboBoxFile";
			toolStripComboBoxFile.Size = new System.Drawing.Size(540, 25);
			toolStripComboBoxFile.SelectedIndexChanged += toolStripComboBoxFile_SelectedIndexChanged;
			// 
			// toolStripSeparator1
			// 
			toolStripSeparator1.Name = "toolStripSeparator1";
			toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
			// 
			// toolStripSeparator4
			// 
			toolStripSeparator4.Name = "toolStripSeparator4";
			toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
			// 
			// tsbPrevLine
			// 
			tsbPrevLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			tsbPrevLine.Name = "tsbPrevLine";
			tsbPrevLine.Size = new System.Drawing.Size(74, 22);
			tsbPrevLine.Text = "◀ 前のセリフ";
			tsbPrevLine.Click += tsbPrevLine_Click;
			// 
			// toolStripSeparator3
			// 
			toolStripSeparator3.Name = "toolStripSeparator3";
			toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
			// 
			// tsbNextLine
			// 
			tsbNextLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			tsbNextLine.Name = "tsbNextLine";
			tsbNextLine.Size = new System.Drawing.Size(74, 22);
			tsbNextLine.Text = "次のセリフ ▶";
			tsbNextLine.Click += tsbNextLine_Click;
			// 
			// toolStripSeparator5
			// 
			toolStripSeparator5.Name = "toolStripSeparator5";
			toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
			// 
			// toolStripButton1
			// 
			toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			toolStripButton1.Image = (System.Drawing.Image)resources.GetObject("toolStripButton1.Image");
			toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
			toolStripButton1.Name = "toolStripButton1";
			toolStripButton1.Size = new System.Drawing.Size(75, 22);
			toolStripButton1.Text = "✔️文字起こし";
			toolStripButton1.Click += toolStripButton1_Click;
			// 
			// statusStrip1
			// 
			statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripStatusLabelMessage, toolStripStatusLabelTranscribe, toolStripStatusLabelPos, toolStripStatusLabelSel, toolStripStatusLabelZoom, toolStripStatusLabelFormat, toolStripStatusLabelSpeed });
			statusStrip1.Location = new System.Drawing.Point(0, 776);
			statusStrip1.Name = "statusStrip1";
			statusStrip1.Size = new System.Drawing.Size(1280, 24);
			statusStrip1.TabIndex = 2;
			// 
			// toolStripStatusLabelMessage
			// 
			toolStripStatusLabelMessage.Name = "toolStripStatusLabelMessage";
			toolStripStatusLabelMessage.Size = new System.Drawing.Size(1070, 19);
			toolStripStatusLabelMessage.Spring = true;
			toolStripStatusLabelMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// toolStripStatusLabelTranscribe
			// 
			toolStripStatusLabelTranscribe.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			toolStripStatusLabelTranscribe.Name = "toolStripStatusLabelTranscribe";
			toolStripStatusLabelTranscribe.Size = new System.Drawing.Size(4, 19);
			// 
			// toolStripStatusLabelPos
			// 
			toolStripStatusLabelPos.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			toolStripStatusLabelPos.Name = "toolStripStatusLabelPos";
			toolStripStatusLabelPos.Size = new System.Drawing.Size(46, 19);
			toolStripStatusLabelPos.Text = "位置: -";
			// 
			// toolStripStatusLabelSel
			// 
			toolStripStatusLabelSel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			toolStripStatusLabelSel.Name = "toolStripStatusLabelSel";
			toolStripStatusLabelSel.Size = new System.Drawing.Size(53, 19);
			toolStripStatusLabelSel.Text = "選択なし";
			// 
			// toolStripStatusLabelZoom
			// 
			toolStripStatusLabelZoom.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			toolStripStatusLabelZoom.Name = "toolStripStatusLabelZoom";
			toolStripStatusLabelZoom.Size = new System.Drawing.Size(4, 19);
			toolStripStatusLabelZoom.Visible = false;
			// 
			// toolStripStatusLabelFormat
			// 
			toolStripStatusLabelFormat.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			toolStripStatusLabelFormat.Name = "toolStripStatusLabelFormat";
			toolStripStatusLabelFormat.Size = new System.Drawing.Size(4, 19);
			toolStripStatusLabelFormat.Visible = false;
			// 
			// toolStripStatusLabelSpeed
			// 
			toolStripStatusLabelSpeed.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			toolStripStatusLabelSpeed.Name = "toolStripStatusLabelSpeed";
			toolStripStatusLabelSpeed.Size = new System.Drawing.Size(92, 19);
			toolStripStatusLabelSpeed.Text = "再生速度 1.0 倍";
			// 
			// panelHeader
			// 
			panelHeader.BackColor = System.Drawing.Color.FromArgb(30, 34, 44);
			panelHeader.Controls.Add(labelProgress);
			panelHeader.Controls.Add(labelLineText);
			panelHeader.Controls.Add(labelTakeInfo);
			panelHeader.Controls.Add(labelVoice);
			panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
			panelHeader.Location = new System.Drawing.Point(0, 49);
			panelHeader.Name = "panelHeader";
			panelHeader.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
			panelHeader.Size = new System.Drawing.Size(1280, 176);
			panelHeader.TabIndex = 3;
			// 
			// labelProgress
			// 
			labelProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			labelProgress.Font = new System.Drawing.Font("Yu Gothic UI", 10F);
			labelProgress.ForeColor = System.Drawing.Color.FromArgb(170, 176, 190);
			labelProgress.Location = new System.Drawing.Point(786, 10);
			labelProgress.Name = "labelProgress";
			labelProgress.Size = new System.Drawing.Size(480, 24);
			labelProgress.TabIndex = 4;
			labelProgress.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			labelProgress.Visible = false;
			// 
			// labelLineText
			// 
			labelLineText.Dock = System.Windows.Forms.DockStyle.Fill;
			labelLineText.Font = new System.Drawing.Font("Yu Gothic UI", 20F);
			labelLineText.ForeColor = System.Drawing.Color.Gainsboro;
			labelLineText.Location = new System.Drawing.Point(14, 46);
			labelLineText.Name = "labelLineText";
			labelLineText.Size = new System.Drawing.Size(1252, 100);
			labelLineText.TabIndex = 3;
			labelLineText.SizeChanged += labelLineText_SizeChanged;
			// 
			// labelTakeInfo
			// 
			labelTakeInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
			labelTakeInfo.Font = new System.Drawing.Font("Yu Gothic UI", 10.5F, System.Drawing.FontStyle.Bold);
			labelTakeInfo.ForeColor = System.Drawing.Color.FromArgb(150, 210, 255);
			labelTakeInfo.Location = new System.Drawing.Point(14, 146);
			labelTakeInfo.Name = "labelTakeInfo";
			labelTakeInfo.Size = new System.Drawing.Size(1252, 24);
			labelTakeInfo.TabIndex = 2;
			labelTakeInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// labelVoice
			// 
			labelVoice.Dock = System.Windows.Forms.DockStyle.Top;
			labelVoice.Font = new System.Drawing.Font("Yu Gothic UI", 20F, System.Drawing.FontStyle.Bold);
			labelVoice.ForeColor = System.Drawing.Color.White;
			labelVoice.Location = new System.Drawing.Point(14, 6);
			labelVoice.Name = "labelVoice";
			labelVoice.Size = new System.Drawing.Size(1252, 40);
			labelVoice.TabIndex = 0;
			labelVoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// panelCenter
			// 
			panelCenter.Controls.Add(waveform);
			panelCenter.Controls.Add(transcriptLane);
			panelCenter.Controls.Add(overview);
			panelCenter.Controls.Add(hScrollBar1);
			panelCenter.Controls.Add(toolStripView);
			panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
			panelCenter.Location = new System.Drawing.Point(0, 225);
			panelCenter.Name = "panelCenter";
			panelCenter.Size = new System.Drawing.Size(1280, 551);
			panelCenter.TabIndex = 4;
			// 
			// waveform
			// 
			waveform.BackColor = System.Drawing.Color.FromArgb(24, 26, 30);
			waveform.Cursor = System.Windows.Forms.Cursors.Cross;
			waveform.Dock = System.Windows.Forms.DockStyle.Fill;
			waveform.ForeColor = System.Drawing.Color.Gainsboro;
			waveform.Location = new System.Drawing.Point(0, 0);
			waveform.Name = "waveform";
			waveform.Size = new System.Drawing.Size(1280, 407);
			waveform.TabIndex = 0;
			waveform.TabStop = false;
			waveform.ViewChanged += waveform_ViewChanged;
			waveform.SelectionChanged += waveform_SelectionChanged;
			waveform.CursorFrameChanged += waveform_CursorFrameChanged;
			waveform.HoverFrameChanged += waveform_HoverFrameChanged;
			waveform.TakeDoubleClicked += waveform_TakeDoubleClicked;
			waveform.RightClicked += waveform_RightClicked;
			waveform.MiddleClicked += waveform_MiddleClicked;
			waveform.SelectionDragCompleted += waveform_SelectionDragCompleted;
			waveform.Click += waveform_Click;
			// 
			// transcriptLane
			// 
			transcriptLane.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
			transcriptLane.Dock = System.Windows.Forms.DockStyle.Bottom;
			transcriptLane.Location = new System.Drawing.Point(0, 407);
			transcriptLane.Name = "transcriptLane";
			transcriptLane.Size = new System.Drawing.Size(1280, 46);
			transcriptLane.TabIndex = 3;
			transcriptLane.SegmentDoubleClicked += transcriptLane_SegmentDoubleClicked;
			// 
			// overview
			// 
			overview.BackColor = System.Drawing.Color.FromArgb(18, 20, 24);
			overview.Dock = System.Windows.Forms.DockStyle.Bottom;
			overview.Location = new System.Drawing.Point(0, 453);
			overview.Name = "overview";
			overview.Size = new System.Drawing.Size(1280, 56);
			overview.TabIndex = 1;
			overview.NavigateRequested += overview_NavigateRequested;
			// 
			// hScrollBar1
			// 
			hScrollBar1.Dock = System.Windows.Forms.DockStyle.Bottom;
			hScrollBar1.Enabled = false;
			hScrollBar1.Location = new System.Drawing.Point(0, 509);
			hScrollBar1.Name = "hScrollBar1";
			hScrollBar1.Size = new System.Drawing.Size(1280, 17);
			hScrollBar1.TabIndex = 2;
			hScrollBar1.Scroll += hScrollBar1_Scroll;
			// 
			// toolStripView
			// 
			toolStripView.Dock = System.Windows.Forms.DockStyle.Bottom;
			toolStripView.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
			toolStripView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { toolStripLabelView, tsbShowAdopted, tsbShowOther, tsbShowCut, tsbShowSpeech, tsbShowLabels, tsbShowTranscript, toolStripSeparator6, toolStripSeparator7, tsbAutoFitNew, tsbAutoFitEdge });
			toolStripView.Location = new System.Drawing.Point(0, 526);
			toolStripView.Name = "toolStripView";
			toolStripView.Size = new System.Drawing.Size(1280, 25);
			toolStripView.TabIndex = 3;
			// 
			// toolStripLabelView
			// 
			toolStripLabelView.Name = "toolStripLabelView";
			toolStripLabelView.Size = new System.Drawing.Size(68, 22);
			toolStripLabelView.Text = "範囲の表示:";
			// 
			// tsbShowAdopted
			// 
			tsbShowAdopted.Checked = true;
			tsbShowAdopted.CheckOnClick = true;
			tsbShowAdopted.CheckState = System.Windows.Forms.CheckState.Checked;
			tsbShowAdopted.Name = "tsbShowAdopted";
			tsbShowAdopted.Size = new System.Drawing.Size(79, 22);
			tsbShowAdopted.Text = "採用テイク (1)";
			tsbShowAdopted.Click += tsbShowAdopted_Click;
			// 
			// tsbShowOther
			// 
			tsbShowOther.Checked = true;
			tsbShowOther.CheckOnClick = true;
			tsbShowOther.CheckState = System.Windows.Forms.CheckState.Checked;
			tsbShowOther.Name = "tsbShowOther";
			tsbShowOther.Size = new System.Drawing.Size(63, 22);
			tsbShowOther.Text = "リテイク (2)";
			tsbShowOther.Click += tsbShowOther_Click;
			// 
			// tsbShowCut
			// 
			tsbShowCut.Checked = true;
			tsbShowCut.CheckOnClick = true;
			tsbShowCut.CheckState = System.Windows.Forms.CheckState.Checked;
			tsbShowCut.Name = "tsbShowCut";
			tsbShowCut.Size = new System.Drawing.Size(122, 22);
			tsbShowCut.Text = "候補: 切り出し範囲 (3)";
			tsbShowCut.Click += tsbShowCut_Click;
			// 
			// tsbShowSpeech
			// 
			tsbShowSpeech.Checked = true;
			tsbShowSpeech.CheckOnClick = true;
			tsbShowSpeech.CheckState = System.Windows.Forms.CheckState.Checked;
			tsbShowSpeech.Name = "tsbShowSpeech";
			tsbShowSpeech.Size = new System.Drawing.Size(123, 22);
			tsbShowSpeech.Text = "候補: 音のある区間 (4)";
			tsbShowSpeech.Click += tsbShowSpeech_Click;
			// 
			// tsbShowLabels
			// 
			tsbShowLabels.Checked = true;
			tsbShowLabels.CheckOnClick = true;
			tsbShowLabels.CheckState = System.Windows.Forms.CheckState.Checked;
			tsbShowLabels.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			tsbShowLabels.Name = "tsbShowLabels";
			tsbShowLabels.Size = new System.Drawing.Size(106, 22);
			tsbShowLabels.Text = "ボイス名のラベル (5)";
			tsbShowLabels.Click += tsbShowLabels_Click;
			// 
			// tsbShowTranscript
			// 
			tsbShowTranscript.Checked = true;
			tsbShowTranscript.CheckOnClick = true;
			tsbShowTranscript.CheckState = System.Windows.Forms.CheckState.Checked;
			tsbShowTranscript.Name = "tsbShowTranscript";
			tsbShowTranscript.Size = new System.Drawing.Size(77, 22);
			tsbShowTranscript.Text = "書き起こし (6)";
			tsbShowTranscript.Click += tsbShowTranscript_Click;
			// 
			// toolStripSeparator6
			// 
			toolStripSeparator6.Name = "toolStripSeparator6";
			toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
			// 
			// toolStripSeparator7
			// 
			toolStripSeparator7.Name = "toolStripSeparator7";
			toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
			// 
			// tsbAutoFitNew
			// 
			tsbAutoFitNew.CheckOnClick = true;
			tsbAutoFitNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			tsbAutoFitNew.Name = "tsbAutoFitNew";
			tsbAutoFitNew.Size = new System.Drawing.Size(113, 22);
			tsbAutoFitNew.Text = "自動フィット: 新規 (7)";
			tsbAutoFitNew.ToolTipText = "ドラッグで新しい範囲を作ったとき、自動で、無音+ギャップの位置に合わせる(Shiftを押している間は、無効)";
			tsbAutoFitNew.Click += tsbAutoFitNew_Click;
			// 
			// tsbAutoFitEdge
			// 
			tsbAutoFitEdge.CheckOnClick = true;
			tsbAutoFitEdge.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			tsbAutoFitEdge.Name = "tsbAutoFitEdge";
			tsbAutoFitEdge.Size = new System.Drawing.Size(101, 22);
			tsbAutoFitEdge.Text = "自動フィット: 端 (8)";
			tsbAutoFitEdge.ToolTipText = "範囲の開始・終了を調整したとき、編集した端だけを、無音+ギャップの位置に合わせる(Shiftを押している間は、無効)";
			tsbAutoFitEdge.Click += tsbAutoFitEdge_Click;
			// 
			// timerPlay
			// 
			timerPlay.Interval = 33;
			timerPlay.Tick += timerPlay_Tick;
			// 
			// timerAutoSave
			// 
			timerAutoSave.Enabled = true;
			timerAutoSave.Interval = 60000;
			timerAutoSave.Tick += timerAutoSave_Tick;
			// 
			// MainForm
			// 
			AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			ClientSize = new System.Drawing.Size(1280, 800);
			Controls.Add(panelCenter);
			Controls.Add(panelHeader);
			Controls.Add(toolStrip1);
			Controls.Add(statusStrip1);
			Controls.Add(menuStrip1);
			MainMenuStrip = menuStrip1;
			MinimumSize = new System.Drawing.Size(900, 600);
			Name = "MainForm";
			StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			Text = "AudioLineCutter";
			FormClosing += MainForm_FormClosing;
			Shown += MainForm_Shown;
			menuStrip1.ResumeLayout(false);
			menuStrip1.PerformLayout();
			toolStrip1.ResumeLayout(false);
			toolStrip1.PerformLayout();
			statusStrip1.ResumeLayout(false);
			statusStrip1.PerformLayout();
			panelHeader.ResumeLayout(false);
			panelCenter.ResumeLayout(false);
			panelCenter.PerformLayout();
			toolStripView.ResumeLayout(false);
			toolStripView.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuNew;
        private System.Windows.Forms.ToolStripMenuItem menuOpen;
        private System.Windows.Forms.ToolStripMenuItem menuSave;
        private System.Windows.Forms.ToolStripMenuItem menuSaveAs;
        private System.Windows.Forms.ToolStripSeparator menuSep1;
        private System.Windows.Forms.ToolStripMenuItem menuAddAudio;
        private System.Windows.Forms.ToolStripMenuItem menuRemoveAudio;
        private System.Windows.Forms.ToolStripSeparator menuSep2;
        private System.Windows.Forms.ToolStripMenuItem menuOutputFolder;
        private System.Windows.Forms.ToolStripMenuItem menuExport;
        private System.Windows.Forms.ToolStripMenuItem menuExportChanged;
        private System.Windows.Forms.ToolStripMenuItem menuExportSelected;
        private System.Windows.Forms.ToolStripMenuItem menuExportCurrent;
        private System.Windows.Forms.ToolStripMenuItem menuUpdateTake;
        private System.Windows.Forms.ToolStripSeparator menuSep3;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuEdit;
        private System.Windows.Forms.ToolStripMenuItem menuUndo;
        private System.Windows.Forms.ToolStripMenuItem menuRedo;
        private System.Windows.Forms.ToolStripMenuItem menuClearSelection;
        private System.Windows.Forms.ToolStripMenuItem menuView;
        private System.Windows.Forms.ToolStripMenuItem menuZoomIn;
        private System.Windows.Forms.ToolStripMenuItem menuZoomOut;
        private System.Windows.Forms.ToolStripMenuItem menuZoomFull;
        private System.Windows.Forms.ToolStripMenuItem menuGoTo;
        private System.Windows.Forms.ToolStripMenuItem menuAmpUp;
        private System.Windows.Forms.ToolStripMenuItem menuAmpDown;
        private System.Windows.Forms.ToolStripMenuItem menuDisplaySettings;
        private System.Windows.Forms.ToolStripSeparator menuSep4;
        private System.Windows.Forms.ToolStripMenuItem menuLineList;
        private System.Windows.Forms.ToolStripMenuItem menuSilence;
        private System.Windows.Forms.ToolStripMenuItem menuSilenceSettings;
        private System.Windows.Forms.ToolStripMenuItem menuSnap;
        private System.Windows.Forms.ToolStripMenuItem menuClickSelect;
        private System.Windows.Forms.ToolStripMenuItem menuSkipAssigned;
        private System.Windows.Forms.ToolStripMenuItem menuAutoSelectNext;
        private System.Windows.Forms.ToolStripSeparator menuSep5;
        private System.Windows.Forms.ToolStripMenuItem menuNextCandidate;
        private System.Windows.Forms.ToolStripMenuItem menuPrevCandidate;
        private System.Windows.Forms.ToolStripMenuItem menuFitSelection;
        private System.Windows.Forms.ToolStripMenuItem menuTranscribe;
        private System.Windows.Forms.ToolStripMenuItem menuWhisperSettings;
        private System.Windows.Forms.ToolStripMenuItem menuTranscribeStart;
        private System.Windows.Forms.ToolStripMenuItem menuTranscribeStop;
        private System.Windows.Forms.ToolStripMenuItem menuTranscribeClear;
        private System.Windows.Forms.ToolStripSeparator menuSep6;
        private System.Windows.Forms.ToolStripMenuItem menuTranscribeLog;
        private System.Windows.Forms.ToolStripMenuItem menuMatch;
        private System.Windows.Forms.ToolStripMenuItem menuMatchRun;
        private System.Windows.Forms.ToolStripMenuItem menuMatchShow;
        private System.Windows.Forms.ToolStripMenuItem menuProposeRange;
        private System.Windows.Forms.ToolStripMenuItem menuAutoPropose;
        private System.Windows.Forms.ToolStripMenuItem menuReadingSettings;
        private System.Windows.Forms.ToolStripMenuItem menuInspect;
        private System.Windows.Forms.ToolStripMenuItem menuProposalLogShow;
        private System.Windows.Forms.ToolStripMenuItem menuProposalLogEnable;
        private System.Windows.Forms.ToolStripMenuItem menuPlay;
        private System.Windows.Forms.ToolStripMenuItem menuPlayStop;
        private System.Windows.Forms.ToolStripMenuItem menuMiddleClickPlay;
        private System.Windows.Forms.ToolStripMenuItem menuPlaySpeed;
        private System.Windows.Forms.ToolStripMenuItem menuPitchHold;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed10;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed11;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed12;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed13;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed14;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed15;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed16;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed17;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed18;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed19;
        private System.Windows.Forms.ToolStripMenuItem menuSpeed20;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuShortcuts;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabelFile;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBoxFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tsbNextLine;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelMessage;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelTranscribe;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelPos;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelSel;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelZoom;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelFormat;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelSpeed;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Label labelLineText;
        private System.Windows.Forms.Label labelTakeInfo;
        private System.Windows.Forms.Label labelVoice;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.ToolStrip toolStripView;
        private System.Windows.Forms.ToolStripLabel toolStripLabelView;
        private System.Windows.Forms.ToolStripButton tsbShowAdopted;
        private System.Windows.Forms.ToolStripButton tsbShowOther;
        private System.Windows.Forms.ToolStripButton tsbShowCut;
        private System.Windows.Forms.ToolStripButton tsbShowSpeech;
        private System.Windows.Forms.ToolStripButton tsbShowLabels;
        private System.Windows.Forms.ToolStripButton tsbShowTranscript;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripButton tsbAutoFitNew;
        private System.Windows.Forms.ToolStripButton tsbAutoFitEdge;
        private AudioLineCutter.Controls.WaveformControl waveform;
        private AudioLineCutter.Controls.TranscriptLane transcriptLane;
        private AudioLineCutter.Controls.OverviewControl overview;
        private System.Windows.Forms.HScrollBar hScrollBar1;
        private System.Windows.Forms.Timer timerPlay;
        private System.Windows.Forms.Timer timerAutoSave;
		private System.Windows.Forms.ToolStripButton tsbPrevLine;
		private System.Windows.Forms.ToolStripButton toolStripButton1;
	}
}
