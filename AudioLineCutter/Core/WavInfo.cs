using System;
using System.IO;
using System.Text;

namespace AudioLineCutter.Core
{
    /// <summary>WAVファイルの形式情報。</summary>
    public sealed class WavInfo
    {
        public string Path { get; set; }
        public int Channels { get; set; }
        public int SampleRate { get; set; }
        public int BitsPerSample { get; set; }
        public bool IsFloat { get; set; }
        public int BlockAlign { get; set; }
        public long DataOffset { get; set; }
        public long DataLength { get; set; }
        /// <summary>元ファイルのfmtチャンク本体(書き出し時にそのまま再利用する)。</summary>
        public byte[] FmtChunk { get; set; }
        public long FileSize { get; set; }
        public DateTime LastWriteUtc { get; set; }

        public long FrameCount
        {
            get { return BlockAlign > 0 ? DataLength / BlockAlign : 0; }
        }

        public string FormatDescription
        {
            get
            {
                string ch = Channels == 1 ? "モノラル" : (Channels == 2 ? "ステレオ" : Channels + "ch");
                string kind = IsFloat ? "float" : "PCM";
                return SampleRate + "Hz / " + BitsPerSample + "bit " + kind + " / " + ch;
            }
        }
    }

    public static class WavParser
    {
        public static WavInfo Parse(string path)
        {
            FileInfo fi = new FileInfo(path);
            if (!fi.Exists) throw new FileNotFoundException("ファイルが見つかりません。", path);

            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BinaryReader br = new BinaryReader(fs))
            {
                if (fs.Length < 12) throw new InvalidDataException("WAVファイルとして小さすぎます。");

                string riff = ReadId(br);
                if (riff != "RIFF")
                    throw new InvalidDataException("RIFF形式のWAVファイルではありません。(RF64などは未対応です)");
                br.ReadUInt32();
                string wave = ReadId(br);
                if (wave != "WAVE")
                    throw new InvalidDataException("WAVE形式ではありません。");

                WavInfo info = new WavInfo();
                info.Path = fi.FullName;
                info.FileSize = fi.Length;
                info.LastWriteUtc = fi.LastWriteTimeUtc;

                bool gotFmt = false;
                bool gotData = false;

                while (fs.Position + 8 <= fs.Length && !(gotFmt && gotData))
                {
                    string id = ReadId(br);
                    uint size = br.ReadUInt32();
                    long bodyStart = fs.Position;
                    long remaining = fs.Length - bodyStart;
                    bool unskippable = false;

                    if (id == "fmt ")
                    {
                        if (size < 16 || size > 4096) throw new InvalidDataException("fmtチャンクが不正です。");
                        byte[] fmt = br.ReadBytes((int)size);
                        if (fmt.Length < 16) throw new InvalidDataException("fmtチャンクが不正です。");

                        int tag = BitConverter.ToUInt16(fmt, 0);
                        int channels = BitConverter.ToUInt16(fmt, 2);
                        int rate = BitConverter.ToInt32(fmt, 4);
                        int bits = BitConverter.ToUInt16(fmt, 14);

                        int effectiveTag = tag;
                        if (tag == 0xFFFE)
                        {
                            if (fmt.Length < 26) throw new InvalidDataException("WAVE_FORMAT_EXTENSIBLEのfmtチャンクが不正です。");
                            effectiveTag = BitConverter.ToUInt16(fmt, 24);
                        }

                        if (effectiveTag != 1 && effectiveTag != 3)
                            throw new InvalidDataException("未対応のWAV形式です(圧縮形式など)。PCMまたはfloatのWAVのみ対応しています。");
                        if (channels < 1 || channels > 16) throw new InvalidDataException("チャンネル数が不正です。");
                        if (rate <= 0) throw new InvalidDataException("サンプリング周波数が不正です。");

                        bool isFloat = effectiveTag == 3;
                        if (isFloat)
                        {
                            if (bits != 32 && bits != 64) throw new InvalidDataException("未対応のfloat形式です。");
                        }
                        else
                        {
                            if (bits != 8 && bits != 16 && bits != 24 && bits != 32)
                                throw new InvalidDataException("未対応のビット深度です: " + bits + "bit");
                        }

                        info.Channels = channels;
                        info.SampleRate = rate;
                        info.BitsPerSample = bits;
                        info.IsFloat = isFloat;
                        info.BlockAlign = channels * (bits / 8);
                        info.FmtChunk = fmt;
                        gotFmt = true;
                    }
                    else if (id == "data")
                    {
                        long len = size;
                        if (size == 0xFFFFFFFFu || len > remaining || size == 0)
                        {
                            len = remaining;
                            unskippable = true;
                        }
                        info.DataOffset = bodyStart;
                        info.DataLength = len;
                        gotData = true;
                    }

                    if (unskippable) break;

                    long next = bodyStart + (long)size + (long)(size & 1);
                    if (next > fs.Length) break;
                    fs.Position = next;
                }

                if (!gotFmt) throw new InvalidDataException("fmtチャンクが見つかりません。");
                if (!gotData) throw new InvalidDataException("dataチャンクが見つかりません。");
                if (info.BlockAlign <= 0) throw new InvalidDataException("フォーマット情報が不正です。");

                // 端数バイトは切り捨てる
                info.DataLength = info.DataLength - (info.DataLength % info.BlockAlign);
                return info;
            }
        }

        private static string ReadId(BinaryReader br)
        {
            byte[] b = br.ReadBytes(4);
            if (b.Length < 4) return "";
            return Encoding.ASCII.GetString(b);
        }
    }
}
