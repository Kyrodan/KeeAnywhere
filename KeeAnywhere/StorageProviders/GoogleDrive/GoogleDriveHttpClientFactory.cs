using System.Net.Http;
using Google.Apis.Http;

namespace KeeAnywhere.StorageProviders.GoogleDrive
{
    public class GoogleDriveHttpClientFactory : HttpClientFactory
    {
        // CreateHandler returns the HttpClientHandler wrapped in a StreamInterceptionHandler, so the proxy has to be
        // applied here - otherwise the proxy settings of KeePass are ignored
        protected override HttpClientHandler CreateClientHandler()
        {
            var handler = base.CreateClientHandler();
            handler.ApplyProxy();

            return handler;
        }
    }
}