using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Stickers
{
    /// <summary>
    /// Represents an image size variant of a sticker.
    /// </summary>
    public class StickerImage
    {
        /// <summary>
        /// Gets or sets the image URL.
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the image width.
        /// </summary>
        [JsonProperty("width")]
        public int Width { get; set; }

        /// <summary>
        /// Gets or sets the image height.
        /// </summary>
        [JsonProperty("height")]
        public int Height { get; set; }

        /// <summary>
        /// Resolves the URL against a base URL if the URL is relative.
        /// </summary>
        /// <param name="instanceBaseUrl">The base URL of the OpenVK instance.</param>
        /// <returns>An absolute URL string, or the raw URL if base URL is not specified.</returns>
        public string GetResolvedUrl(string instanceBaseUrl = null)
        {
            if (string.IsNullOrWhiteSpace(Url))
                return Url;

            var trimmed = Url.Trim();
            if (trimmed.StartsWith("http://", System.StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", System.StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            if (trimmed.StartsWith("//"))
            {
                return "https:" + trimmed;
            }

            if (!string.IsNullOrWhiteSpace(instanceBaseUrl))
            {
                var cleanBase = instanceBaseUrl.Trim().TrimEnd('/');
                if (!trimmed.StartsWith("/"))
                    trimmed = "/" + trimmed;
                return cleanBase + trimmed;
            }

            return trimmed;
        }
    }
}
