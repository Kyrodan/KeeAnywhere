using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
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

            // Dictionaries with [JsonEncrypt(Keys = ...)]: encrypt the values of these keys only
            foreach (var prop in props.Where(p => p.PropertyType == typeof(Dictionary<string, string>)))
            {
                var pi = type.GetProperty(prop.UnderlyingName);
                var attribute = pi != null ? (JsonEncryptAttribute)pi.GetCustomAttribute(typeof(JsonEncryptAttribute), true) : null;
                if (attribute != null && attribute.Keys != null && attribute.Keys.Length > 0)
                {
                    prop.ValueProvider = new ProtectedDictionaryValueProvider(pi, attribute.Keys);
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

        internal class ProtectedDictionaryValueProvider : IValueProvider
        {
            private readonly PropertyInfo _targetProperty;
            private readonly string[] _keys;

            public ProtectedDictionaryValueProvider(PropertyInfo targetProperty, string[] keys)
            {
                if (targetProperty == null) throw new ArgumentNullException("targetProperty");
                if (keys == null) throw new ArgumentNullException("keys");

                _targetProperty = targetProperty;
                _keys = keys;
            }

            public void SetValue(object target, object value)
            {
                var dictionary = (Dictionary<string, string>)value;
                if (dictionary != null)
                {
                    foreach (var key in _keys)
                    {
                        string stored;
                        if (!dictionary.TryGetValue(key, out stored) || stored == null || !stored.StartsWith(ProtectedValuePrefix)) continue;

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

            public object GetValue(object target)
            {
                var dictionary = (Dictionary<string, string>)_targetProperty.GetValue(target);
                if (dictionary == null) return null;

                try
                {
                    // Copy: the account in memory keeps the plain value
                    var copy = new Dictionary<string, string>(dictionary);
                    foreach (var key in _keys)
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