using System;
using Newtonsoft.Json;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// Converts OpenVK <c>deactivated</c> values, which may be emitted either as a boolean
    /// (<c>false</c>/<c>true</c> in <c>User::toVkApiStruct</c>) or as a VK reason string
    /// (<c>"deleted"</c>/<c>"banned"</c>) or <c>null</c>.
    /// </summary>
    public sealed class DeactivatedConverter : JsonConverter
    {
        /// <summary>Determines whether this converter handles the specified type.</summary>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(string);
        }

        /// <summary>Reads the JSON token into a nullable deactivation reason string.</summary>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                case JsonToken.Undefined:
                    return null;

                case JsonToken.Boolean:
                    return (bool)reader.Value ? "deactivated" : null;

                case JsonToken.String:
                    var text = (string)reader.Value;
                    return string.IsNullOrEmpty(text) ? null : text;

                case JsonToken.StartObject:
                case JsonToken.StartArray:
                    reader.Skip();
                    return null;

                default:
                    return reader.Value?.ToString();
            }
        }

        /// <summary>Uses default string/null serialization.</summary>
        public override bool CanWrite => false;

        /// <summary>Not used because <see cref="CanWrite"/> is false.</summary>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }
    }
}
