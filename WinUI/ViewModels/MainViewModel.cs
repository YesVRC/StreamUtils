using WinUI.Services;

namespace WinUI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public readonly YoutubeApiService YoutubeApiService;

    public MainViewModel()
    {
        YoutubeApiService = App.Current.Services.GetRequiredService<YoutubeApiService>();
    }


    [RelayCommand]
    public async Task Login() 
    {
        await YoutubeApiService.Login();
    }
}
