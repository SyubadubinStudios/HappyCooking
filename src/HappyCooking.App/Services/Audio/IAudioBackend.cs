using ThreeNet;

namespace HappyCooking.App.Services.Audio;

/// <summary>
/// Where <see cref="Sfx"/> sends its synthesised clips. Desktop and iOS use ThreeNet's
/// native engine; Android supplies its own backend (see the Android head), because the
/// native engine needs a JNI context that a .NET Android app cannot hand it.
/// </summary>
public interface IAudioBackend : IDisposable
{
    /// <summary>Registers a mono clip and returns its handle.</summary>
    int CreateClip(float[] samples, int sampleRate);

    /// <summary>Fire-and-forget one-shot.</summary>
    void Play(int clip, float gain, float pitch);

    /// <summary>Starts (or replaces) the single looping track used for music.</summary>
    void PlayLoop(int clip, float gain);

    void SetLoopGain(float gain);

    bool IsLoopPlaying { get; }

    /// <summary>Silences output while the app is in the background.</summary>
    void SetPaused(bool paused);
}

/// <summary>ThreeNet <see cref="AudioEngine"/> backend (desktop, iOS).</summary>
public sealed class ThreeNetAudioBackend : IAudioBackend
{
    private readonly AudioEngine _engine;
    private readonly List<AudioClip> _clips = [];
    private SoundInstance? _loop;
    private float _loopGain;

    public ThreeNetAudioBackend() => _engine = AudioEngine.Open();

    public int CreateClip(float[] samples, int sampleRate)
    {
        _clips.Add(_engine.CreateClip(samples, 1, sampleRate));
        return _clips.Count - 1;
    }

    public void Play(int clip, float gain, float pitch)
    {
        var options = SoundOptions.Flat(gain);
        options.Pitch = pitch;
        _engine.Play(_clips[clip], ref options);
    }

    public void PlayLoop(int clip, float gain)
    {
        _loop?.Stop();
        _loopGain = gain;
        var options = SoundOptions.Flat(gain, loop: true);
        _loop = _engine.Play(_clips[clip], ref options);
    }

    public void SetLoopGain(float gain)
    {
        _loopGain = gain;
        _loop?.Update(o => o with { Gain = gain });
    }

    public bool IsLoopPlaying => _loop is { IsPlaying: true };

    public void SetPaused(bool paused) => _loop?.Update(o => o with { Gain = paused ? 0f : _loopGain });

    public void Dispose()
    {
        _loop?.Stop();
        _engine.Dispose();
    }
}
