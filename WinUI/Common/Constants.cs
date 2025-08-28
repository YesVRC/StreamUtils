using Google.Apis.YouTube.v3.Data;
using WinUI.Services;

namespace WinUI.Common
{
    public static partial class Constants
    {
        public static readonly string RootDirectoryPath = Path.Combine(PathHelper.GetAppDataFolderPath(), ProcessInfoHelper.ProductNameAndVersion);
        public static readonly string AppConfigPath = Path.Combine(RootDirectoryPath, "AppConfig.json");
        public static readonly string UserCredentialPath = Path.Combine(RootDirectoryPath, "client_secret.json");

        public static readonly ChannelSnippet BlankUser = new() { Title = "Not Logged In" };
    }
}
