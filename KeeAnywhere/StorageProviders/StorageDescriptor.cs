using System;
using System.Drawing;
using KeeAnywhere.Configuration;

namespace KeeAnywhere.StorageProviders
{
    public class StorageDescriptor
    {
        public StorageDescriptor(StorageType type, string friendlyName, string scheme, Func<AccountConfiguration, IStorageProvider> providerFactory, Func<IStorageConfigurator> configuratorFactory, Image smallImage, Action<string> invalidateCacheAction = null)
        {
            Type = type;
            FriendlyName = friendlyName;
            Scheme = scheme;
            ProviderFactory = providerFactory;
            ConfiguratorFactory = configuratorFactory;
            SmallImage = smallImage;
            InvalidateCacheAction = invalidateCacheAction;
        }

        public StorageType Type { get; private set; }
        public string FriendlyName { get; set; }
        public string Scheme { get; private set; }
        public Func<AccountConfiguration, IStorageProvider> ProviderFactory { get; private set; }
        public Func<IStorageConfigurator> ConfiguratorFactory { get; private set; }
        public Image SmallImage { get; private set; }

        /// <summary>
        /// Optional: removes a cached API client of the given account id (e.g. after re-authorization).
        /// </summary>
        public Action<string> InvalidateCacheAction { get; private set; }

        /// <summary>
        /// Optional: keys of AccountConfiguration.AdditionalSettings that contain secrets - their values are
        /// encrypted like AccountConfiguration.Secret (e.g. the session token of S3).
        /// </summary>
        public string[] SecretSettings { get; set; }
    }
}