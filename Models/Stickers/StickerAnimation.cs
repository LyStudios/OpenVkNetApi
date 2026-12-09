using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Stickers
{
    /// <summary>
    /// Represents an animation variant (such as Lottie) attached to an animated sticker.
    /// </summary>
    public class StickerAnimation
    {
        /// <summary>
        /// Theme or animation variant type (for example, <c>"light"</c>).
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// URL to the animation payload.
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }
}
