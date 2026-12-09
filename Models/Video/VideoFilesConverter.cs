using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace OpenVkNetApi.Models.Video
{
    /// <summary>
    /// Handles cases where the OpenVK API returns an empty array `[]`
    /// instead of a `VideoFiles` object `{}` when video files are unavailable/processing.
    /// </summary>
    public sealed class VideoFilesConverter : JsonConverter
    {
        /// <summary>Determines whether this converter handles the target type.</summary>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(VideoFiles);
        }

        /// <summary>Reads the server response for the target type.</summary>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null || reader.TokenType == JsonToken.Boolean)
                return null;

            if (reader.TokenType != JsonToken.StartObject)
            {
                reader.Skip();
                return null;
            }

            // Load JObject to bypass the serializer circular dependency loop
            var obj = JObject.Load(reader);
            return new VideoFiles
            {
                External = obj["external"]?.Type == JTokenType.String ? obj["external"].Value<string>() : null,
                Mp4240 = obj["mp4_240"]?.Type == JTokenType.String ? obj["mp4_240"].Value<string>() : null,
                Mp4360 = obj["mp4_360"]?.Type == JTokenType.String ? obj["mp4_360"].Value<string>() : null,
                Mp4480 = obj["mp4_480"]?.Type == JTokenType.String ? obj["mp4_480"].Value<string>() : null,
                Mp4720 = obj["mp4_720"]?.Type == JTokenType.String ? obj["mp4_720"].Value<string>() : null,
                Mp41080 = obj["mp4_1080"]?.Type == JTokenType.String ? obj["mp4_1080"].Value<string>() : null,
                Hls = obj["hls"]?.Type == JTokenType.String ? obj["hls"].Value<string>() : null
            };
        }

        /// <summary>Writes the target value as JSON.</summary>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            var files = (VideoFiles)value;
            writer.WriteStartObject();
            WriteIfNotNull(writer, "external", files.External);
            WriteIfNotNull(writer, "mp4_240", files.Mp4240);
            WriteIfNotNull(writer, "mp4_360", files.Mp4360);
            WriteIfNotNull(writer, "mp4_480", files.Mp4480);
            WriteIfNotNull(writer, "mp4_720", files.Mp4720);
            WriteIfNotNull(writer, "mp4_1080", files.Mp41080);
            WriteIfNotNull(writer, "hls", files.Hls);
            writer.WriteEndObject();
        }

        private static void WriteIfNotNull(JsonWriter writer, string name, string value)
        {
            if (value == null)
                return;

            writer.WritePropertyName(name);
            writer.WriteValue(value);
        }
    }
}
