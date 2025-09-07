using CommunityToolkit.Common;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System.Diagnostics;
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

    [ObservableProperty]
    public partial string StreamTitle {  get; set; }

    public CancellationToken Token { get; set; } = new CancellationToken();


       


    public MainViewModel()
    {
        YoutubeApiService = App.GetService<YoutubeApiService>();
        DatabaseService = App.GetService<DatabaseService>();
        YoutubeApiService.OnUserLoggedIn += () =>
        {
            Task.Run(async () => CurrentUser = await YoutubeApiService.GetMyChannelSnippetAsync());
            Task.Run(async () => await StreamCheckLoop(Token));
        };
    }


    [RelayCommand]
    public async Task Login() 
    {
        await YoutubeApiService.Login();
    }

    public async Task StreamCheckLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await GetLivestreamStatusAsync(StreamID);
            await Task.Delay(10000);
        }
    }

    public async Task GetLivestreamStatusAsync(string id)
    {
        try
        {
            if (CurrentUser == null || YoutubeApiService.YouTubeService == null) return;

            VideosResource.ListRequest req = YoutubeApiService.YouTubeService.Videos.List(new(["id", "snippet", "liveStreamingDetails", "statistics"]));
            req.Id = id;
            Debug.WriteLine(req.ToString());
            VideoListResponse res = await req.ExecuteAsync().ConfigureAwait(true);
            Debug.WriteLine($"[{DateTime.Now}] Results: {res.Items.Count}");

            if (res.Items.Count == 0) return;

            StreamTitle = res.Items[0].Snippet.Title;
        }
        catch (Exception e)
        {
            Debug.WriteLine(e.ToString());
            return;
        }
    }

    public struct StreamInfo
    {
        public string Title;
        public int ConcurrentViewers;
        public int LikeCount;
    }
}
