using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Util;
using Google.Apis.Util.Store;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinUI.Services;

public partial class YoutubeApiService
{
    public YouTubeService? YouTubeService { get; private set; }
    public UserCredential UserCredential { get; private set; }
    public YoutubeApiService(){}

    public delegate void UserLoggedIn();
    public event UserLoggedIn OnUserLoggedIn = delegate { };

    public async Task Login()
    {
        try
        {
            
            UserCredential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    AppHelper.Settings.ClientSecrets ?? await SecretsFromFile(),
                    // This OAuth 2.0 access scope allows for full read/write access to the
                    // authenticated user's account.
                    new[] { YouTubeService.Scope.Youtube },
                    "user",
                    CancellationToken.None,
                    new FileDataStore(Constants.RootDirectoryPath, true)
                );

            Debug.WriteLine(UserCredential.Token.AccessToken);
            

            YouTubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = UserCredential,
                ApplicationName = "YSNT-StreamUtils"
            });

            OnUserLoggedIn?.Invoke();
        }
        catch (Exception e)
        {
            Debug.WriteLine(e.StackTrace);
        }
        
    }

    public async Task<ClientSecrets> SecretsFromFile()
    {
        var openPicker = new Windows.Storage.Pickers.FileOpenPicker();

        WinRT.Interop.InitializeWithWindow.Initialize(openPicker, App.Hwnd);
        openPicker.FileTypeFilter.Add(".json");

        var file = await openPicker.PickSingleFileAsync();

        ClientSecrets secrets = (await GoogleClientSecrets.FromStreamAsync(await file.OpenStreamForReadAsync())).Secrets;
        AppHelper.Settings.ClientSecrets = secrets;
        return secrets;
    }

    public async Task<ChannelSnippet> GetMyChannelSnippetAsync()
    {
        if(YouTubeService == null)
        {
            return null;
        }
        ChannelsResource.ListRequest req = YouTubeService.Channels.List(new(["snippet", "id"]));
        req.Mine = true;
        return (await req.ExecuteAsync()).Items[0].Snippet;
    }

    public async Task<ChannelSnippet?> GetChannelSnippetAsync(string id)
    {
        if (YouTubeService == null)
        {
            return null;
        }
        ChannelsResource.ListRequest req = YouTubeService.Channels.List(new(["snippet", "id"]));
        req.ForHandle = id;
        return (await req.ExecuteAsync()).Items[0].Snippet;
    }

    public async Task<List<LiveBroadcast>> GetStreamsOnMyAccountAsync()
    {
        if (YouTubeService == null)
        {
            return new();
        }

        var req = YouTubeService.LiveBroadcasts.List(new(["snippet", "id"]));
        req.Mine = true;
        var res = await req.ExecuteAsync();
        Debug.WriteLine(res.Items[0].Snippet.Title);
        return res.Items.ToList();
    }
}
