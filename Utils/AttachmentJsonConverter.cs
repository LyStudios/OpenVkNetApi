using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Attachments;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// Custom JSON converter for handling polymorphic <see cref="Attachment"/> objects and lists.
    /// Manages serialization and deserialization based on the "type" field of each attachment.
    /// </summary>
    public class AttachmentJsonConverter : JsonConverter
    {
        /// <summary>
        /// Determines whether this converter can convert the specified object type.
        /// </summary>
        /// <param name="objectType">The type of the object to convert.</param>
        /// <returns><c>true</c> if the type is a list of attachments or an attachment; otherwise, <c>false</c>.</returns>
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(List<Attachment>) || typeof(Attachment).GetTypeInfo().IsAssignableFrom(objectType.GetTypeInfo());
        }

        /// <summary>
        /// Writes the JSON representation of the attachment or attachment list.
        /// </summary>
        /// <param name="writer">The JSON writer to write to.</param>
        /// <param name="value">The attachment or list of attachments to serialize.</param>
        /// <param name="serializer">The calling serializer.</param>
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            if (value is List<Attachment> list)
            {
                var array = new JArray();
                foreach (var att in list)
                {
                    if (att != null)
                        array.Add(SerializeAttachment(att, serializer));
                }
                array.WriteTo(writer);
                return;
            }

            if (value is Attachment singleAtt)
            {
                var obj = SerializeAttachment(singleAtt, serializer);
                obj?.WriteTo(writer);
                return;
            }

            writer.WriteNull();
        }

        /// <summary>
        /// Reads the JSON representation and deserializes it into typed attachment objects.
        /// </summary>
        /// <param name="reader">The JSON reader to read from.</param>
        /// <param name="objectType">The target object type.</param>
        /// <param name="existingValue">The existing value of the object being read.</param>
        /// <param name="serializer">The calling serializer.</param>
        /// <returns>A deserialized <see cref="Attachment"/> or list of <see cref="Attachment"/> objects.</returns>
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            bool expectsList = objectType == typeof(List<Attachment>);
            if (reader.TokenType == JsonToken.Null) return null;

            if (reader.TokenType == JsonToken.StartArray)
            {
                var array = JArray.Load(reader);
                var result = new List<Attachment>();

                foreach (var token in array)
                {
                    var att = DeserializeAttachment(token, serializer);
                    if (att != null)
                        result.Add(att);
                }

                return expectsList ? (object)result : (result.Count > 0 ? result[0] : null);
            }

            if (reader.TokenType == JsonToken.StartObject)
            {
                var obj = JObject.Load(reader);
                var att = DeserializeAttachment(obj, serializer);
                if (expectsList)
                    return att != null ? new List<Attachment> { att } : new List<Attachment>();

                return att;
            }

            return expectsList ? (object)new List<Attachment>() : null;
        }

        private static JObject SerializeAttachment(Attachment att, JsonSerializer serializer)
        {
            if (att == null) return null;

            JToken payload = null;
            switch (att)
            {
                case PhotoAttachment photo:
                    payload = photo.Photo != null ? JToken.FromObject(photo.Photo, serializer) : null;
                    break;
                case VideoAttachment video:
                    payload = video.Video != null ? JToken.FromObject(video.Video, serializer) : null;
                    break;
                case AudioAttachment audio:
                    payload = audio.Audio != null ? JToken.FromObject(audio.Audio, serializer) : null;
                    break;
                case DocumentAttachment doc:
                    payload = doc.Document != null ? JToken.FromObject(doc.Document, serializer) : null;
                    break;
                case NoteAttachment note:
                    payload = note.Note != null ? JToken.FromObject(note.Note, serializer) : null;
                    break;
                case PollAttachment poll:
                    payload = poll.Poll != null ? JToken.FromObject(poll.Poll, serializer) : null;
                    break;
                case StickerAttachment sticker:
                    payload = sticker.Sticker != null ? JToken.FromObject(sticker.Sticker, serializer) : null;
                    break;
                case WallAttachment wall:
                    payload = wall.Wall != null ? JToken.FromObject(wall.Wall, serializer) : null;
                    break;
                case GiftAttachment gift:
                    payload = gift.Gift != null ? JToken.FromObject(gift.Gift, serializer) : null;
                    break;
                case UnknownAttachment unknown:
                    payload = att.Type != null ? unknown.Raw?[att.Type] : null;
                    break;
            }

            return new JObject
            {
                ["type"] = att.Type,
                [att.Type ?? "payload"] = payload
            };
        }

        private static T DeserializePayload<T>(JToken payload, JsonSerializer serializer) where T : class
        {
            if (payload is JObject obj)
                return obj.ToObject<T>(serializer);

            return null;
        }

        private static Attachment DeserializeAttachment(JToken token, JsonSerializer serializer)
        {
            if (!(token is JObject obj)) return null;

            var type = obj["type"]?.ToString();
            if (string.IsNullOrEmpty(type))
            {
                if (obj["nid"] != null || (obj["view_url"] != null && obj["title"] != null))
                {
                    return new NoteAttachment
                    {
                        Type = "note",
                        Note = obj.ToObject<OpenVkNetApi.Models.Notes.Note>(serializer)
                    };
                }

                return null;
            }

            Attachment attachment = null;
            switch (type)
            {
                case "photo":
                    var photoAtt = new PhotoAttachment { Type = "photo" };
                    photoAtt.Photo = DeserializePayload<OpenVkNetApi.Models.Photos.Photo>(obj["photo"], serializer);
                    attachment = photoAtt;
                    break;
                case "video":
                    var videoAtt = new VideoAttachment { Type = "video" };
                    videoAtt.Video = DeserializePayload<OpenVkNetApi.Models.Video.Video>(obj["video"], serializer);
                    attachment = videoAtt;
                    break;
                case "doc":
                    var docAtt = new DocumentAttachment { Type = "doc" };
                    docAtt.Document = DeserializePayload<OpenVkNetApi.Models.Docs.Doc>(obj["doc"], serializer);
                    attachment = docAtt;
                    break;
                case "audio":
                    var audioAtt = new AudioAttachment { Type = "audio" };
                    audioAtt.Audio = DeserializePayload<OpenVkNetApi.Models.Audio.Audio>(obj["audio"], serializer);
                    attachment = audioAtt;
                    break;
                case "note":
                    var noteAtt = new NoteAttachment { Type = "note" };
                    noteAtt.Note = DeserializePayload<OpenVkNetApi.Models.Notes.Note>(obj["note"], serializer);
                    attachment = noteAtt;
                    break;
                case "poll":
                    var pollAtt = new PollAttachment { Type = "poll" };
                    pollAtt.Poll = DeserializePayload<OpenVkNetApi.Models.Polls.Poll>(obj["poll"], serializer);
                    attachment = pollAtt;
                    break;
                case "sticker":
                    var stickerAtt = new StickerAttachment { Type = "sticker" };
                    var stickerToken = obj["sticker"];
                    if (stickerToken is JObject stickerObj)
                    {
                        stickerAtt.Sticker = stickerObj.ToObject<OpenVkNetApi.Models.Stickers.Sticker>(serializer);
                    }
                    else if (stickerToken == null || stickerToken.Type == JTokenType.Null)
                    {
                        stickerAtt.Sticker = obj.ToObject<OpenVkNetApi.Models.Stickers.Sticker>(serializer);
                    }
                    else
                    {
                        stickerAtt.Sticker = null;
                    }

                    if (stickerAtt.Sticker != null && stickerAtt.Sticker.EffectiveId == 0)
                    {
                        var rootStickerId = ResponseJson.TryGetInt(obj["sticker_id"]);
                        if (rootStickerId.HasValue && rootStickerId.Value > 0)
                        {
                            stickerAtt.Sticker.StickerId = rootStickerId.Value;
                        }
                    }
                    attachment = stickerAtt;
                    break;
                case "wall":
                    var wallAtt = new WallAttachment { Type = "wall" };
                    wallAtt.Wall = DeserializePayload<OpenVkNetApi.Models.Post>(obj["wall"], serializer);
                    attachment = wallAtt;
                    break;
                case "gift":
                    var giftAtt = new GiftAttachment { Type = "gift" };
                    giftAtt.Gift = DeserializePayload<OpenVkNetApi.Models.Gifts.UserGift>(obj["gift"], serializer);
                    attachment = giftAtt;
                    break;
                default:
                    attachment = new UnknownAttachment { Type = type, Raw = obj };
                    break;
            }

            return attachment;
        }
    }
}
