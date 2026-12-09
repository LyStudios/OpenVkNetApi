using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Notifications
{
    /// <summary>
    /// Represents an actor entry inside <see cref="NotificationFeedback.Items"/> (for example, like notifications).
    /// </summary>
    public class NotificationFeedbackItem
    {
        /// <summary>
        /// Identifier of the user or community that triggered the notification.
        /// </summary>
        [JsonProperty("from_id")]
        public long FromId { get; set; }
    }
}
