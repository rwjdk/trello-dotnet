using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using TrelloDotNet.Control;

namespace TrelloDotNet.Model.Batch
{
    /// <summary>
    /// Represents the result of a batch request to the Trello API, containing the raw response data.
    /// </summary>
    public class BatchResult
    {
        /// <summary>
        /// The raw response data from the batch request as a JSON element. Use <see cref="GetData{T}()"/> to deserialize this data into a specific type.
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Value200)]
        [JsonInclude]
        public JsonElement Data { get; internal set; }

        /// <summary>
        /// Deserializes the raw response data into the specified type.
        /// </summary>
        /// <typeparam name="T">The type to deserialize the response data to.</typeparam>
        /// <returns>The deserialized response data as the specified type.</returns>
        [RequiresUnreferencedCode("Deserializing arbitrary custom types may require types that cannot be statically analyzed.")]
        [RequiresDynamicCode("Deserializing arbitrary custom types may require dynamic code generation.")]
        public T GetData<T>()
        {
            JsonTypeInfo typeInfo = TrelloJsonSerializerContext.Default.GetTypeInfo(typeof(T));
            if (typeInfo is JsonTypeInfo<T> typedInfo)
            {
                return Data.Deserialize(typedInfo);
            }

            return Data.Deserialize<T>();
        }

        internal T GetData<T>(JsonTypeInfo<T> typeInfo)
        {
            return Data.Deserialize(typeInfo);
        }
    }
}




