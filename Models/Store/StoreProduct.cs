using System.Collections.Generic;
using Newtonsoft.Json;
using OpenVkNetApi.Models.Gifts;
using OpenVkNetApi.Models.Stickers;

namespace OpenVkNetApi.Models.Store
{
    /// <summary>
    /// Represents a product (such as a sticker pack) in the OpenVK store catalog.
    /// </summary>
    public class StoreProduct
    {
        /// <summary>
        /// Product ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Type of the product (e.g. "stickers").
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// Product title / name.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// Product name (alias for title).
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Description of the product.
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// Author / creator of the product.
        /// </summary>
        [JsonProperty("author")]
        public string Author { get; set; }

        /// <summary>
        /// 1 if the current user purchased this product, 0 otherwise.
        /// </summary>
        [JsonProperty("purchased")]
        public int Purchased { get; set; }

        /// <summary>
        /// 1 if active, 0 otherwise.
        /// </summary>
        [JsonProperty("active")]
        public int Active { get; set; }

        /// <summary>
        /// Price in coins/votes.
        /// </summary>
        [JsonProperty("price")]
        public int Price { get; set; }

        /// <summary>
        /// Formatted price string (e.g. "Бесплатно" or "10 монет").
        /// </summary>
        [JsonProperty("price_str")]
        public string PriceStr { get; set; }

        /// <summary>
        /// URL to 128px preview.
        /// </summary>
        [JsonProperty("photo_128")]
        public string Photo128 { get; set; }

        /// <summary>
        /// URL to 256px preview.
        /// </summary>
        [JsonProperty("photo_256")]
        public string Photo256 { get; set; }

        /// <summary>
        /// URL to 512px preview.
        /// </summary>
        [JsonProperty("photo_512")]
        public string Photo512 { get; set; }

        /// <summary>
        /// True if the sticker pack contains animated stickers.
        /// </summary>
        [JsonProperty("is_animated")]
        public bool IsAnimated { get; set; }

        /// <summary>
        /// Number of stickers in the pack.
        /// </summary>
        [JsonProperty("stickers_count")]
        public int StickersCount { get; set; }

        /// <summary>
        /// List of sticker IDs in the pack.
        /// </summary>
        [JsonProperty("sticker_ids")]
        public List<int> StickerIds { get; set; } = new List<int>();

        /// <summary>Nested product object when returned by <c>store.getStockItems</c>.</summary>
        [JsonProperty("product")]
        public StoreProduct Product { get; set; }

        /// <summary>Whether the stock item can be purchased (<c>1</c> or <c>0</c>, returned by <c>store.getStockItems</c>).</summary>
        [JsonProperty("can_purchase")]
        public int? CanPurchase { get; set; }

        /// <summary>Whether the stock item is free (<c>1</c> or <c>0</c>, returned by <c>store.getStockItems</c>).</summary>
        [JsonProperty("free")]
        public int? Free { get; set; }

        /// <summary>Whether the stock item is marked as new (<c>1</c> or <c>0</c>, returned by <c>store.getStockItems</c>).</summary>
        [JsonProperty("is_new")]
        public int? IsNew { get; set; }

        /// <summary>Promoted flag returned by <c>store.getProducts</c>.</summary>
        [JsonProperty("promoted")]
        public int Promoted { get; set; }

        /// <summary>Unix timestamp of when the product was purchased.</summary>
        [JsonProperty("purchase_date")]
        public long? PurchaseDate { get; set; }

        /// <summary>URL to 35px icon.</summary>
        [JsonProperty("photo_35")]
        public string Photo35 { get; set; }

        /// <summary>URL to 70px icon.</summary>
        [JsonProperty("photo_70")]
        public string Photo70 { get; set; }

        /// <summary>URL to 140px icon.</summary>
        [JsonProperty("photo_140")]
        public string Photo140 { get; set; }

        /// <summary>URL to 296px icon.</summary>
        [JsonProperty("photo_296")]
        public string Photo296 { get; set; }

        /// <summary>URL to 592px icon.</summary>
        [JsonProperty("photo_592")]
        public string Photo592 { get; set; }

        /// <summary>Base URL for sticker assets in this product.</summary>
        [JsonProperty("base_url")]
        public string BaseUrl { get; set; }

        /// <summary>Indicates whether the product has animation assets.</summary>
        [JsonProperty("has_animation")]
        public bool HasAnimation { get; set; }

        /// <summary>Preview animation URL, if available.</summary>
        [JsonProperty("animation_url")]
        public string AnimationUrl { get; set; }

        /// <summary>Sticker items belonging to the product.</summary>
        [JsonProperty("stickers")]
        public List<Sticker> Stickers { get; set; }

        /// <summary>Preview image variants for the product.</summary>
        [JsonProperty("previews")]
        public List<StoreProductPreview> Previews { get; set; }

        /// <summary>Gift representation associated with this sticker pack product, if any.</summary>
        [JsonProperty("gift")]
        public Gift Gift { get; set; }
    }
}
