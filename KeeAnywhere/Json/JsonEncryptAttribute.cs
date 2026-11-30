using System;

namespace KeeAnywhere.Json
{
    [AttributeUsage(AttributeTargets.Property)]
    public class JsonEncryptAttribute : Attribute
    {
        // For Dictionary<string, string> properties: only the values of these keys are encrypted
        public string[] Keys { get; set; }
    }
}
