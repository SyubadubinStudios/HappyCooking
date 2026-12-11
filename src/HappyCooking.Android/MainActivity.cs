using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Views;
using AndroidX.Core.View;
using Avalonia;
using Avalonia.Android;
using HappyCooking.App.Services;

namespace HappyCooking.Android;

/// <summary>Android process entry: boots Avalonia with the shared game app.</summary>
[Application(Label = "Happy Cooking", Icon = "@mipmap/ic_launcher", RoundIcon = "@mipmap/ic_launcher_round",
    AllowBackup = true, HardwareAccelerated = true, LargeHeap = true)]
public class MainApplication : AvaloniaAndroidApplication<App.App>
{
    public MainApplication(IntPtr javaReference, JniHandleOwnership transfer)
        : base(javaReference, transfer)
    {
    }

    public override void OnCreate()
    {
        // ThreeNet's native audio cannot start on Android (its Rust core needs a JNI context
        // nobody registers, and aborts the process). Mix through AudioTrack instead.
        Sfx.CreateBackend = static () => new AndroidAudioBackend();

        // Test hook for store screenshots: `adb shell touch /data/local/tmp/happycooking-demo`
        // starts on the mid-game demo profile (never saved). Absent on every user's device.
        try
        {
            if (File.Exists("/data/local/tmp/happycooking-demo"))
            {
                App.App.Options = new App.AppOptions { Demo = true };
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }

        // Run SkiaSharp's static setup before Avalonia touches it; left to Avalonia, the font
        // manager's handle registration can re-enter SkiaSharp's lock (LockRecursionException).
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(SkiaSharp.SKObject).TypeHandle);
        base.OnCreate();
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) =>
        base.CustomizeAppBuilder(builder).LogToTrace(Avalonia.Logging.LogEventLevel.Warning);
}

/// <summary>
/// The only activity: landscape, full screen (system bars hidden, swipe to reveal) and the
/// screen kept on while playing.
/// </summary>
[Activity(
    Label = "Happy Cooking",
    Theme = "@style/HappyCooking.Theme",
    Icon = "@mipmap/ic_launcher",
    RoundIcon = "@mipmap/ic_launcher_round",
    MainLauncher = true,
    Exported = true,
    LaunchMode = LaunchMode.SingleTask,
    ScreenOrientation = ScreenOrientation.SensorLandscape,
    ResizeableActivity = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize | ConfigChanges.UiMode | ConfigChanges.Keyboard
        | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation | ConfigChanges.Density)]
public class MainActivity : AvaloniaMainActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window?.AddFlags(WindowManagerFlags.KeepScreenOn);
        if (Build.VERSION.SdkInt >= BuildVersionCodes.P && Window?.Attributes is { } attrs)
        {
            attrs.LayoutInDisplayCutoutMode = LayoutInDisplayCutoutMode.ShortEdges;
            Window.Attributes = attrs;
        }

        GoImmersive();
    }

    /// <summary>
    /// Touches whose tool type is UNKNOWN (some budget touch panels, emulators, injected
    /// input) reach Avalonia as mouse presses on its touch device and are dropped. Re-tag
    /// them as fingers so every tablet a child picks up responds.
    /// </summary>
    public override bool DispatchTouchEvent(MotionEvent? e)
    {
        if (e is null || e.PointerCount == 0 || e.GetToolType(0) != MotionEventToolType.Unknown)
        {
            return base.DispatchTouchEvent(e);
        }

        var n = e.PointerCount;
        var props = new MotionEvent.PointerProperties[n];
        var coords = new MotionEvent.PointerCoords[n];
        for (var i = 0; i < n; i++)
        {
            props[i] = new MotionEvent.PointerProperties();
            e.GetPointerProperties(i, props[i]);
            props[i].ToolType = MotionEventToolType.Finger;
            coords[i] = new MotionEvent.PointerCoords();
            e.GetPointerCoords(i, coords[i]);
        }

        using var finger = MotionEvent.Obtain(e.DownTime, e.EventTime, e.Action, n, props, coords, e.MetaState,
            e.ButtonState, e.XPrecision, e.YPrecision, e.DeviceId, e.EdgeFlags, InputSourceType.Touchscreen, e.Flags)!;
        return base.DispatchTouchEvent(finger);
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus)
        {
            GoImmersive();
        }
    }

    protected override void OnPause()
    {
        // Android may kill a backgrounded app without warning: save and go quiet now.
        if (GameHost.Current is { } host)
        {
            host.Sfx.SetPaused(true);
            host.Save();
        }

        base.OnPause();
    }

    protected override void OnResume()
    {
        base.OnResume();
        if (GameHost.Current is { } host)
        {
            host.Sfx.SetPaused(false);
        }
    }

    private void GoImmersive()
    {
        if (Window is null)
        {
            return;
        }

        WindowCompat.SetDecorFitsSystemWindows(Window, false);
        var controller = WindowCompat.GetInsetsController(Window, Window.DecorView);
        controller.Hide(WindowInsetsCompat.Type.SystemBars());
        controller.SystemBarsBehavior = WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;
    }
}
