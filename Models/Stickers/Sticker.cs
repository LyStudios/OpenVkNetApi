using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Stickers
{
    /// <summary>
    /// Represents a sticker item in the OpenVK API.
    /// </summary>
    public class Sticker
    {
        /// <summary>
        /// Gets or sets the sticker ID.
        /// </summary>
        [JsonProperty("sticker_id")]
        public int StickerId { get; set; }

        /// <summary>
        /// Gets or sets an alternate ID field if returned by the API.
        /// </summary>
        [JsonProperty("id")]
        public int? Id { get; set; }

        /// <summary>
        /// Gets the effective sticker ID, checking <see cref="StickerId"/> first, then <see cref="Id"/>.
        /// </summary>
        [JsonIgnore]
        public int EffectiveId => StickerId != 0 ? StickerId : (Id ?? 0);

        /// <summary>
        /// Gets or sets the product (pack) ID.
        /// </summary>
        [JsonProperty("product_id")]
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the list of sticker image variants.
        /// </summary>
        [JsonProperty("images")]
        public List<StickerImage> Images { get; set; }

        /// <summary>
        /// Gets or sets the list of sticker image variants with background.
        /// </summary>
        [JsonProperty("images_with_background")]
        public List<StickerImage> ImagesWithBackground { get; set; }

        /// <summary>
        /// Gets or sets the animation URL for animated stickers.
        /// </summary>
        [JsonProperty("animation_url")]
        public string AnimationUrl { get; set; }

        /// <summary>Emoji keywords associated with this sticker.</summary>
        [JsonProperty("emoji")]
        public string Emoji { get; set; }

        /// <summary>Indicates whether the sticker is animated (for example, Lottie).</summary>
        [JsonProperty("is_animated")]
        public bool? IsAnimated { get; set; }

        /// <summary>Animation variants attached to an animated sticker.</summary>
        [JsonProperty("animations")]
        public List<StickerAnimation> Animations { get; set; }

        /// <summary>
        /// Gets or sets whether the sticker is allowed / available to the user.
        /// </summary>
        [JsonProperty("is_allowed")]
        public bool? IsAllowed { get; set; }

        /// <summary>
        /// Gets or sets the sticker width if provided directly.
        /// </summary>
        [JsonProperty("width")]
        public int? Width { get; set; }

        /// <summary>
        /// Gets or sets the sticker height if provided directly.
        /// </summary>
        [JsonProperty("height")]
        public int? Height { get; set; }

        /// <summary>
        /// Gets or sets a direct URL if returned by the API.
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// URL of the 64px sticker image (legacy VK API field).
        /// </summary>
        [JsonProperty("photo_64")]
        public string Photo64 { get; set; }

        /// <summary>
        /// URL of the 128px sticker image (legacy VK API field).
        /// </summary>
        [JsonProperty("photo_128")]
        public string Photo128 { get; set; }

        /// <summary>
        /// URL of the 256px sticker image (legacy VK API field).
        /// </summary>
        [JsonProperty("photo_256")]
        public string Photo256 { get; set; }

        /// <summary>
        /// URL of the 352px sticker image (legacy VK API field).
        /// </summary>
        [JsonProperty("photo_352")]
        public string Photo352 { get; set; }

        /// <summary>
        /// URL of the 512px sticker image (legacy VK API field).
        /// </summary>
        [JsonProperty("photo_512")]
        public string Photo512 { get; set; }

        /// <summary>
        /// URL of the 352px sticker image with background (legacy VK API field).
        /// </summary>
        [JsonProperty("photo_352_with_background")]
        public string Photo352WithBackground { get; set; }

        /// <summary>
        /// URL of the 512px sticker image with background (legacy VK API field).
        /// </summary>
        [JsonProperty("photo_512_with_background")]
        public string Photo512WithBackground { get; set; }

        /// <summary>
        /// Returns the most suitable image URL for the sticker.
        /// If <see cref="Images"/> is not empty, selects the image closest to or matching the requested size.
        /// Otherwise falls back to legacy photo properties (<see cref="Photo512"/>, <see cref="Photo352"/>, <see cref="Photo256"/>, etc.) or <see cref="Url"/>.
        /// </summary>
        /// <param name="preferredSize">Preferred width or height in pixels (e.g. 128, 256, 512).</param>
        /// <returns>The image URL, or null if no image is available.</returns>
        public string GetImageUrl(int preferredSize = 256)
        {
            if (Images != null && Images.Count > 0)
            {
                StickerImage best = null;
                int minDiff = int.MaxValue;
                foreach (var img in Images)
                {
                    if (string.IsNullOrEmpty(img?.Url)) continue;
                    int size = img.Width > 0 ? img.Width : (img.Height > 0 ? img.Height : preferredSize);
                    int diff = Math.Abs(size - preferredSize);
                    if (diff < minDiff)
                    {
                        minDiff = diff;
                        best = img;
                    }
                }
                if (best != null && !string.IsNullOrEmpty(best.Url))
                    return best.Url;
            }

            if (preferredSize >= 512 && !string.IsNullOrEmpty(Photo512)) return Photo512;
            if (preferredSize >= 352 && !string.IsNullOrEmpty(Photo352)) return Photo352;
            if (preferredSize >= 256 && !string.IsNullOrEmpty(Photo256)) return Photo256;
            if (preferredSize >= 128 && !string.IsNullOrEmpty(Photo128)) return Photo128;
            if (!string.IsNullOrEmpty(Photo64)) return Photo64;
            if (!string.IsNullOrEmpty(Photo256)) return Photo256;
            if (!string.IsNullOrEmpty(Photo512)) return Photo512;
            if (!string.IsNullOrEmpty(Url)) return Url;

            return null;
        }

        /// <summary>
        /// Resolves an image URL against an instance base URL if the URL is relative,
        /// or generates a standard fallback URL if no image properties were returned.
        /// </summary>
        /// <param name="instanceBaseUrl">The base URL of the OpenVK instance (e.g., "https://openvk.su").</param>
        /// <param name="preferredSize">Preferred width or height in pixels.</param>
        /// <returns>An absolute URL string, or null if no image could be resolved.</returns>
        public string GetResolvedImageUrl(string instanceBaseUrl = null, int preferredSize = 256)
        {
            var rawUrl = GetImageUrl(preferredSize);
            if (string.IsNullOrWhiteSpace(rawUrl))
            {
                int id = EffectiveId;
                if (id > 0 && !string.IsNullOrWhiteSpace(instanceBaseUrl))
                {
                    var baseClean = instanceBaseUrl.Trim().TrimEnd('/');
                    return $"{baseClean}/stickers/{id}/{preferredSize}.png";
                }
                return null;
            }

            rawUrl = rawUrl.Trim();
            if (rawUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                rawUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return rawUrl;
            }

            if (rawUrl.StartsWith("//"))
            {
                return "https:" + rawUrl;
            }

            if (!string.IsNullOrWhiteSpace(instanceBaseUrl))
            {
                var baseClean = instanceBaseUrl.Trim().TrimEnd('/');
                if (!rawUrl.StartsWith("/"))
                    rawUrl = "/" + rawUrl;
                return baseClean + rawUrl;
            }

            return rawUrl;
        }
    }
}
