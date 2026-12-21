using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using AudioLineCutter.Core;
using NAudio.Wave;

namespace AudioLineCutter.Audio
{
    /// <summary>元のWAVの指定範囲を、float(チャンネルが交互に並ぶ形)で取り出す。範囲の外は、無音(0)。</summary>
    internal sealed class SourceCache : IDisposable
    {
        private const int BlockFrames = 32768;
        private const int MaxBlocks = 6;

        private readonly FileStream _fs;
        private readonly long _dataStart;
        private readonly int _channels;
        private readonly int _blockAlign;
        private readonly int _bytesPerSample;
        private readonly bool _isFloat;
        private readonly Dictionary<long, float[]> _blocks = new Dictionary<long, float[]>();
        private readonly List<long> _order = new List<long>();

        /// <summary>範囲の長さ(フレーム)。</summary>
        public long Length { get; private set; }

        public SourceCache(WavInfo info, long startFrame, long endFrame)
        {
            _channels = Math.Max(1, info.Channels);
            _blockAlign = info.BlockAlign;
            _bytesPerSample = Math.Max(1, _blockAlign / _channels);
            _isFloat = info.IsFloat;
            Length = Math.Max(0L, endFrame - startFrame);
            _dataStart = info.DataOffset + startFrame * (long)info.BlockAlign;
            _fs = new FileStream(info.Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        }

        /// <summary>frame から count フレームを、dest(destOffset から)に読み込む。範囲の外は 0。</summary>
        public void Read(long frame, int count, float[] dest, int destOffset)
        {
            int ch = _channels;
            Array.Clear(dest, destOffset, count * ch);
            long start = Math.Max(0L, frame);
            long end = Math.Min(Length, frame + count);
            long f = start;
            while (f < end)
            {
                long bi = f / BlockFrames;
                float[] block = GetBlock(bi);
                int blockFrames = block.Length / ch;
                int inBlock = (int)(f - bi * BlockFrames);
                int n = (int)Math.Min(end - f, (long)(BlockFrames - inBlock));
                if (n > blockFrames - inBlock) n = blockFrames - inBlock;
                if (n <= 0) break;
                Array.Copy(block, inBlock * ch, dest, destOffset + (int)(f - frame) * ch, n * ch);
                f += n;
            }
        }

        private float[] GetBlock(long bi)
        {
            float[] block;
            if (_blocks.TryGetValue(bi, out block))
            {
                _order.Remove(bi);
                _order.Add(bi);
                return block;
            }

            long first = bi * BlockFrames;
            int frames = (int)Math.Min((long)BlockFrames, Length - first);
            if (frames < 0) frames = 0;
            byte[] buf = new byte[frames * _blockAlign];
            _fs.Position = _dataStart + first * _blockAlign;
            int read = 0;
            while (read < buf.Length)
            {
                int r = _fs.Read(buf, read, buf.Length - read);
                if (r <= 0) break;
                read += r;
            }
            int gotFrames = read / _blockAlign;
            block = new float[gotFrames * _channels];
            int samples = block.Length;
            for (int i = 0; i < samples; i++) block[i] = ToFloat(buf, i * _bytesPerSample);

            _blocks[bi] = block;
            _order.Add(bi);
            while (_order.Count > MaxBlocks)
            {
                _blocks.Remove(_order[0]);
                _order.RemoveAt(0);
            }
            return block;
        }

        private float ToFloat(byte[] b, int o)
        {
            if (_isFloat) return BitConverter.ToSingle(b, o);
            switch (_bytesPerSample)
            {
                case 1:
                    return (b[o] - 128) / 128f;
                case 2:
                    return (short)(b[o] | (b[o + 1] << 8)) / 32768f;
                case 3:
                    {
                        int v = b[o] | (b[o + 1] << 8) | (b[o + 2] << 16);
                        if ((v & 0x800000) != 0) v |= unchecked((int)0xFF000000);
                        return v / 8388608f;
                    }
                case 4:
                    return BitConverter.ToInt32(b, o) / 2147483648f;
                default:
                    return 0f;
            }
        }

        public void Dispose()
        {
            _fs.Dispose();
        }
    }

    /// <summary>
    /// 元のWAVの指定範囲を、速さを変えながら、float形式で出力する。再生中でも、速さを変えられる(途切れない)。
    /// - 音の高さを保つとき(速さが 1.0 より大きいとき): 波形の重ね合わせ(WSOLA)で、声の高さを変えずに、速くする。
    /// - 保たないとき、または、速さが 1.0 のとき: 読む位置を、速さの分ずつ進めて、補間する(速くすると、音も高くなる)。
    /// </summary>
    public sealed class VarispeedProvider : IWaveProvider, IDisposable
    {
        private readonly SourceCache _src;
        private readonly int _ch;
        private readonly long _len;

