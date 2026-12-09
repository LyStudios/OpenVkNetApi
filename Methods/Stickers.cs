using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenVkNetApi.Models;
using OpenVkNetApi.Models.Stickers;
using OpenVkNetApi.Models.Store;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Methods
{
    /// <summary>
    /// Provides methods for working with stickers and sticker packs.
    /// Encapsulates the <c>stickers.*</c> methods of the OpenVK API.
    /// </summary>
    public class Stickers : MethodBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Stickers"/> class.
        /// </summary>
        /// <param name="api">An API instance to make requests with.</param>
        public Stickers(OpenVkApi api) : base(api, "stickers") { }

        /// <summary>
        /// Returns a list of sticker packs available to the user.
        /// </summary>
        /// <param name="userId">The user ID (defaults to current user if 0).</param>
        /// <param name="count">The number of packs to return.</param>
        /// <param name="offset">The offset for pagination.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="Collection{StickerPack}"/> containing sticker packs.</returns>
        public async Task<Collection<StickerPack>> GetAsync(int userId = 0, int count = 50, int offset = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("user_id", userId > 0 ? userId : (int?)null)
                .Add("count", count)
                .Add("offset", offset)
                .ToDictionary();

            return await GetAsync<Collection<StickerPack>>("get", parameters, ct);
        }

        /// <summary>
        /// Returns all available sticker packs from the catalog.
        /// </summary>
        /// <param name="count">The number of packs to return.</param>
        /// <param name="offset">The offset for pagination.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="Collection{StickerPack}"/> containing all sticker packs.</returns>
        [AllowAnonymous]
        public async Task<Collection<StickerPack>> GetAllAsync(int count = 50, int offset = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("count", count)
                .Add("offset", offset)
                .ToDictionary();

            return await GetAsync<Collection<StickerPack>>("getAll", parameters, ct);
        }

        /// <summary>
        /// Returns information about a specific sticker pack and its stickers.
        /// </summary>
        /// <param name="stickerpackId">The sticker pack ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="StickerPack"/> object with stickers.</returns>
        [AllowAnonymous]
        public async Task<StickerPack> GetFromAsync(int stickerpackId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("stickerpack_id", stickerpackId)
                .ToDictionary();

            return await GetAsync<StickerPack>("getFrom", parameters, ct);
        }

        /// <summary>
        /// Purchases or adds a sticker pack to the current user's collection.
        /// </summary>
        /// <param name="stickerpackId">The sticker pack ID to buy.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="StickerBuyResult"/> with purchase status.</returns>
        public async Task<StickerBuyResult> BuyAsync(int stickerpackId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("stickerpack_id", stickerpackId)
                .ToDictionary();

            return await PostAsync<StickerBuyResult>("buy", parameters, ct);
        }

        /// <summary>
        /// Returns store products for stickers.
        /// </summary>
        public async Task<Collection<StoreProduct>> GetProductsAsync(
            string type = "stickers",
            string filters = "",
            bool extended = true,
            int count = 50,
            int offset = 0,
            IEnumerable<int> productIds = null,
            int userId = 0,
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("type", type)
                .Add("filters", filters)
                .Add("extended", extended ? 1 : 0)
                .Add("count", count)
                .Add("offset", offset)
                .Add("product_ids", productIds)
                .Add("user_id", userId > 0 ? userId : (int?)null)
                .ToDictionary();

            return await GetAsync<Collection<StoreProduct>>("getProducts", parameters, ct);
        }

        /// <summary>
        /// Returns available stock items from catalog.
        /// </summary>
        public async Task<Collection<StoreProduct>> GetStockItemsAsync(
            string type = "stickers",
            string section = "",
            bool extended = true,
            int count = 50,
            int offset = 0,
            string merchant = "",
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("type", type)
                .Add("section", section)
                .Add("extended", extended ? 1 : 0)
                .Add("count", count)
                .Add("offset", offset)
                .Add("merchant", merchant)
                .ToDictionary();

            return await GetAsync<Collection<StoreProduct>>("getStockItems", parameters, ct);
        }

        /// <summary>
        /// Returns keyword-to-sticker mappings.
        /// </summary>
        public Task<StickersKeywords> GetStickersKeywordsAsync(
            bool aliases = true,
            bool allProducts = true,
            bool needCollections = false,
            CancellationToken ct = default)
        {
            return GetStickersKeywordsAsync(aliases, allProducts, needCollections, null, null, null, null, null, ct);
        }

        /// <summary>Returns keyword mappings with the sticker data and cache options supplied by the caller.</summary>
        public async Task<StickersKeywords> GetStickersKeywordsAsync(
            bool aliases, bool allProducts, bool needCollections, int? needStickers, string stickersHash,
            string productsHash, int? count, long? userId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("aliases", aliases ? 1 : 0)
                .Add("all_products", allProducts ? 1 : 0)
                .Add("need_collections", needCollections ? 1 : 0)
                .Add("need_stickers", needStickers)
                .Add("stickers_hash", stickersHash)
                .Add("products_hash", productsHash)
                .Add("count", count)
                .Add("user_id", userId)
                .ToDictionary();

            return await GetAsync<StickersKeywords>("getStickersKeywords", parameters, ct);
        }

        /// <summary>
        /// Returns stickers matching specified keywords.
        /// </summary>
        public async Task<List<string>> GetKeywordStickersAsync(
            string words = "",
            bool needStickers = true,
            string aliases = "",
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("words", words)
                .Add("need_stickers", needStickers ? 1 : 0)
                .Add("aliases", aliases)
                .ToDictionary();

            return await GetAsync<List<string>>("getKeywordStickers", parameters, ct);
        }

        /// <summary>Sends a sticker pack to another user.</summary>
        public Task<StickerGiftResult> GiftAsync(int stickerpackId, long userId, string message = null,
            int privacy = 0, CancellationToken ct = default)
        {
            return PostAsync<StickerGiftResult>("gift", new RequestParams()
                .Add("stickerpack_id", stickerpackId).Add("user_id", userId)
                .Add("message", message).Add("privacy", privacy).ToDictionary(), ct);
        }
    }
}
