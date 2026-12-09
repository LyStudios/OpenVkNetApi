using Newtonsoft.Json;
using System;

namespace OpenVkNetApi.Models.Audio
{
    /// <summary>
    /// Handles cases where the OpenVK API returns `false` (boolean)
    /// instead of an `AudioKeys` object when keys are unavailable/invalid.
    /// </summary>
    public sealed class AudioKeysConverter : JsonConverter
    {
        /// <summary>Determines whether this converter handles the target type.</summary>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(AudioKeys);
        }

        /// <summary>Reads the server response for the target type.</summary>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Boolean || reader.TokenType == JsonToken.Null)
                return null;

            if (reader.TokenType != JsonToken.StartObject)
            {
                reader.Skip();
                return null;
            }

            var keys = new AudioKeys();
            serializer.Populate(reader, keys);
            return keys;
        }

        /// <summary>Gets a value indicating whether this converter handles serialization.</summary>
        public override bool CanWrite => false;

        /// <summary>Writes the target value as JSON.</summary>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }
    }
}
