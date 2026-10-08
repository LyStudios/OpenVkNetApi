using OpenVkNetApi.Models.Stickers;

namespace OpenVkNetApi.Models.Attachments
{
    /// <summary>
    /// Represents a sticker attachment in a message, post, or comment.
    /// </summary>
    public sealed class StickerAttachment : Attachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StickerAttachment"/> class.
        /// </summary>
        public StickerAttachment()
        {
            Type = "sticker";
        }

        /// <summary>
        /// Gets or sets the sticker object.
        /// </summary>
        public Sticker Sticker { get; set; } = null;

        /// <summary>
        /// Gets the sticker ID, or 0 if <see cref="Sticker"/> is null.
        /// </summary>
        public int StickerId => Sticker?.EffectiveId ?? 0;

        /// <summary>
        /// Gets the best image URL for the sticker.
        /// </summary>
        /// <param name="preferredSize">Preferred width or height in pixels (e.g., 128, 256, 512).</param>
        /// <returns>The sticker image URL, or null.</returns>
        public string GetImageUrl(int preferredSize = 256) => Sticker?.GetImageUrl(preferredSize);

        /// <summary>
        /// Gets the resolved absolute image URL for the sticker.
        /// </summary>
        /// <param name="instanceBaseUrl">The OpenVK instance base URL (e.g., "https://openvk.su").</param>
        /// <param name="preferredSize">Preferred width or height in pixels.</param>
        /// <returns>The absolute URL string, or null.</returns>
        public string GetResolvedImageUrl(string instanceBaseUrl = null, int preferredSize = 256) =>
            Sticker?.GetResolvedImageUrl(instanceBaseUrl, preferredSize);
    }
}