        private readonly object _sync = new object();
        private double _speed = 1.0;
        private bool _pitchHold = true;

        // 出力の待ち行列(チャンネルが交互に並んだ float)
        private float[] _q = new float[0];
        private int _qHead;
        private int _qTail;
        private bool _finished;

        // 補間による方式
        private double _pos;
        private readonly float[] _two;

        // WSOLA
        private bool _wsola;
        private double _nominal;
        private long _prevSel;
        private readonly int _hs;
        private readonly int _w;
        private readonly int _s;
        private readonly float[] _win;
        private readonly float[] _tail;
        private readonly float[] _seg;
        private readonly float[] _chunk;
        private readonly float[] _raw;
        private readonly float[] _tmpl;
        private readonly float[] _region;
        private readonly double[] _cs;

        private long _srcPos;

        public WaveFormat WaveFormat { get; private set; }

        public VarispeedProvider(WavInfo info, long startFrame, long endFrame, double speed, bool pitchHold)
        {
            _src = new SourceCache(info, startFrame, endFrame);
            _ch = Math.Max(1, info.Channels);
            _len = _src.Length;
            _speed = speed;
            _pitchHold = pitchHold;
            WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(info.SampleRate, _ch);

            _two = new float[2 * _ch];

            int rate = Math.Max(8000, info.SampleRate);
            _hs = (int)Math.Round(0.016 * rate);
            _w = 2 * _hs;
            _s = (int)Math.Round(0.012 * rate);
            _win = new float[_w];
            for (int n = 0; n < _w; n++) _win[n] = (float)(0.5 - 0.5 * Math.Cos(2.0 * Math.PI * n / _w));
            _tail = new float[_hs * _ch];
            _seg = new float[_w * _ch];
            _chunk = new float[_hs * _ch];
            int regionMax = 2 * _s + _hs;
            _raw = new float[regionMax * _ch];
            _tmpl = new float[_hs];
            _region = new float[regionMax];
            _cs = new double[regionMax + 1];
        }

        /// <summary>再生速度(1.0倍 = 等速)。再生中に変えてもよい。</summary>
        public double Speed
        {
            get { lock (_sync) { return _speed; } }
            set { lock (_sync) { _speed = value; } }
        }

        /// <summary>速くしたときに、音の高さを保つか。再生中に変えてもよい。</summary>
        public bool PitchHold
        {
            get { lock (_sync) { return _pitchHold; } }
            set { lock (_sync) { _pitchHold = value; } }
        }

        /// <summary>いま出力している音に対応する、範囲の先頭からの位置(フレーム)。</summary>
        public long SourceFrame
        {
            get { return Interlocked.Read(ref _srcPos); }
        }

        public int Read(byte[] buffer, int offset, int count)
        {
            try
            {
                int wantFrames = count / (_ch * 4);
                if (wantFrames <= 0) return 0;
                int wantFloats = wantFrames * _ch;
                while (_qTail - _qHead < wantFloats && !_finished) Generate();

                int n = Math.Min(wantFloats, _qTail - _qHead);
                n -= n % _ch;
                if (n <= 0) return 0;
                Buffer.BlockCopy(_q, _qHead * 4, buffer, offset, n * 4);
                _qHead += n;
                return n * 4;
            }
            catch (ObjectDisposedException)
            {
                return 0;
            }
        }

        private void Enqueue(float[] data, int floats)
        {
            if (_qTail + floats > _q.Length)
            {
                int count = _qTail - _qHead;
                if (count + floats <= _q.Length)
                {
                    Array.Copy(_q, _qHead, _q, 0, count);
                }
                else
                {
                    float[] nq = new float[Math.Max((count + floats) * 2, 65536)];
                    Array.Copy(_q, _qHead, nq, 0, count);
                    _q = nq;
                }
                _qHead = 0;
                _qTail = count;
            }
            Array.Copy(data, 0, _q, _qTail, floats);
            _qTail += floats;
        }

        private void Generate()
        {
            double speed;
            bool hold;
            lock (_sync)
            {
                speed = _speed;
                hold = _pitchHold;
            }
            bool wantWsola = hold && speed > 1.001;
            if (wantWsola && !_wsola) StartWsola();
            else if (!wantWsola && _wsola) StopWsola();

            if (_wsola) WsolaFrame(speed);
            else ResampleChunk(speed, _hs);
        }

        // ---------------------------------------------------------------- 補間による方式

