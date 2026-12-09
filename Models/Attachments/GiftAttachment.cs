using OpenVkNetApi.Models.Gifts;

namespace OpenVkNetApi.Models.Attachments
{
    /// <summary>
    /// Represents a sent gift attachment (<c>type = "gift"</c>).
    /// </summary>
    public sealed class GiftAttachment : Attachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GiftAttachment"/> class.
        /// </summary>
        public GiftAttachment()
        {
            Type = "gift";
        }

        /// <summary>
        /// Gets or sets the attached gift payload.
        /// </summary>
        public UserGift Gift { get; set; }
    }
}
