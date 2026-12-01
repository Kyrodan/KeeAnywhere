using System.Threading.Tasks;
using KeeAnywhere.Configuration;
using Kyrodan.HiDrive;
using Kyrodan.HiDrive.Authentication;

namespace KeeAnywhere.StorageProviders.HiDrive
{
    public static class HiDriveHelper
    {
        /*
            The consumer key and the secret key included here are dummy keys.
            You should go to https://dev.strato.com/hidrive/get_key to create your own application
            and get your own keys. Use "Native" for "Project App Type"!

            This is done to prevent bots from scraping the keys from the source code posted on the web.

            Every now and then an accidental checkin of keys may occur, but these are all dummy applications
            created specifically for development that are deleted frequently and limited to the developer,
            never the real production keys.
        */

        internal const string HiDriveClientId = ApiKeys.HiDriveClientId;
        internal const string HiDriveClientSecret = ApiKeys.HiDriveClientSecret;

        public static IHiDriveAuthenticator GetAuthenticator()
        {
            return new HiDriveAuthenticator(HiDriveClientId, HiDriveClientSecret, ProxyTools.CreateHttpClientHandler);
        }

        internal static IHiDriveClient GetClient(IHiDriveAuthenticator authenticator)
        {
            // Default of the SDK is 100 seconds - too short for big databases on slow connections (#139)
            return new HiDriveClient(authenticator, ProxyTools.CreateHttpClientHandler) { Timeout = ProxyTools.RequestTimeout };
        }

        public static async Task<IHiDriveClient> GetClient(AccountConfiguration account)
        {
            var authenticator = GetAuthenticator();

            // HiDrive issues a new refresh token shortly before the old one expires. Keep the newest one in the
            // account, so it is persisted when KeePass closes (ConfigurationService.Save in KeeAnywhereExt.Terminate) -
            // otherwise the stored token expires after about 60 days and the account has to be authorized again.
            // Also raised by the first refresh below and by the automatic refreshes before requests.
            authenticator.TokenRefreshed += (sender, token) => account.Secret = token.RefreshToken;
            await authenticator.AuthenticateByRefreshTokenAsync(account.Secret);

            return GetClient(authenticator);
        }
    }
}
