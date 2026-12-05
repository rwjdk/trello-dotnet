using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Control
{
    /// <summary>
    /// Enum vis JSON Property Converter
    /// </summary>
    /// <typeparam name="T"></typeparam>
    internal class EnumViaJsonPropertyConverter<T> : JsonConverter<T> where T : Enum
    {
        private readonly struct Utf8EnumEntry
        {
            public readonly byte[] Utf8Name;
            public readonly T Value;

            public Utf8EnumEntry(byte[] utf8Name, T value)
            {
                Utf8Name = utf8Name;
                Value = value;
            }
        }

        private static readonly Utf8EnumEntry[] Utf8Entries;
        private static readonly FrozenDictionary<string, T> StringToEnum;
        private static readonly FrozenDictionary<T, string> EnumToString;
        private static readonly bool HasTrueValue;
        private static readonly T TrueValue;
        private static readonly bool HasFalseValue;
        private static readonly T FalseValue;
        private static readonly bool HasUnknown;
        private static readonly T UnknownValue;

        static EnumViaJsonPropertyConverter()
        {
            FieldInfo[] fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static);
            Dictionary<string, T> stringToEnum = new Dictionary<string, T>(fields.Length, StringComparer.Ordinal);
            Dictionary<T, string> enumToString = new Dictionary<T, string>(fields.Length);
            List<Utf8EnumEntry> utf8Entries = new List<Utf8EnumEntry>(fields.Length);

            foreach (FieldInfo field in fields)
            {
                T value = (T)field.GetValue(null);
                if (field.Name == "Unknown")
                {
                    HasUnknown = true;
                    UnknownValue = value;
                }

                object[] customAttributes = field.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false);
                if (customAttributes.Length > 0)
                {
                    string name = ((JsonPropertyNameAttribute)customAttributes[0]).Name;
                    if (stringToEnum.TryAdd(name, value))
                    {
                        utf8Entries.Add(new Utf8EnumEntry(Encoding.UTF8.GetBytes(name), value));
                        if (name == "true")
                        {
                            HasTrueValue = true;
                            TrueValue = value;
                        }
                        else if (name == "false")
                        {
                            HasFalseValue = true;
                            FalseValue = value;
                        }
                    }

                    enumToString.TryAdd(value, name);
                }
            }

            Utf8Entries = utf8Entries.ToArray();
            StringToEnum = stringToEnum.ToFrozenDictionary(StringComparer.Ordinal);
            EnumToString = enumToString.ToFrozenDictionary();
        }

        /// <inheritdoc />
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.True)
            {
                if (HasTrueValue)
                {
                    return TrueValue;
                }

                return HasUnknown ? UnknownValue : throw new Exception($"Could not covert string value 'true' to Enum of type '{typeToConvert}'");
            }

            if (reader.TokenType == JsonTokenType.False)
            {
                if (HasFalseValue)
                {
                    return FalseValue;
                }

                return HasUnknown ? UnknownValue : throw new Exception($"Could not covert string value 'false' to Enum of type '{typeToConvert}'");
            }

            if (reader.TokenType == JsonTokenType.String && Utf8Entries.Length <= 24)
            {
                Utf8EnumEntry[] entries = Utf8Entries;
                for (int i = 0; i < entries.Length; i++)
                {
                    if (reader.ValueTextEquals(entries[i].Utf8Name))
                    {
                        return entries[i].Value;
                    }
                }
            }

            string stringValue = reader.GetString();
            if (string.IsNullOrWhiteSpace(stringValue))
            {
                return default;
            }

            if (StringToEnum.TryGetValue(stringValue, out T result))
            {
                return result;
            }

            if (HasUnknown)
            {
                return UnknownValue;
            }

            throw new Exception($"Could not covert string value '{stringValue}' to Enum of type '{typeToConvert}'");
        }

        /// <inheritdoc />
        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(EnumToString.TryGetValue(value, out string name) ? name : value.GetJsonPropertyName());
        }
    }
}