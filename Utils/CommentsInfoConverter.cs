using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// Deserializes <see cref="CommentsInfo"/> from either a standard VK/OpenVK comments object
    /// or a bare integer count (such as video items returned by <c>newsfeed.get</c> with <c>filters=video</c>).
    /// </summary>
    public sealed class CommentsInfoConverter : JsonConverter
    {
        /// <summary>Determines whether this converter handles <see cref="CommentsInfo"/>.</summary>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(CommentsInfo);
        }

        /// <summary>Reads a <see cref="CommentsInfo"/> from an object or integer count.</summary>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                case JsonToken.Undefined:
                    return null;

                case JsonToken.Integer:
                    return new CommentsInfo
                    {
                        Count = Convert.ToInt32(reader.Value, CultureInfo.InvariantCulture)
                    };

                case JsonToken.StartObject:
                    var obj = JObject.Load(reader);
                    var info = new CommentsInfo
                    {
                        Count = ResponseJson.TryGetInt(obj["count"])
                    };

                    var canPostToken = obj["can_post"];
                    if (canPostToken != null && canPostToken.Type != JTokenType.Null)
                    {
                        if (canPostToken.Type == JTokenType.Boolean)
                            info.CanPost = (bool)canPostToken;
                        else
                        {
                            var canPostInt = ResponseJson.TryGetInt(canPostToken);
                            if (canPostInt.HasValue)
                                info.CanPost = canPostInt.Value != 0;
                        }
                    }

                    if (obj["list"] is JArray listToken)
                        info.List = ResponseJson.Convert<List<CommentPreview>>(listToken);

                    return info;

                case JsonToken.StartArray:
                    reader.Skip();
                    return null;

                default:
                    return null;
            }
        }

        /// <summary>Uses default object serialization.</summary>
        public override bool CanWrite => false;

        /// <summary>Not used because <see cref="CanWrite"/> is false.</summary>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotSupportedException();
        }
    }
}
