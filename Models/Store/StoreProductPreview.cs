using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Store
{
    /// <summary>
    /// Represents a preview image set returned inside <see cref="StoreProduct.Previews"/>.
    /// </summary>
    public class StoreProductPreview
    {
        /// <summary>URL of the 128px preview image.</summary>
        [JsonProperty("photo_128")]
        public string Photo128 { get; set; }

        /// <summary>URL of the 256px preview image.</summary>
        [JsonProperty("photo_256")]
        public string Photo256 { get; set; }

        /// <summary>URL of the 512px preview image.</summary>
        [JsonProperty("photo_512")]
        public string Photo512 { get; set; }
    }
}
