using Microsoft.Web.WebView2.Core;
using WinUI.Services;

namespace WinUI.Views
{
    public sealed partial class HomeLandingPage : Page
    {
        public readonly MainViewModel viewModel;
        public HomeLandingPage()
        {
            this.InitializeComponent();
            viewModel = App.GetService<MainViewModel>();

            viewModel.StreamID = "Nl5NFlUa6tY";
        }
    }

}
