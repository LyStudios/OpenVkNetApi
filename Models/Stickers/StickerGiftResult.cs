using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Stickers
{
    /// <summary>Result of sending a sticker pack to another user.</summary>
    public class StickerGiftResult
    {
        /// <summary>Success flag returned by OpenVK.</summary>
        [JsonProperty("success")]
        public int Success { get; set; }

        /// <summary>ID of the intended recipient.</summary>
        [JsonProperty("user_id")]
        public long UserId { get; set; }

        /// <summary>Number of votes charged for a successful gift.</summary>
        [JsonProperty("withdraw_votes")]
        public decimal? WithdrawVotes { get; set; }

        /// <summary>ID of the gifted sticker pack, when returned.</summary>
        [JsonProperty("pack_id")]
        public int? PackId { get; set; }

        /// <summary>The reason the gift was declined, when returned.</summary>
        [JsonProperty("error")]
        public string Error { get; set; }
    }
}
