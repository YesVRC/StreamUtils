using Microsoft.UI.Windowing;

namespace WinUI.Views
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }
        public static Frame StaticNavFrame { get; private set; }
        public MainWindow()
        {
            ViewModel = App.GetService<MainViewModel>();
            this.InitializeComponent();
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
            NavView.OpenPaneLength = 200;
            StaticNavFrame = NavFrame;
        }

        private void ThemeButton_Click(object sender, RoutedEventArgs e)
        {
            ThemeService.ChangeThemeWithoutSave(App.MainWindow);
        }

        private void AppTitleBar_PaneToggleRequested(TitleBar sender, object args)
        {
            NavView.IsPaneOpen = !NavView.IsPaneOpen;
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if(args.InvokedItemContainer == AccountNavItem)
            {
                Task.Run(ViewModel.Login);
                return;
            }
            if(args.InvokedItemContainer.Tag == null)
            {
                return;
            }
            if (args.IsSettingsInvoked)
            {
                NavFrame.Navigate(typeof(SettingsPage));
                return;
            }
            NavFrame.Navigate(args.InvokedItemContainer.Tag as Type);
        }

        public void NavigateTo(string Location)
        {
            NavFrame.Navigate(Type.GetType($"WinUI.Views.${Location}") ?? typeof(HomeLandingPage), null);
        }

        public static void NavigateTo(Type Location)
        {
            StaticNavFrame.Navigate(Location, null);
        }
    }

}
