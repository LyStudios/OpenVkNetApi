using OpenVkNetApi.Utils;
using OpenVkNetApi.Models.Enums;

namespace OpenVkNetApi.Models.RequestParameters.Messages
{
    /// <summary>
    /// Parameters for the messages.getLongPollHistory method.
    /// </summary>
    public class MessagesGetLongPollHistoryParams
    {
        /// <summary>
        /// Last event ID (from previous long poll response).
        /// </summary>
        [ApiParameter("ts")]
        public long Ts { get; set; } = -1;

        /// <summary>
        /// The number of characters to return from the message text.
        /// </summary>
        [ApiParameter("preview_length")]
        public int PreviewLength { get; set; } = 0;

        /// <summary>
        /// The maximum number of events to return.
        /// </summary>
        [ApiParameter("events_limit")]
        public int EventsLimit { get; set; } = 1000;

        /// <summary>
        /// The maximum number of messages to return.
        /// </summary>
        [ApiParameter("msgs_limit")]
        public int MsgsLimit { get; set; } = 1000;

        /// <summary>Community ID for messages handled on behalf of a group.</summary>
        [ApiParameter("group_id")]
        public long? GroupId { get; set; }

        /// <summary>Persistent event cursor from the Long Poll server.</summary>
        [ApiParameter("pts")]
        public long? Pts { get; set; }

        /// <summary>Long Poll protocol version.</summary>
        [ApiParameter("lp_version")]
        public int? LongPollVersion { get; set; }

        private string _rawFields;

        /// <summary>Additional user profile fields to return.</summary>
        [ApiIgnore]
        public UserFields UserFields { get; set; }

        /// <summary>Comma-separated fields. An explicitly assigned value takes precedence over the typed fields.</summary>
        [ApiParameter("fields")]
        public string Fields
        {
            get => _rawFields ?? (UserFields == UserFields.None ? null : EnumHelper.GetEnumFlagsDescription(UserFields));
            set => _rawFields = value;
        }

        /// <summary>Includes online status.</summary>
        [ApiParameter("onlines")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool? Onlines { get; set; }
    }
}
