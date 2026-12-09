using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Attachments;
using OpenVkNetApi.Utils;
using System.Collections.Generic;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents a private message returned by the <c>messages.*</c> methods
    /// of the OpenVK API.
    /// </summary>
    public class Message
    {
        /// <summary>
        /// The unique identifier of the message.
        /// </summary>
        [JsonProperty("id")]
        public long Id { get; set; }

        /// <summary>
        /// Global message identifier returned by the IM broker when available.
        /// </summary>
        [JsonProperty("global_id")]
        public long? GlobalId { get; set; }

        /// <summary>
        /// Unique conversation-specific message identifier.
        /// </summary>
        [JsonProperty("conversation_message_id")]
        public long? ConversationMessageId { get; set; }

        /// <summary>
        /// Indicates whether the message has been pinned.
        /// </summary>
        [JsonProperty("is_pinned")]
        public int? IsPinned { get; set; }

        /// <summary>
        /// Indicates whether the message was edited.
        /// </summary>
        [JsonProperty("edited")]
        public bool? Edited { get; set; }

        /// <summary>
        /// Unix timestamp when the message was last edited.
        /// </summary>
        [JsonProperty("edited_at")]
        public long? EditedAt { get; set; }

        /// <summary>
        /// The peer identifier (user ID, chat ID, or community ID)
        /// associated with the message.
        /// </summary>
        [JsonProperty("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// The peer identifier (user ID, chat ID, or community ID)
        /// associated with the message.
        /// </summary>
        [JsonProperty("peer_id")]
        public long? PeerId { get; set; }

        /// <summary>
        /// The identifier of the user or community that sent the message.
        /// </summary>
        [JsonProperty("from_id")]
        public long? FromId { get; set; }

        /// <summary>
        /// The date and time when the message was sent,
        /// represented as a Unix timestamp (seconds since 01.01.1970 UTC).
        /// </summary>
        [JsonProperty("date")]
        public long Date { get; set; }

        /// <summary>
        /// The read state of the message.
        /// A value of <c>1</c> indicates that the message has been read,
        /// and <c>0</c> indicates that it is unread.
        /// </summary>
        [JsonProperty("read_state")]
        public int? ReadState { get; set; }

        /// <summary>
        /// Indicates whether the message is outgoing.
        /// A value of <c>1</c> means the message was sent by the current user,
        /// and <c>0</c> means it is incoming.
        /// </summary>
        [JsonProperty("out")]
        public int? Out { get; set; }

        /// <summary>
        /// The title of the message (used primarily in chat conversations).
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// The message body (legacy field, may duplicate <see cref="Text"/>).
        /// </summary>
        [JsonProperty("body")]
        public string Body { get; set; }

        /// <summary>
        /// The text content of the message.
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// A collection of attachments associated with the message
        /// (photos, videos, documents, audio, etc.).
        /// </summary>
        [JsonProperty("attachments")]
        [JsonConverter(typeof(OpenVkNetApi.Utils.AttachmentJsonConverter))]
        public List<Attachment> Attachments { get; set; }

        /// <summary>
        /// A collection of forwarded messages attached to this message.
        /// </summary>
        [JsonProperty("fwd_messages")]
        public List<Message> ForwardedMessages { get; set; }

        /// <summary>
        /// Indicates whether the message has forwarded messages.
        /// </summary>
        [JsonProperty("has_fwd_messages")]
        public bool? HasForwardMessages { get; set; }

        /// <summary>
        /// The message that this message replies to, if any.
        /// </summary>
        [JsonProperty("reply_message")]
        public Message ReplyMessage { get; set; }

        /// <summary>
        /// Service action payload for system chat events (object in modern API, string in legacy API).
        /// </summary>
        [JsonProperty("action")]
        public JToken Action { get; set; }

        /// <summary>
        /// Typed view of <see cref="Action"/> when the server returned a structured service action object.
        /// </summary>
        [JsonIgnore]
        public MessageAction ActionObject => Action is JObject obj ? ResponseJson.Convert<MessageAction>(obj) : null;

        /// <summary>Formatted service action text emitted by OpenVK (<c>action_text</c>).</summary>
        [JsonProperty("action_text")]
        public string ActionText { get; set; }

        /// <summary>Affected member ID for legacy service actions (<c>action_mid</c>).</summary>
        [JsonProperty("action_mid")]
        public long? ActionMid { get; set; }

        /// <summary>Affected email for legacy service actions (<c>action_email</c>).</summary>
        [JsonProperty("action_email")]
        public string ActionEmail { get; set; }

        /// <summary>
        /// User IDs that have read this message, when returned by the IM broker.
        /// </summary>
        [JsonProperty("read_by")]
        public List<long> ReadBy { get; set; }

        /// <summary>
        /// Indicates whether the message contains emoji.
        /// </summary>
        [JsonProperty("emoji")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool Emoji { get; set; }

        /// <summary>
        /// Indicates whether the message is marked as important.
        /// </summary>
        [JsonProperty("important")]
        public bool Important { get; set; }

        /// <summary>
        /// Indicates whether the message has been deleted.
        /// A value of <c>1</c> means deleted, and <c>0</c> means active.
        /// </summary>
        [JsonProperty("deleted")]
        public int? Deleted { get; set; }

        /// <summary>
        /// Indicates whether the message was deleted by a chat administrator.
        /// </summary>
        [JsonProperty("deleted_by_admin")]
        public int? DeletedByAdmin { get; set; }

        /// <summary>
        /// A unique identifier used to prevent duplicate message sending.
        /// </summary>
        [JsonProperty("random_id")]
        public long? RandomId { get; set; }

        /// <summary>Message version identifier emitted in <c>messages.getConversations</c> and <c>messages.getDiff</c>.</summary>
        [JsonProperty("version")]
        public long? Version { get; set; }

        /// <summary>Legacy message ID alias (<c>mid</c>).</summary>
        [JsonProperty("mid")]
        public long? Mid { get; set; }

        /// <summary>Legacy user ID alias (<c>uid</c>).</summary>
        [JsonProperty("uid")]
        public long? Uid { get; set; }

        /// <summary>Local group chat ID emitted on chat messages.</summary>
        [JsonProperty("chat_id")]
        public long? ChatId { get; set; }

        /// <summary>Active member IDs emitted on legacy chat messages.</summary>
        [JsonProperty("chat_active")]
        public List<long> ChatActive { get; set; }

        /// <summary>Total chat member count emitted on legacy chat messages.</summary>
        [JsonProperty("users_count")]
        public int? UsersCount { get; set; }

        /// <summary>Chat administrator ID emitted on legacy chat messages.</summary>
        [JsonProperty("admin_id")]
        public long? AdminId { get; set; }

        /// <summary>50px chat avatar URL emitted on chat search and legacy message responses.</summary>
        [JsonProperty("photo_50")]
        public string Photo50 { get; set; }

        /// <summary>100px chat avatar URL emitted on chat search and legacy message responses.</summary>
        [JsonProperty("photo_100")]
        public string Photo100 { get; set; }

        /// <summary>200px chat avatar URL emitted on chat search and legacy message responses.</summary>
        [JsonProperty("photo_200")]
        public string Photo200 { get; set; }
    }
}
