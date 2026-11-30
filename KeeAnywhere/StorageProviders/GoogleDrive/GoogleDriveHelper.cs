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

        internal static string[] Scopes = {
            OidcConstants.StandardScopes.OpenId,
            OidcConstants.StandardScopes.Profile,
            DriveService.Scope.Drive };

        internal static string[] ScopesRestricted = {
            OidcConstants.StandardScopes.OpenId,
            OidcConstants.StandardScopes.Profile,
            DriveService.Scope.DriveFile };

        // The flows keep the HTTP client (and proxy) they were created with - used for refreshing the access token:
        // recreate them after the proxy settings changed
        private static string _authFlowsProxyKey;
        private static void ResetAuthFlowsIfProxyChanged()
        {
            var proxyKey = ProxyTools.GetProxyKey();
            if (_authFlowsProxyKey == proxyKey) return;

            _authFlow = null;
            _authFlowRestricted = null;
            _authFlowsProxyKey = proxyKey;
        }

        private static IAuthorizationCodeFlow _authFlow;
        internal static IAuthorizationCodeFlow AuthFlow {  get
            {
                ResetAuthFlowsIfProxyChanged();
                if (_authFlow == null)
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
                }
                return _authFlow;
            } 
        }
        
        private static IAuthorizationCodeFlow _authFlowRestricted;
        internal static IAuthorizationCodeFlow AuthFlowRestricted
        {
            get
            {
                ResetAuthFlowsIfProxyChanged();
                if (_authFlowRestricted == null)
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

                    _authFlowRestricted = new GoogleAuthorizationCodeFlow(flowInitializer);
                }
                return _authFlowRestricted;
            }
        }

        public static OidcFlow CreateOidcFlow(bool isAccessRestricted)
        {
            var flow = isAccessRestricted
                ? new OidcFlow(StorageType.GoogleDriveRestricted, Authority, GoogleDriveClientId, GoogleDriveClientSecret, ScopesRestricted)
                : new OidcFlow(StorageType.GoogleDrive, Authority, GoogleDriveClientId, GoogleDriveClientSecret, Scopes);

            // Google's consent page lets the user uncheck the access to Google Drive (#432)
            flow.RequiredScopes = new[] { isAccessRestricted ? DriveService.Scope.DriveFile : DriveService.Scope.Drive };
            flow.MissingScopesMessage = "Google Drive: access to your files was not granted." + System.Environment.NewLine + System.Environment.NewLine +
                "Please add the account again and make sure the checkbox for Google Drive access is enabled on Google's consent page.";

            return flow;
        }

        public static async Task<DriveService> GetClient(AccountConfiguration account)
        {
            return await GetClient(new TokenResponse { RefreshToken = account.Secret }, account.Type == StorageType.GoogleDriveRestricted);
        }

        public static async Task<DriveService> GetClient(TokenResponse token, bool isAccessRestricted)
        {
            var credentials = new UserCredential(
               isAccessRestricted ? AuthFlowRestricted : AuthFlow,
               null,
               token);

            var driveInitializer = new BaseClientService.Initializer
            {
                HttpClientInitializer = credentials,
                HttpClientFactory = new GoogleDriveHttpClientFactory(),
                ApplicationName = "KeeAnywhere",
            };

            var client = new DriveService(driveInitializer);
            client.HttpClient.Timeout = ProxyTools.RequestTimeout;

            return client;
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
