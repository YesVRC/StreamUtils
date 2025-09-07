using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using WinUI.Services;

namespace WinUI
{
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public static Window MainWindow = Window.Current;
        public static IntPtr Hwnd => WinRT.Interop.WindowNative.GetWindowHandle(MainWindow);
        public IServiceProvider Services { get; }
        public IThemeService ThemeService => GetService<IThemeService>();


        public static T GetService<T>() where T : class
        {
            if ((App.Current as App)!.Services.GetService(typeof(T)) is not T service)
            {
                throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
            }

            return service;
        }

        public App()
        {
            Services = ConfigureServices();
            this.InitializeComponent();

            // Enables Multicore JIT with the specified profile
            System.Runtime.ProfileOptimization.SetProfileRoot(Constants.RootDirectoryPath);
            System.Runtime.ProfileOptimization.StartProfile("Startup.Profile");
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();
            services.AddSingleton<IThemeService, ThemeService>();

            services.AddTransient<MainViewModel>();
            services.AddSingleton<ContextMenuService>();
            services.AddTransient<GeneralSettingViewModel>();

            services.AddSingleton<YoutubeApiService>();

            services.AddSingleton<DatabaseService>();

            return services.BuildServiceProvider();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            MainWindow = new MainWindow();

            MainWindow.Title = MainWindow.AppWindow.Title = "YSNT Stream Utils";
            MainWindow.AppWindow.SetIcon("Assets/AppIcon.ico");

            ThemeService.AutoInitialize(MainWindow);

            InitializeApp();

            MainWindow.Activate();

            Navigate(typeof(HomeLandingPage));
        }

        private async void InitializeApp()
        {
            YoutubeApiService service = Current.Services.GetRequiredService<YoutubeApiService>();
            if (AppHelper.Settings.ClientSecrets != null)
            {
                await service.Login();
            }

            await Current.Services.GetRequiredService<DatabaseService>().Init();
        }

        public void Navigate(string Location, object? NavigationParams = null) => Navigate(Type.GetType(Location), NavigationParams);

        public void Navigate(Type? Location, object? NavigationParams = null) => ((MainWindow) MainWindow).navFrame.Navigate(Location, NavigationParams);


    }

}
