using Google.Apis.YouTube.v3.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinUI.Services;

namespace WinUI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public readonly YoutubeApiService YoutubeApiService;
    public readonly DatabaseService DatabaseService;

    [ObservableProperty]
    public partial ChannelSnippet CurrentUser { get; set; }

    //[ObservableProperty]
    //public partial 


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StreamChatUrl))]
    [NotifyPropertyChangedFor(nameof(StreamEmbedUrl))]
    public partial string StreamID { get; set; } = "";

    public string StreamChatUrl => $"https://studio.youtube.com/live_chat?is_popout=1&v={StreamID}";
    public string StreamEmbedUrl => $"https://www.youtube.com/embed/{StreamID}?controls=0&mute=1";


    public MainViewModel()
    {
        YoutubeApiService = App.GetService<YoutubeApiService>();
        DatabaseService = App.GetService<DatabaseService>();
        YoutubeApiService.OnUserLoggedIn += () => Task.Run(async () => CurrentUser = await YoutubeApiService.GetMyChannelSnippetAsync());
        LiveBroadcastStatus
    }


    [RelayCommand]
    public async Task Login() 
    {
        await YoutubeApiService.Login();
    }
}
