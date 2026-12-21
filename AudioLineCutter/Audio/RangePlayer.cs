using System;
using AudioLineCutter.Core;
using NAudio.Wave;

namespace AudioLineCutter.Audio
{
    /// <summary>元のWAVファイルの指定範囲を再生する。再生中でも、速さを変えられる。</summary>
    public sealed class RangePlayer : IDisposable
    {
        private WaveOutEvent _out;
        private VarispeedProvider _provider;
        private long _startFrame;
        private long _endFrame;
        private int _rate;

        public bool IsPlaying { get; private set; }

        /// <summary>再生が終わった(または停止した)ときに発生する。</summary>
        public event EventHandler Stopped;

        /// <summary>現在の再生位置(フレーム)。再生していなければ-1。</summary>
        public long PositionFrame
        {
            get
            {
                WaveOutEvent o = _out;
                VarispeedProvider p = _provider;
                if (o == null || p == null || !IsPlaying) return -1;
                // 出力側にたまっている分(遅延)だけ、手前の位置にする
                double lag = (o.DesiredLatency / 1000.0) * _rate * p.Speed;
                long f = _startFrame + p.SourceFrame - (long)lag;
                if (f < _startFrame) f = _startFrame;
                if (f > _endFrame) f = _endFrame;
                return f;
            }
        }

        /// <param name="speed">再生速度(1.0～2.0倍)。</param>
        /// <param name="pitchHold">速くしたときに、音の高さを保つか(保たないと、速くした分、音が高くなる)。</param>
        public void Play(WavInfo info, long startFrame, long endFrame, double speed, bool pitchHold)
        {
            Stop();
            if (endFrame <= startFrame) return;

            if (info.IsFloat && info.BitsPerSample != 32)
                throw new NotSupportedException("64bit floatのWAVは再生に対応していません。");
            if (speed < 1.0) speed = 1.0;
            if (speed > 2.0) speed = 2.0;

            VarispeedProvider provider = new VarispeedProvider(info, startFrame, endFrame, speed, pitchHold);
            WaveOutEvent output = new WaveOutEvent();
            output.DesiredLatency = 120;
            try
            {
                output.Init(provider);
            }
            catch
            {
                output.Dispose();
                provider.Dispose();
                throw;
            }

            _provider = provider;
            _out = output;
            _startFrame = startFrame;
            _endFrame = endFrame;
            _rate = info.SampleRate;
            output.PlaybackStopped += OnPlaybackStopped;
            IsPlaying = true;
            output.Play();
        }

        /// <summary>再生中の速さを変える(途切れずに、すぐ反映される)。</summary>
        public void SetSpeed(double speed)
        {
            VarispeedProvider p = _provider;
            if (speed < 1.0) speed = 1.0;
            if (speed > 2.0) speed = 2.0;
            if (p != null) p.Speed = speed;
        }

        /// <summary>再生中の、音の高さを保つかどうかを変える(途切れずに、すぐ反映される)。</summary>
        public void SetPitchHold(bool hold)
        {
            VarispeedProvider p = _provider;
            if (p != null) p.PitchHold = hold;
        }

        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            if (!ReferenceEquals(sender, _out)) return;
            Stop();
        }

        public void Stop()
        {
            WaveOutEvent o = _out;
            VarispeedProvider p = _provider;
            if (o == null) return;

            _out = null;
            _provider = null;
            IsPlaying = false;

            o.PlaybackStopped -= OnPlaybackStopped;
            try { o.Stop(); } catch { }
            o.Dispose();
            if (p != null) p.Dispose();

            EventHandler h = Stopped;
            if (h != null) h(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
