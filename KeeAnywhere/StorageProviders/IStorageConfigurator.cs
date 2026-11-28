using System.Threading.Tasks;
using KeeAnywhere.Configuration;

namespace KeeAnywhere.StorageProviders
{
    public interface IStorageConfigurator
    {
        Task<AccountConfiguration> CreateAccount();
    }

    // Account types configured with a form (no OAuth flow) can be edited (#525)
    public interface IEditableStorageConfigurator : IStorageConfigurator
    {
        // Shows the account form filled with the given account; returns the new account data or null if cancelled
        Task<AccountConfiguration> EditAccount(AccountConfiguration account);
    }
}