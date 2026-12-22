using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using IdentityModel;
using KeeAnywhere.Configuration;
using KeeAnywhere.OAuth2;

namespace KeeAnywhere.StorageProviders.GoogleDrive
{
    public static class GoogleDriveHelper
    {
        /*
          The consumer key and the secret key included here are dummy keys.
          You should go to https://console.developers.google.com/ to create your own application
          and get your own keys.

          This is done to prevent bots from scraping the keys from the source code posted on the web.

          Every now and then an accidental checkin of keys may occur, but these are all dummy applications
          created specifically for development that are deleted frequently and limited to the developer,
          never the real production keys.
        */

        internal const string GoogleDriveClientId = ApiKeys.GoogleDriveClientId;
        internal const string GoogleDriveClientSecret = ApiKeys.GoogleDriveClientSecret;

        internal const string Authority = "https://accounts.google.com";

        // Only drive.file: Google doesn't allow the full access scope (drive) for KeeAnywhere (#438)
        internal static string[] Scopes = {
            OidcConstants.StandardScopes.OpenId,
            OidcConstants.StandardScopes.Profile,
            DriveService.Scope.DriveFile };

        // The flow keeps the HTTP client (and proxy) it was created with - used for refreshing the access token:
        // recreate it after the proxy settings changed
        private static string _authFlowProxyKey;
        private static IAuthorizationCodeFlow _authFlow;
        internal static IAuthorizationCodeFlow AuthFlow
        {
            get
            {
                var proxyKey = ProxyTools.GetProxyKey();
                if (_authFlow == null || _authFlowProxyKey != proxyKey)
                {
                    var flowInitializer = new GoogleAuthorizationCodeFlow.Initializer
                    {
                        ClientSecrets = new ClientSecrets
                        {
                            ClientId = GoogleDriveClientId,
                            ClientSecret = GoogleDriveClientSecret
                        },
                        Scopes = Scopes,
                        HttpClientFactory = new GoogleDriveHttpClientFactory()
                    };

                    _authFlow = new GoogleAuthorizationCodeFlow(flowInitializer);
                    _authFlowProxyKey = proxyKey;
                }
                return _authFlow;
            }
        }

        public static OidcFlow CreateOidcFlow()
        {
            var flow = new OidcFlow(StorageType.GoogleDriveRestricted, Authority, GoogleDriveClientId, GoogleDriveClientSecret, Scopes);

            // Google's consent page lets the user uncheck the access to Google Drive (#432)
            flow.RequiredScopes = new[] { DriveService.Scope.DriveFile };
            flow.MissingScopesMessage = "Google Drive: access to your files was not granted." + System.Environment.NewLine + System.Environment.NewLine +
                "Please add the account again and make sure the checkbox for Google Drive access is enabled on Google's consent page.";

            return flow;
        }

        public static Task<DriveService> GetClient(AccountConfiguration account)
        {
            var credentials = new UserCredential(
               AuthFlow,
               null,
               new TokenResponse { RefreshToken = account.Secret });

            var driveInitializer = new BaseClientService.Initializer
            {
                HttpClientInitializer = credentials,
                HttpClientFactory = new GoogleDriveHttpClientFactory(),
                ApplicationName = "KeeAnywhere",
            };

            var client = new DriveService(driveInitializer);
            client.HttpClient.Timeout = ProxyTools.RequestTimeout;

            return Task.FromResult(client);
        }

        // String values in Drive queries are enclosed in single quotes: escape \ and ' (e.g. "Bob's.kdbx")
        private static string EscapeQueryValue(string value)
        {
            return value.Replace("\\", "\\\\").Replace("'", "\\'");
        }

        public static async Task<File> GetFileByPath(this DriveService api, string path, bool resolveFinalShortcut)
        {
            var parts = path.Split('/');
            File file = null;
			var partsLength = parts.Count();
			for (int i = 0; i < partsLength; i++)
            {
				var part = parts[i];
                var query = api.Files.List();
                query.Q = string.Format("name = '{0}' and '{1}' in parents and trashed = false", EscapeQueryValue(part),
                //query.Q = string.Format("title = '{0}'", part,
                    file == null ? "root" : file.Id);

                var result = await query.ExecuteAsync();

                file = result.Files.FirstOrDefault();
                if (file == null) return null;
				if (resolveFinalShortcut || i != partsLength-1)
				{
					if (file.MimeType == "application/vnd.google-apps.shortcut")
					{
						if (file.ShortcutDetails == null)
						{
							var fileQuery = api.Files.Get(file.Id);
							fileQuery.Fields = "shortcutDetails";
							file = await fileQuery.ExecuteAsync();
						}
						file = await api.Files.Get(file.ShortcutDetails.TargetId).ExecuteAsync();
					}
				}
            }

            return file;
        }
    }
}
