namespace HappyCooking.App.Services.Audio;

/// <summary>
/// A small allocation-free mono mixer: a fixed pool of voices with pitch (linear
/// resampling), gain and one looping music voice. Platform backends call
/// <see cref="Mix"/> from their audio thread; the game calls the rest from the UI thread.
/// </summary>
public class SoftwareMixer : IAudioBackend
{
    private const int MaxVoices = 16;
    private readonly List<float[]> _clips = [];
    private readonly List<int> _clipRates = [];
    private readonly Voice[] _voices = new Voice[MaxVoices];
    private readonly Lock _gate = new();
    private int _loopVoice = -1;
    private int _nextSteal;

    public SoftwareMixer(int sampleRate) => SampleRate = sampleRate;

    public int SampleRate { get; }

    public bool Paused { get; private set; }

    public int CreateClip(float[] samples, int sampleRate)
    {
        lock (_gate)
        {
            _clips.Add(samples);
            _clipRates.Add(sampleRate);
            return _clips.Count - 1;
        }
    }

    public void Play(int clip, float gain, float pitch) => Start(clip, gain, pitch, loop: false);

    public void PlayLoop(int clip, float gain)
    {
        lock (_gate)
        {
            if (_loopVoice >= 0)
            {
                _voices[_loopVoice].Active = false;
            }

            _loopVoice = Start(clip, gain, 1f, loop: true);
        }
    }

    public void SetLoopGain(float gain)
    {
        lock (_gate)
        {
            if (_loopVoice >= 0)
            {
                _voices[_loopVoice].Gain = gain;
            }
        }
    }

    public bool IsLoopPlaying
    {
        get
        {
            lock (_gate)
            {
                return _loopVoice >= 0 && _voices[_loopVoice].Active;
            }
        }
    }

    public virtual void SetPaused(bool paused) => Paused = paused;

    /// <summary>Fills <paramref name="output"/> with the next block of mixed samples.</summary>
    public void Mix(Span<float> output)
    {
        output.Clear();
        if (Paused)
        {
            return;
        }

        lock (_gate)
        {
            for (var v = 0; v < MaxVoices; v++)
            {
                ref var voice = ref _voices[v];
                if (!voice.Active)
                {
                    continue;
                }

                var data = _clips[voice.Clip];
                var pos = voice.Position;
                for (var i = 0; i < output.Length; i++)
                {
                    var idx = (int)pos;
                    if (idx >= data.Length - 1)
                    {
                        if (!voice.Loop)
                        {
                            voice.Active = false;
                            break;
                        }

                        pos -= data.Length - 1;
                        idx = (int)pos;
                    }

                    var frac = (float)(pos - idx);
                    output[i] += (data[idx] + ((data[idx + 1] - data[idx]) * frac)) * voice.Gain;
                    pos += voice.Step;
                }

                voice.Position = pos;
            }
        }

        // Soft limiter so stacked effects never clip harshly.
        for (var i = 0; i < output.Length; i++)
        {
            var s = output[i];
            output[i] = s / (1f + MathF.Abs(s));
        }
    }

    private int Start(int clip, float gain, float pitch, bool loop)
    {
        lock (_gate)
        {
            if ((uint)clip >= (uint)_clips.Count || _clips[clip].Length < 2)
            {
                return -1;
            }

            var slot = -1;
            for (var v = 0; v < MaxVoices; v++)
            {
                if (!_voices[v].Active)
                {
                    slot = v;
                    break;
                }
            }

            if (slot < 0)
            {
                // Steal round-robin, never the music voice.
                do
                {
                    slot = _nextSteal;
                    _nextSteal = (_nextSteal + 1) % MaxVoices;
                }
                while (slot == _loopVoice);
            }

            _voices[slot] = new Voice
            {
                Active = true,
                Clip = clip,
                Gain = gain,
                Loop = loop,
                Position = 0,
                Step = pitch * _clipRates[clip] / SampleRate,
            };
            return slot;
        }
    }

    public virtual void Dispose()
    {
    }

    private struct Voice
    {
        public bool Active;
        public bool Loop;
        public int Clip;
        public float Gain;
        public double Position;
        public double Step;
    }
}
