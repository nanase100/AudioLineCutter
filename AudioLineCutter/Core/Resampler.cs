using System;
using System.IO;

namespace AudioLineCutter.Core
{
    /// <summary>モノラルのfloat音声を、16kHzへ変換する(窓付きsincによる、ローパス付きの変換)。Whisperへの入力用。</summary>
    public sealed class Resampler16k
    {
        public const int OutRate = 16000;
        private const int Phases = 256;
        private const int ZeroCrossings = 12;

        private readonly int _inRate;
        private readonly double _step;      // 出力1サンプルあたりの、入力サンプル数
        private readonly int _half;         // フィルタの片側のタップ数
        private readonly float[][] _table;  // [位相][タップ]

        public Resampler16k(int inRate)
        {
            _inRate = inRate;
            _step = (double)inRate / OutRate;

            // 折り返しを防ぐため、出力のナイキスト周波数以下に帯域を制限する
            double fc = 0.5 * 0.92 * Math.Min(1.0, (double)OutRate / inRate); // 入力サンプルあたりのサイクル数(出力のナイキスト周波数より、少し低めに設定)
            double spacing = 1.0 / (2.0 * fc);                          // sincのゼロ交差の間隔(入力サンプル)
            _half = (int)Math.Ceiling(ZeroCrossings * spacing);

            int taps = _half * 2 + 1;
            _table = new float[Phases][];
            for (int p = 0; p < Phases; p++)
            {
                double frac = (double)p / Phases;
                double[] coef = new double[taps];
                double sum = 0.0;
                for (int k = -_half; k <= _half; k++)
                {
                    double x = k - frac;
                    double sinc = Math.Abs(x) < 1e-12 ? 2.0 * fc : Math.Sin(2.0 * Math.PI * fc * x) / (Math.PI * x);
                    double win = 0.5 * (1.0 + Math.Cos(Math.PI * x / (_half + 1)));
                    double c = sinc * win;
                    coef[k + _half] = c;
                    sum += c;
                }
                float[] row = new float[taps];
                for (int i = 0; i < taps; i++) row[i] = (float)(coef[i] / sum);
                _table[p] = row;
            }
        }

        /// <summary>
        /// input[0..inputCount) のうち、[startIndex, startIndex+frameCount) の範囲を、16kHzに変換する。
        /// 範囲の外側の入力(フィルタに必要な前後の部分)も、input にあれば使い、なければ0とみなす。
        /// </summary>
        public float[] Convert(float[] input, int inputCount, int startIndex, int frameCount)
        {
            long outCountL = (long)Math.Round(frameCount / _step);
            if (outCountL < 1) outCountL = 1;
            int outCount = (int)outCountL;
            float[] output = new float[outCount];
            int taps = _half * 2 + 1;

            for (int i = 0; i < outCount; i++)
            {
                double t = startIndex + i * _step;
                int i0 = (int)Math.Floor(t);
                int phase = (int)((t - i0) * Phases);
                if (phase >= Phases) phase = Phases - 1;
                float[] row = _table[phase];

                float acc = 0f;
                int first = i0 - _half;
                if (first >= 0 && first + taps <= inputCount)
                {
                    for (int k = 0; k < taps; k++) acc += input[first + k] * row[k];
                }
                else
                {
                    for (int k = 0; k < taps; k++)
                    {
                        int idx = first + k;
                        if (idx >= 0 && idx < inputCount) acc += input[idx] * row[k];
                    }
                }
                output[i] = acc;
            }
            return output;
        }

        public int HalfTaps
        {
            get { return _half; }
        }
    }

    /// <summary>16kHz・モノラル・16bit PCMのWAVファイルを書き出す(whisper.cppへの入力用)。</summary>
    public static class Wav16kWriter
    {
        public static void Write(string path, float[] samples)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int dataBytes = samples.Length * 2;
                bw.Write(new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
                bw.Write(36 + dataBytes);
                bw.Write(new byte[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });
                bw.Write(new byte[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
                bw.Write(16);
                bw.Write((short)1);                // PCM
                bw.Write((short)1);                // モノラル
                bw.Write(Resampler16k.OutRate);
                bw.Write(Resampler16k.OutRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(new byte[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
                bw.Write(dataBytes);

                byte[] buf = new byte[dataBytes];
                for (int i = 0; i < samples.Length; i++)
                {
                    float v = samples[i];
                    if (v > 1f) v = 1f;
                    if (v < -1f) v = -1f;
                    short s = (short)Math.Round(v * 32767f);
                    buf[i * 2] = (byte)(s & 0xFF);
                    buf[i * 2 + 1] = (byte)((s >> 8) & 0xFF);
                }
                bw.Write(buf);
            }
        }
    }
}
