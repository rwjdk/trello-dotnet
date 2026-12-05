using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;
using TrelloDotNet.Model;

namespace TrelloDotNet.Control
{
    internal static class EnumHelper
    {
        private static readonly ConcurrentDictionary<Enum, string> JsonPropertyNameCache = new ConcurrentDictionary<Enum, string>();
        private static readonly ConcurrentDictionary<Enum, LabelColorInfo> ColorInfoCache = new ConcurrentDictionary<Enum, LabelColorInfo>();

        internal static string GetJsonPropertyName(this Enum enumVal)
        {
            return JsonPropertyNameCache.GetOrAdd(enumVal, ResolveJsonPropertyName);
        }

        internal static LabelColorInfo GetColorInfo(this Enum enumVal)
        {
            return ColorInfoCache.GetOrAdd(enumVal, ResolveColorInfo);
        }

        [UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "Enum fields are preserved for enum values queried at runtime.")]
        private static string ResolveJsonPropertyName(Enum value)
        {
            Type type = value.GetType();
            MemberInfo[] memInfo = type.GetMember(value.ToString());
            if (memInfo.Length == 0)
            {
                return null;
            }

            object[] attributes = memInfo[0].GetCustomAttributes(typeof(JsonPropertyNameAttribute), false);
            return attributes.Length > 0 ? ((JsonPropertyNameAttribute)attributes[0]).Name : null;
        }

        [UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "Enum fields are preserved for enum values queried at runtime.")]
        private static LabelColorInfo ResolveColorInfo(Enum value)
        {
            Type type = value.GetType();
            MemberInfo[] memInfo = type.GetMember(value.ToString());
            if (memInfo.Length == 0)
            {
                return null;
            }

            object[] attributes = memInfo[0].GetCustomAttributes(typeof(LabelColorInfo), false);
            return attributes.Length > 0 ? (LabelColorInfo)attributes[0] : null;
        }
    }
}