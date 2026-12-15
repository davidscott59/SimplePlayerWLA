using Android.App;
using Android.Content.PM;
using Avalonia.Android;
using SimplePlayerWLA;

namespace SimplePlayerWLA.Android;

[Activity(
    Label = "SimplePlayerWLA",
    MainLauncher = true,
    Exported = true,
    ConfigurationChanges = ConfigChanges.Orientation
        | ConfigChanges.ScreenSize
        | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App>
{
}
