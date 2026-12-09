using System.Collections.Generic;
using Newtonsoft.Json;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Stickers
{
    /// <summary>
    /// Represents a sticker pack in the OpenVK API.
    /// </summary>
    public class StickerPack
    {
        /// <summary>
        /// Gets or sets the sticker pack ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the sticker pack title/name.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the sticker pack name (alias for Title).
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the author of the sticker pack.
        /// </summary>
        [JsonProperty("author")]
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the description of the sticker pack.
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the price of the sticker pack in votes/coins.
        /// </summary>
        [JsonProperty("price")]
        public int Price { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the sticker pack is purchased by the current user.
        /// </summary>
        [JsonProperty("purchased")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool Purchased { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the sticker pack is active.
        /// </summary>
        [JsonProperty("active")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool Active { get; set; }

        /// <summary>URL-friendly slug of the sticker pack.</summary>
        [JsonProperty("slug")]
        public string Slug { get; set; }

        /// <summary>Unix timestamp when a limited-time sticker pack stops being sold (or <c>0</c>).</summary>
        [JsonProperty("end_time")]
        public long? EndTime { get; set; }

        /// <summary>
        /// Gets or sets the 35px icon URL.
        /// </summary>
        [JsonProperty("photo_35")]
        public string Photo35 { get; set; }

        /// <summary>
        /// Gets or sets the 70px icon URL.
        /// </summary>
        [JsonProperty("photo_70")]
        public string Photo70 { get; set; }

        /// <summary>128px preview icon URL.</summary>
        [JsonProperty("photo_128")]
        public string Photo128 { get; set; }

        /// <summary>
        /// Gets or sets the 140px icon URL.
        /// </summary>
        [JsonProperty("photo_140")]
        public string Photo140 { get; set; }

        /// <summary>256px preview icon URL.</summary>
        [JsonProperty("photo_256")]
        public string Photo256 { get; set; }

        /// <summary>
        /// Gets or sets the 296px icon URL.
        /// </summary>
        [JsonProperty("photo_296")]
        public string Photo296 { get; set; }

        /// <summary>
        /// Gets or sets the 512px icon URL.
        /// </summary>
        [JsonProperty("photo_512")]
        public string Photo512 { get; set; }

        /// <summary>Indicates whether the pack contains animated stickers.</summary>
        [JsonProperty("is_animated")]
        public bool? IsAnimated { get; set; }

        /// <summary>Preview animation URL for animated sticker packs, if any.</summary>
        [JsonProperty("animation_url")]
        public string AnimationUrl { get; set; }

        /// <summary>Total number of stickers in the pack.</summary>
        [JsonProperty("stickers_count")]
        public int? StickersCount { get; set; }

        /// <summary>List of sticker IDs belonging to the pack.</summary>
        [JsonProperty("sticker_ids")]
        public List<int> StickerIds { get; set; }

        /// <summary>
        /// Gets or sets the list of stickers in this pack.
        /// </summary>
        [JsonProperty("stickers")]
        public List<Sticker> Stickers { get; set; }
    }
}
