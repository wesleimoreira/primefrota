using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.View;

namespace Web {

    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            // Garante que o conteúdo NÃO desenha por baixo da status bar.
            // Corrige o top bar do Blazor ficando escondido no Android.
            if (Window != null)
                WindowCompat.SetDecorFitsSystemWindows(Window, true);
        }
    }
}
