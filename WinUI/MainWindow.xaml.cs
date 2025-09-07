using Microsoft.UI.Windowing;
using System.Diagnostics;

namespace WinUI.Views
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }
        public Frame navFrame { get; }
        public MainWindow()
        {
            ViewModel = App.GetService<MainViewModel>();
            this.InitializeComponent();
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
            NavView.OpenPaneLength = 200;
            navFrame = NavFrame;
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
            if(args.InvokedItemContainer.Tag == null)
            {
                return;
            }
            if (args.IsSettingsInvoked)
            {
                App.Current.Navigate(typeof(SettingsPage));
                return;
            }
            Debug.WriteLine(args.InvokedItemContainer.Tag.ToString());
            App.Current.Navigate(args.InvokedItemContainer.Tag.ToString() ?? "HomeLandingPage");
        }
    }

}
