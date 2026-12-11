using Android.Media;
using HappyCooking.App.Services.Audio;
using Encoding = Android.Media.Encoding;

namespace HappyCooking.Android;

/// <summary>
/// Streams <see cref="SoftwareMixer"/> output into one float PCM <see cref="AudioTrack"/>.
/// ThreeNet's native audio aborts on Android (its Rust core expects a JNI context that is
/// never registered), so the game mixes its own synthesised clips here instead.
/// </summary>
internal sealed class AndroidAudioBackend : SoftwareMixer
{
    private const int Rate = 22050;
    private const int Block = 512;
    private readonly AudioTrack _track;
    private readonly Thread _thread;
    private readonly ManualResetEventSlim _resume = new(true);
    private volatile bool _running = true;

    public AndroidAudioBackend()
        : base(Rate)
    {
        var minBytes = AudioTrack.GetMinBufferSize(Rate, ChannelOut.Mono, Encoding.PcmFloat);
        _track = new AudioTrack.Builder()
            .SetAudioAttributes(new AudioAttributes.Builder()
                .SetUsage(AudioUsageKind.Game)!
                .SetContentType(AudioContentType.Sonification)!
                .Build()!)
            .SetAudioFormat(new AudioFormat.Builder()
                .SetEncoding(Encoding.PcmFloat)!
                .SetSampleRate(Rate)!
                .SetChannelMask(ChannelOut.Mono)!
                .Build()!)
            .SetBufferSizeInBytes(Math.Max(minBytes, Block * 4 * 4))
            .SetTransferMode(AudioTrackMode.Stream)
            .Build();
        _track.Play();

        _thread = new Thread(Pump) { IsBackground = true, Name = "HappyCooking audio", Priority = ThreadPriority.AboveNormal };
        _thread.Start();
    }

    public override void SetPaused(bool paused)
    {
        base.SetPaused(paused);
        if (paused)
        {
            _resume.Reset();
            _track.Pause();
            _track.Flush();
        }
        else
        {
            _track.Play();
            _resume.Set();
        }
    }

    private void Pump()
    {
        var buffer = new float[Block];
        while (_running)
        {
            _resume.Wait();
            if (!_running)
            {
                break;
            }

            Mix(buffer);
            // Blocking write paces the loop to the hardware clock.
            _track.Write(buffer, 0, buffer.Length, WriteMode.Blocking);
        }
    }

    public override void Dispose()
    {
        _running = false;
        _resume.Set();
        _thread.Join(500);
        _track.Stop();
        _track.Release();
        _resume.Dispose();
    }
}