        private void ResampleChunk(double speed, int frames)
        {
            int ch = _ch;
            float[] outBuf = _chunk;
            int k = 0;
            while (k < frames)
            {
                if (_pos >= _len)
                {
                    _finished = true;
                    break;
                }
                long i = (long)Math.Floor(_pos);
                float fr = (float)(_pos - i);
                _src.Read(i, 2, _two, 0);
                for (int c = 0; c < ch; c++) outBuf[k * ch + c] = _two[c] * (1f - fr) + _two[ch + c] * fr;
                _pos += speed;
                k++;
            }
            if (k > 0) Enqueue(outBuf, k * ch);
            Interlocked.Exchange(ref _srcPos, (long)_pos);
        }

        // ---------------------------------------------------------------- WSOLA

        /// <summary>補間による方式から、WSOLAに切り替える(つなぎ目で、音が途切れないように、直前から続いていた状態にする)。</summary>
        private void StartWsola()
        {
            int hs = _hs;
            int ch = _ch;
            long p = (long)Math.Round(_pos);
            _nominal = p;
            _prevSel = p - hs;
            _src.Read(p, hs, _seg, 0);
            for (int f = 0; f < hs; f++)
            {
                float wv = _win[hs + f];
                for (int c = 0; c < ch; c++) _tail[f * ch + c] = _seg[f * ch + c] * wv;
            }
            _wsola = true;
        }

        /// <summary>WSOLAから、補間による方式に戻す(自然な続きを出力してから、その続きの位置へ移る)。</summary>
        private void StopWsola()
        {
            int hs = _hs;
            int ch = _ch;
            long c0 = _prevSel + hs;
            _src.Read(c0, hs, _seg, 0);
            for (int f = 0; f < hs; f++)
            {
                float wv = _win[f];
                for (int c = 0; c < ch; c++) _chunk[f * ch + c] = _tail[f * ch + c] + _seg[f * ch + c] * wv;
            }
            Enqueue(_chunk, hs * ch);
            _pos = c0 + hs;
            _wsola = false;
            Interlocked.Exchange(ref _srcPos, (long)_pos);
        }

        /// <summary>frame から count フレームを、チャンネルの平均(モノラル)にして、dest に読み込む。</summary>
        private void ReadMono(long frame, int count, float[] dest)
        {
            int ch = _ch;
            _src.Read(frame, count, _raw, 0);
            if (ch == 1)
            {
                Array.Copy(_raw, 0, dest, 0, count);
                return;
            }
            float inv = 1f / ch;
            for (int f = 0; f < count; f++)
            {
                float sum = 0f;
                for (int c = 0; c < ch; c++) sum += _raw[f * ch + c];
                dest[f] = sum * inv;
            }
        }

        private void WsolaFrame(double speed)
        {
            int hs = _hs;
            int w = _w;
            int s = _s;
            int ch = _ch;

            long nom = (long)Math.Round(_nominal);

            // 前の区間の、自然な続き(テンプレート)に、いちばん似ている位置を、基準の位置の前後から探す
            ReadMono(_prevSel + hs, hs, _tmpl);
            long lo = Math.Max(0L, nom - s);
            long hi = nom + s;
            if (lo > hi) lo = hi;
            int span = (int)(hi - lo);
            ReadMono(lo, span + hs, _region);

            double et = 1e-9;
            for (int i = 0; i < hs; i++) et += (double)_tmpl[i] * _tmpl[i];
            _cs[0] = 0.0;
            for (int i = 0; i < span + hs; i++) _cs[i + 1] = _cs[i] + (double)_region[i] * _region[i];

            double best = double.NegativeInfinity;
            int bestOff = 0;
            for (int off = 0; off <= span; off++)
            {
                double dot = 0.0;
                for (int i = 0; i < hs; i++) dot += (double)_region[off + i] * _tmpl[i];
                double ex = _cs[off + hs] - _cs[off] + 1e-9;
                double v = dot / Math.Sqrt(ex * et);
                if (v > best)
                {
                    best = v;
                    bestOff = off;
                }
            }
            long bc = lo + bestOff;

            // 選んだ区間に窓をかけて、前の区間の後ろ半分と、重ねる
            _src.Read(bc, w, _seg, 0);
            for (int f = 0; f < w; f++)
            {
                float wv = _win[f];
                for (int c = 0; c < ch; c++) _seg[f * ch + c] *= wv;
            }
            int half = hs * ch;
            for (int i = 0; i < half; i++) _chunk[i] = _tail[i] + _seg[i];
            Array.Copy(_seg, half, _tail, 0, half);
            Enqueue(_chunk, half);

            _prevSel = bc;
            _nominal += hs * speed;
            Interlocked.Exchange(ref _srcPos, (long)_nominal);

            if (_nominal >= _len)
            {
                Enqueue(_tail, half);
                _finished = true;
            }
        }

        public void Dispose()
        {
            _src.Dispose();
        }
    }
}
