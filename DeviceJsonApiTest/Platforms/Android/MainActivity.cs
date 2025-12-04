using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using DeviceJsonApiTest.Helper;
using DeviceJsonApiTest.Platforms.Android.Helper;

namespace DeviceJsonApiTest
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            IDeviceJsonApi.DeviceJsonApi = new AndroidDeviceJsonApi();
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
        {
            ((AndroidDeviceJsonApi)IDeviceJsonApi.DeviceJsonApi).SetActivityResult(data);

            base.OnActivityResult(requestCode, resultCode, data);
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}
