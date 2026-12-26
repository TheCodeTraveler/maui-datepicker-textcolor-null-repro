using Android.App;
using Android.Content.PM;
using Android.OS;

namespace Repro;

[Activity(Name = "com.example.datepickertextcolorrepro.MainActivity", Exported = true, Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
	protected override void OnCreate(Bundle? savedInstanceState)
	{
		// Read before base.OnCreate, which creates the window and with it the page of the case
		AutomatedCase.Name = Intent?.GetStringExtra("case");
		base.OnCreate(savedInstanceState);
	}
}
