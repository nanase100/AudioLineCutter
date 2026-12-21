using System;

namespace AudioLineCutter.Core
{
    /// <summary>
    /// 波形上に表示する各種範囲の、表示/非表示・色・濃さ。
    /// 色は 0xRRGGBB の整数、濃さは0～100(%)で持つ。プロジェクトではなく、アプリ全体の設定として保存される。
    /// </summary>
    public sealed class DisplaySettings
    {
        public bool ShowAdoptedTakes { get; set; } = true;
        public int AdoptedColor { get; set; } = 0x46C85A;
        public int AdoptedOpacity { get; set; } = 22;

        public bool ShowOtherTakes { get; set; } = true;
        public int OtherColor { get; set; } = 0xFFA028;
        public int OtherOpacity { get; set; } = 22;

        public bool ShowCandidateCut { get; set; } = true;
        public int CandidateCutColor { get; set; } = 0xB07CF0;
        public int CandidateCutOpacity { get; set; } = 10;

        public bool ShowCandidateSpeech { get; set; } = true;
        public int CandidateSpeechColor { get; set; } = 0xB07CF0;
        public int CandidateSpeechOpacity { get; set; } = 15;

        public int SelectionColor { get; set; } = 0x508CFF;
        public int SelectionOpacity { get; set; } = 27;

        /// <summary>テイクの帯に、ボイス名のラベルを表示する。</summary>
        public bool ShowTakeLabels { get; set; } = true;

        /// <summary>波形の下に、書き起こしの文字を表示する。</summary>
        public bool ShowTranscript { get; set; } = true;

        /// <summary>書き起こしの文字の色。</summary>
        public int TranscriptColor { get; set; } = 0xE6D78C;

        /// <summary>波形の波線そのものの色。</summary>
        public int WaveColor { get; set; } = 0x78C8FF;

        /// <summary>波形の背景(下地)の色。</summary>
        public int BackgroundColor { get; set; } = 0x181A1E;

        public DisplaySettings Clone()
        {
            return (DisplaySettings)MemberwiseClone();
        }

        public void CopyFrom(DisplaySettings o)
        {
            ShowAdoptedTakes = o.ShowAdoptedTakes;
            AdoptedColor = o.AdoptedColor;
            AdoptedOpacity = o.AdoptedOpacity;
            ShowOtherTakes = o.ShowOtherTakes;
            OtherColor = o.OtherColor;
            OtherOpacity = o.OtherOpacity;
            ShowCandidateCut = o.ShowCandidateCut;
            CandidateCutColor = o.CandidateCutColor;
            CandidateCutOpacity = o.CandidateCutOpacity;
            ShowCandidateSpeech = o.ShowCandidateSpeech;
            CandidateSpeechColor = o.CandidateSpeechColor;
            CandidateSpeechOpacity = o.CandidateSpeechOpacity;
            SelectionColor = o.SelectionColor;
            SelectionOpacity = o.SelectionOpacity;
            ShowTakeLabels = o.ShowTakeLabels;
            ShowTranscript = o.ShowTranscript;
            TranscriptColor = o.TranscriptColor;
            WaveColor = o.WaveColor;
            BackgroundColor = o.BackgroundColor;
        }
    }
}
