using System;
using System.Collections.Generic;
using System.Reflection;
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
        private static readonly Dictionary<string, T> StringToEnum;
        private static readonly Dictionary<T, string> EnumToString;
        private static readonly bool HasUnknown;
        private static readonly T UnknownValue;

        static EnumViaJsonPropertyConverter()
        {
            FieldInfo[] fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static);
            StringToEnum = new Dictionary<string, T>(fields.Length, StringComparer.Ordinal);
            EnumToString = new Dictionary<T, string>(fields.Length);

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
                    if (!StringToEnum.ContainsKey(name))
                    {
                        StringToEnum.Add(name, value);
                    }

                    if (!EnumToString.ContainsKey(value))
                    {
                        EnumToString.Add(value, name);
                    }
                }
            }
        }

        /// <inheritdoc />
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string stringValue;
            if (reader.TokenType == JsonTokenType.True)
            {
                stringValue = "true";
            }
            else if (reader.TokenType == JsonTokenType.False)
            {
                stringValue = "false";
            }
            else
            {
                stringValue = reader.GetString();
            }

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