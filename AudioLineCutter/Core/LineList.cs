using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AudioLineCutter.Core
{
    public sealed class LineEntry
    {
        public int Index { get; set; }
        public string VoiceName { get; set; }
        public string Text { get; set; }
    }

    public sealed class LineListData
    {
        public string Path { get; set; }
        public string EncodingName { get; set; }
        public string Hash { get; set; }
        public List<LineEntry> Lines { get; private set; }
        public List<string> Warnings { get; private set; }

        public LineListData()
        {
            Lines = new List<LineEntry>();
            Warnings = new List<string>();
        }
    }

    /// <summary>台本ツールが出力する「ボイス名[タブ]セリフ内容」形式の一覧.txtを読み込む。</summary>
    public static class LineListLoader
    {
        public static LineListData Load(string path)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            byte[] bytes = File.ReadAllBytes(path);
            LineListData data = new LineListData();
            data.Path = System.IO.Path.GetFullPath(path);
            data.Hash = Convert.ToHexString(SHA1.HashData(bytes));

            string text = Decode(bytes, data);

            string[] rawLines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            Dictionary<string, int> seen = new Dictionary<string, int>(StringComparer.Ordinal);
            List<string> duplicates = new List<string>();
            char[] invalid = System.IO.Path.GetInvalidFileNameChars();

            for (int i = 0; i < rawLines.Length; i++)
            {
                string line = rawLines[i];
                if (line.Trim().Length == 0) continue;

                int tab = line.IndexOf('\t');
                if (tab < 0)
                {
                    data.Warnings.Add((i + 1) + "行目: タブ区切りになっていないため読み飛ばしました。");
                    continue;
                }

                string voice = line.Substring(0, tab).Trim();
                string content = line.Substring(tab + 1);
                if (voice.Length == 0)
                {
                    data.Warnings.Add((i + 1) + "行目: ボイス名が空のため読み飛ばしました。");
                    continue;
                }
                if (voice.IndexOfAny(invalid) >= 0)
                {
                    data.Warnings.Add((i + 1) + "行目: ボイス名にファイル名に使えない文字が含まれています(書き出し時に「_」に置き換えます): " + voice);
                }

                int firstLine;
                if (seen.TryGetValue(voice, out firstLine))
                {
                    if (duplicates.Count < 10)
                        duplicates.Add(voice + " (" + firstLine + "行目と" + (i + 1) + "行目)");
                    continue;
                }
                seen[voice] = i + 1;

                LineEntry entry = new LineEntry();
                entry.Index = data.Lines.Count;
                entry.VoiceName = voice;
                entry.Text = content;
                data.Lines.Add(entry);
            }

            if (duplicates.Count > 0)
            {
                throw new InvalidDataException(
                    "セリフ一覧にボイス名の重複があります。重複を修正してから読み込んでください。\n\n" +
                    string.Join("\n", duplicates));
            }
            if (data.Lines.Count == 0)
                throw new InvalidDataException("セリフが1件も読み込めませんでした。「ボイス名[タブ]セリフ」形式か確認してください。");

            return data;
        }

        private static string Decode(byte[] bytes, LineListData data)
        {
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                data.EncodingName = "UTF-8 (BOM)";
                return new UTF8Encoding(false).GetString(bytes, 3, bytes.Length - 3);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                data.EncodingName = "UTF-16 LE";
                return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
            {
                data.EncodingName = "UTF-16 BE";
                return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
            }

            try
            {
                string s = new UTF8Encoding(false, true).GetString(bytes);
                data.EncodingName = "UTF-8";
                return s;
            }
            catch (DecoderFallbackException)
            {
                data.EncodingName = "Shift_JIS";
                return Encoding.GetEncoding(932).GetString(bytes);
            }
        }
    }
}
