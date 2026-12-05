using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json.Serialization;
using TrelloDotNet.Model;

namespace TrelloDotNet.Control
{
    internal class QueryParametersBuilder
    {
        private enum SupportedPropertyKind
        {
            String,
            Int,
            Decimal,
            DateTimeOffset,
            Bool,
            StringList,
            Enum,
            Unsupported
        }

        private sealed class QueryPropertyDescriptor
        {
            public string JsonName { get; }
            public bool IncludeIfNull { get; }
            public SupportedPropertyKind Kind { get; }
            public Type PropertyType { get; }
            public Func<object, object> Getter { get; }

            public QueryPropertyDescriptor(string jsonName, bool includeIfNull, SupportedPropertyKind kind, Type propertyType, Func<object, object> getter)
            {
                JsonName = jsonName;
                IncludeIfNull = includeIfNull;
                Kind = kind;
                PropertyType = propertyType;
                Getter = getter;
            }
        }

        private static readonly ConcurrentDictionary<Type, QueryPropertyDescriptor[]> PropertyCache = new ConcurrentDictionary<Type, QueryPropertyDescriptor[]>();

        internal QueryParameter[] GetViaQueryParameterAttributes<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(T instance)
        {
            QueryPropertyDescriptor[] descriptors = PropertyCache.GetOrAdd(typeof(T), static type => BuildDescriptors(type));
            List<QueryParameter> parameters = new List<QueryParameter>(descriptors.Length);

            foreach (QueryPropertyDescriptor descriptor in descriptors)
            {
                object rawValue = descriptor.Getter(instance);
                if (rawValue == null && !descriptor.IncludeIfNull)
                {
                    continue;
                }

                switch (descriptor.Kind)
                {
                    case SupportedPropertyKind.String:
                        parameters.Add(rawValue == null ? new QueryParameter(descriptor.JsonName, string.Empty) : new QueryParameter(descriptor.JsonName, (string)rawValue));
                        break;
                    case SupportedPropertyKind.Int:
                        parameters.Add(new QueryParameter(descriptor.JsonName, (int?)rawValue));
                        break;
                    case SupportedPropertyKind.Decimal:
                        parameters.Add(new QueryParameter(descriptor.JsonName, (decimal?)rawValue));
                        break;
                    case SupportedPropertyKind.DateTimeOffset:
                        parameters.Add(new QueryParameter(descriptor.JsonName, (DateTimeOffset?)rawValue));
                        break;
                    case SupportedPropertyKind.Bool:
                        parameters.Add(new QueryParameter(descriptor.JsonName, (bool?)rawValue));
                        break;
                    case SupportedPropertyKind.StringList:
                        List<string> list = (List<string>)rawValue;
                        parameters.Add(list == null ? new QueryParameter(descriptor.JsonName, string.Empty) : new QueryParameter(descriptor.JsonName, list));
                        break;
                    case SupportedPropertyKind.Enum:
                        parameters.Add(new QueryParameter(descriptor.JsonName, ((Enum)rawValue).GetJsonPropertyName()));
                        break;
                    default:
                        throw new Exception($"Unsupported type of Property: {descriptor.JsonName} - Type: {descriptor.PropertyType}");
                }
            }

            return parameters.ToArray();
        }

        [UnconditionalSuppressMessage("Trimming", "IL2070", Justification = "All types passed to QueryParametersBuilder are annotated with DynamicallyAccessedMemberTypes.PublicProperties.")]
        private static QueryPropertyDescriptor[] BuildDescriptors(Type type)
        {
            PropertyInfo[] propertyInfos = type.GetProperties();
            List<QueryPropertyDescriptor> descriptors = new List<QueryPropertyDescriptor>();

            foreach (PropertyInfo property in propertyInfos)
            {
                object[] updateableAttributes = property.GetCustomAttributes(typeof(QueryParameterAttribute), true);
                if (updateableAttributes.Length == 0)
                {
                    continue;
                }

                object[] jsonPropertyNameAttributes = property.GetCustomAttributes(typeof(JsonPropertyNameAttribute), true);
                if (jsonPropertyNameAttributes.Length == 0)
                {
                    continue;
                }

                JsonPropertyNameAttribute jsonPropertyName = (JsonPropertyNameAttribute)jsonPropertyNameAttributes[0];
                QueryParameterAttribute updateableAttribute = (QueryParameterAttribute)updateableAttributes[0];
                Type propertyType = property.PropertyType;

                SupportedPropertyKind kind;
                if (propertyType == typeof(string))
                {
                    kind = SupportedPropertyKind.String;
                }
                else if (propertyType == typeof(int) || propertyType == typeof(int?))
                {
                    kind = SupportedPropertyKind.Int;
                }
                else if (propertyType == typeof(decimal) || propertyType == typeof(decimal?))
                {
                    kind = SupportedPropertyKind.Decimal;
                }
                else if (propertyType == typeof(DateTimeOffset) || propertyType == typeof(DateTimeOffset?))
                {
                    kind = SupportedPropertyKind.DateTimeOffset;
                }
                else if (propertyType == typeof(bool) || propertyType == typeof(bool?))
                {
                    kind = SupportedPropertyKind.Bool;
                }
                else if (propertyType == typeof(List<string>))
                {
                    kind = SupportedPropertyKind.StringList;
                }
                else if (propertyType.BaseType == typeof(Enum))
                {
                    kind = SupportedPropertyKind.Enum;
                }
                else
                {
                    kind = SupportedPropertyKind.Unsupported;
                }

                descriptors.Add(new QueryPropertyDescriptor(
                    jsonPropertyName.Name,
                    updateableAttribute.IncludeIfNull,
                    kind,
                    propertyType,
                    CompileGetter(type, property)));
            }

            return descriptors.ToArray();
        }

        private static Func<object, object> CompileGetter(Type declaringType, PropertyInfo property)
        {
            ParameterExpression instanceParam = Expression.Parameter(typeof(object), "instance");
            UnaryExpression typedInstance = Expression.Convert(instanceParam, declaringType);
            MemberExpression propertyAccess = Expression.Property(typedInstance, property);
            UnaryExpression boxedResult = Expression.Convert(propertyAccess, typeof(object));
            return Expression.Lambda<Func<object, object>>(boxedResult, instanceParam).Compile();
        }

        internal void AdjustForNamedPosition(IEnumerable<QueryParameter> parameters, NamedPosition? namedPosition)
        {
            if (!namedPosition.HasValue)
            {
                return;
            }

            QueryParameter parameter = parameters.FirstOrDefault(x => x.Name == "pos");
            if (parameter != null)
            {
                parameter.Type = QueryParameterType.String;
                switch (namedPosition.Value)
                {
                    case NamedPosition.Top:
                        parameter.SetRawValue("top");
                        break;
                    case NamedPosition.Bottom:
                        parameter.SetRawValue("bottom");
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }
}