using System.Collections.Generic;
using Newtonsoft.Json;
using OpenVkNetApi.Models.Stickers;

namespace OpenVkNetApi.Models.Store
{
    /// <summary>A native OpenVK sticker suggestion for one or more keywords.</summary>
    public class StickerKeywordGroup
    {
        /// <summary>Keywords and emoji associated with the stickers.</summary>
        [JsonProperty("words")]
        public List<string> Words { get; set; } = new List<string>();

        /// <summary>Available sticker IDs and optional metadata.</summary>
        [JsonProperty("user_stickers")]
        public List<Sticker> UserStickers { get; set; } = new List<Sticker>();

        /// <summary>Promoted stickers associated with the keywords.</summary>
        [JsonProperty("promoted_stickers")]
        public List<Sticker> PromotedStickers { get; set; } = new List<Sticker>();
    }
}
