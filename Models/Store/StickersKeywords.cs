using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Stickers;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Store
{
    /// <summary>
    /// Represents stickers keyword mapping for instant sticker suggestions.
    /// </summary>
    public class StickersKeywords
    {
        /// <summary>
        /// Total number of keyword entries.
        /// </summary>
        [JsonProperty("count")]
        public int Count { get; set; }

        /// <summary>
        /// Mapping from keywords/emoji to sticker IDs.
        /// </summary>
        [JsonIgnore]
        public Dictionary<string, List<int>> Dictionary { get; set; } = new Dictionary<string, List<int>>();

        /// <summary>Keyword groups returned by the native OpenVK API.</summary>
        [JsonIgnore]
        public List<StickerKeywordGroup> KeywordGroups { get; private set; }

        /// <summary>Base URL for sticker images.</summary>
        [JsonProperty("base_url")]
        public string BaseUrl { get; set; }

        /// <summary>Cache hash for sticker metadata.</summary>
        [JsonProperty("stickers_hash")]
        public string StickersHash { get; set; }

        /// <summary>Cache hash for available products.</summary>
        [JsonProperty("products_hash")]
        public string ProductsHash { get; set; }

        [JsonProperty("dictionary")]
        private JToken WireDictionary
        {
            get => KeywordGroups != null ? ResponseJson.FromObject(KeywordGroups) :
                Dictionary == null ? null : ResponseJson.FromObject(Dictionary);
            set
            {
                if (!(value is JArray entries))
                {
                    KeywordGroups = null;
                    Dictionary = value == null || value.Type == JTokenType.Null
                        ? null
                        : ResponseJson.Convert<Dictionary<string, List<int>>>(value);
                    return;
                }

                KeywordGroups = ResponseJson.Convert<List<StickerKeywordGroup>>(entries) ?? new List<StickerKeywordGroup>();
                Dictionary = new Dictionary<string, List<int>>();
                foreach (var entry in KeywordGroups)
                {
                    if (entry == null)
                        continue;

                    var ids = new List<int>();
                    if (entry.UserStickers != null)
                    {
                        foreach (var sticker in entry.UserStickers)
                        {
                            if (sticker != null)
                                ids.Add(sticker.EffectiveId);
                        }
                    }

                    if (entry.Words != null)
                    {
                        foreach (var word in entry.Words)
                        {
                            if (word != null)
                                Dictionary[word] = new List<int>(ids);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Stickers metadata if requested.
        /// </summary>
        [JsonProperty("stickers")]
        public List<Sticker> Stickers { get; set; } = new List<Sticker>();
    }
}
