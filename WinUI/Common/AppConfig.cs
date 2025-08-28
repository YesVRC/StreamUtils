using Google.Apis.Auth.OAuth2;
using Google.Apis.YouTube.v3.Data;
using Nucs.JsonSettings.Examples;
using Nucs.JsonSettings.Modulation;
using WinUI.Services;

namespace WinUI.Common
{
    [GenerateAutoSaveOnChange]
    public partial class AppConfig : NotifiyingJsonSettings, IVersionable
    {
        [EnforcedVersion("1.0.0.0")]
        public Version Version { get; set; } = new Version(1, 0, 0, 0);

        private string fileName { get; set; } = Constants.AppConfigPath;

        private ChannelSnippet currentUser { get; set; } = Constants.BlankUser;

        private ClientSecrets? clientSecrets { get; set; } = null;


        // Docs: https://github.com/Nucs/JsonSettings
    }
}
