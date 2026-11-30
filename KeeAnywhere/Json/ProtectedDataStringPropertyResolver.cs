using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using KeeAnywhere.Configuration;
using KeeAnywhere.StorageProviders;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace KeeAnywhere.Json
{
    internal class ProtectedDataStringPropertyResolver : DefaultContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            var props = base.CreateProperties(type, memberSerialization);

            // Find all string properties that have a [JsonEncrypt] attribute applied
            // and attach an ProtectedDataStringValueProvider instance to them
            foreach (var prop in props.Where(p => p.PropertyType == typeof(string)))
            {
                var pi = type.GetProperty(prop.UnderlyingName);
                if (pi != null && pi.GetCustomAttribute(typeof(JsonEncryptAttribute), true) != null)
                {
                    prop.ValueProvider =
                        new ProtectedDataStringValueProvider(pi);
                }
            }

            // AccountConfiguration.AdditionalSettings with [JsonEncrypt]: the provider of the account defines which
            // values are secrets (StorageDescriptor.SecretSettings)
            if (type == typeof(AccountConfiguration))
            {
                foreach (var prop in props.Where(p => p.PropertyType == typeof(Dictionary<string, string>)))
                {
                    var pi = type.GetProperty(prop.UnderlyingName);
                    if (pi != null && pi.GetCustomAttribute(typeof(JsonEncryptAttribute), true) != null)
                    {
                        prop.ValueProvider = new ProtectedSettingsValueProvider(pi);
                    }
                }
            }

            return props;
        }

        private static string Protect(string value)
        {
            var encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(value), null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encrypted);
        }

        private static string Unprotect(string value)
        {
            var buffer = ProtectedData.Unprotect(Convert.FromBase64String(value), null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(buffer);
        }

        // Encrypted dictionary values get this prefix: values written by older versions (unencrypted) are read
        // as they are and encrypted with the next save. Base64 never contains ':'.
        internal const string ProtectedValuePrefix = "protected:";

        internal class ProtectedSettingsValueProvider : IValueProvider
        {
            private readonly PropertyInfo _targetProperty;

            public ProtectedSettingsValueProvider(PropertyInfo targetProperty)
            {
                if (targetProperty == null) throw new ArgumentNullException("targetProperty");

                _targetProperty = targetProperty;
            }

            // Reading: every value with the prefix is decrypted - independent of the provider, so the type of the
            // account doesn't need to be known (yet) while deserializing
            public void SetValue(object target, object value)
            {
                var dictionary = (Dictionary<string, string>)value;
                if (dictionary != null)
                {
                    foreach (var key in dictionary.Keys.ToArray())
                    {
                        var stored = dictionary[key];
                        if (stored == null || !stored.StartsWith(ProtectedValuePrefix)) continue;

                        try
                        {
                            dictionary[key] = Unprotect(stored.Substring(ProtectedValuePrefix.Length));
                        }
                        catch (Exception ex)
                        {
                            throw new JsonDecryptException(ex);
                        }
                    }
                }

                _targetProperty.SetValue(target, dictionary);
            }

            // Writing: the values of the provider's SecretSettings are encrypted
            public object GetValue(object target)
            {
                var dictionary = (Dictionary<string, string>)_targetProperty.GetValue(target);
                if (dictionary == null) return null;

                var account = (AccountConfiguration)target;
                var descriptor = StorageRegistry.Descriptors.FirstOrDefault(_ => _.Type == account.Type);
                var secretSettings = descriptor != null ? descriptor.SecretSettings : null;
                if (secretSettings == null || secretSettings.Length == 0) return dictionary;

                try
                {
                    // Copy: the account in memory keeps the plain value
                    var copy = new Dictionary<string, string>(dictionary);
                    foreach (var key in secretSettings)
                    {
                        string plain;
                        if (copy.TryGetValue(key, out plain) && plain != null)
                            copy[key] = ProtectedValuePrefix + Protect(plain);
                    }

                    return copy;
                }
                catch (Exception ex)
                {
                    throw new JsonEncryptException(ex);
                }
            }
        }

        internal class ProtectedDataStringValueProvider : IValueProvider
        {
            private readonly PropertyInfo _targetProperty;

            public ProtectedDataStringValueProvider(PropertyInfo targetProperty)
            {
                if (targetProperty == null) throw new ArgumentNullException("targetProperty");

                this._targetProperty = targetProperty;
            }

            public void SetValue(object target, object value)
            {
                try
                {
                    if (value == null)
                    {
                        return;
                    }
                    var encrypted = Convert.FromBase64String((string)value);
                    var buffer = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);

                    var decryptedValue = Encoding.UTF8.GetString(buffer);
                    _targetProperty.SetValue(target, decryptedValue);
                }
                catch (Exception ex)
                {
                    throw new JsonDecryptException(ex);
                }
            }

            public object GetValue(object target)
            {
                try
                {
                    var value = (string)_targetProperty.GetValue(target);
                    if (value == null)
                    {
                        return null;
                    }

                    var buffer = Encoding.UTF8.GetBytes(value);
                    var encrypted = ProtectedData.Protect(buffer, null, DataProtectionScope.CurrentUser);

                    return Convert.ToBase64String(encrypted);
                }
                catch (Exception ex)
                {
                    throw new JsonEncryptException(ex);
                }
            }
        }
    }
}