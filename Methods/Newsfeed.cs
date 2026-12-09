using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OpenVkNetApi.Models;
using OpenVkNetApi.Models.Enums;
using OpenVkNetApi.Models.Newsfeed;
using OpenVkNetApi.Models.RequestParameters.Newsfeed;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Methods
{
    /// <summary>
    /// Provides methods for working with the newsfeed.
    /// Encapsulates the <c>newsfeed.*</c> methods of the OpenVK API.
    /// </summary>
    public class Newsfeed : MethodBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Newsfeed"/> class.
        /// </summary>
        /// <param name="api">An API instance to make requests with.</param>
        public Newsfeed(OpenVkApi api) : base(api, "newsfeed") { }

        /// <summary>
        /// Returns the current user's newsfeed.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        public async Task<NewsfeedCollection<Post>> GetAsync(NewsfeedGetParams @params)
        {
            return await GetAsync<NewsfeedCollection<Post>>("get", @params);
        }

        /// <summary>
        /// Returns the global newsfeed.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        public async Task<NewsfeedCollection<Post>> GetGlobalAsync(NewsfeedGetGlobalParams @params)
        {
            if (@params?.Rss == true)
                throw new System.ArgumentException("Use the RSS method to request RSS XML.", nameof(@params));

            return await GetAsync<NewsfeedCollection<Post>>("getGlobal", @params);
        }

        /// <summary>
        /// Returns recommended posts.
        /// Alias of <see cref="GetGlobalAsync"/>.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        public async Task<NewsfeedCollection<Post>> GetRecommendedAsync(NewsfeedGetGlobalParams @params)
        {
            if (@params?.Rss == true)
                throw new System.ArgumentException("Use the RSS method to request RSS XML.", nameof(@params));

            return await GetAsync<NewsfeedCollection<Post>>("getRecommended", @params);
        }

        /// <summary>Returns the global feed as RSS XML.</summary>
        public Task<string> GetGlobalRssAsync(NewsfeedGetGlobalParams parameters = null, CancellationToken ct = default)
        {
            return GetRssAsync("newsfeed.getGlobal", parameters, ct);
        }

        /// <summary>Returns recommended posts as RSS XML.</summary>
        public Task<string> GetRecommendedRssAsync(NewsfeedGetGlobalParams parameters = null, CancellationToken ct = default)
        {
            return GetRssAsync("newsfeed.getRecommended", parameters, ct);
        }

        private Task<string> GetRssAsync(string method, NewsfeedGetGlobalParams parameters, CancellationToken ct)
        {
            var query = RequestParams.FromObject(parameters ?? new NewsfeedGetGlobalParams());
            query["rss"] = "1";
            return _api.CallRssAsync(method, query, ct);
        }

        /// <summary>
        /// Returns a newsfeed filtered by a specific type.
        /// </summary>
        /// <param name="params">Parameters for the request, including the type.</param>
        public async Task<NewsfeedCollection<Post>> GetByTypeAsync(NewsfeedGetByTypeParams @params)
        {
            return await GetAsync<NewsfeedCollection<Post>>("getByType", @params);
        }

        /// <summary>
        /// Returns a list of users and communities banned from the current user's newsfeed.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        public async Task<NewsfeedGetBanned> GetBannedAsync(NewsfeedGetBannedParams @params)
        {
            return await GetAsync<NewsfeedGetBanned>("getBanned", @params);
        }

        /// <summary>
        /// Adds users or communities to the newsfeed ban list.
        /// </summary>
        /// <param name="userIds">A comma-separated list of user IDs.</param>
        /// <param name="groupIds">A comma-separated list of group IDs.</param>
        public async Task<int> AddBanAsync(string userIds = "", string groupIds = "")
        {
            var parameters = new RequestParams()
                .Add("user_ids", userIds)
                .Add("group_ids", groupIds)
                .ToDictionary();

            return await PostAsync<int>("addBan", parameters);
        }

        /// <summary>
        /// Removes users or communities from the newsfeed ban list.
        /// </summary>
        /// <param name="userIds">A comma-separated list of user IDs.</param>
        /// <param name="groupIds">A comma-separated list of group IDs.</param>
        public async Task<int> DeleteBanAsync(string userIds = "", string groupIds = "")
        {
            var parameters = new RequestParams()
                .Add("user_ids", userIds)
                .Add("group_ids", groupIds)
                .ToDictionary();

            return await PostAsync<int>("deleteBan", parameters);
        }

        /// <summary>
        /// Searches for posts by keyword or phrase.
        /// </summary>
        /// <param name="params">Search parameters.</param>
        [AllowAnonymous]
        public async Task<NewsfeedCollection<Post>> SearchAsync(NewsfeedSearchParams @params)
        {
            return await GetAsync<NewsfeedCollection<Post>>("search", @params);
        }

        /// <summary>
        /// Returns comments on posts and photos in the newsfeed.
        /// </summary>
        public async Task<NewsfeedCollection<Post>> GetCommentsAsync(int count = 30, string filters = "post", string reposts = "", int startTime = 0, int endTime = 0, int lastComments = 1, int lastCommentsCount = 1, string startFrom = "", UserFields fields = UserFields.None, int offset = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("count", count)
                .Add("filters", filters)
                .Add("reposts", reposts)
                .Add("start_time", startTime)
                .Add("end_time", endTime)
                .Add("last_comments", lastComments)
                .Add("last_comments_count", lastCommentsCount)
                .Add("start_from", startFrom)
                .Add("fields", fields)
                .Add("offset", offset)
                .ToDictionary();

            return await GetAsync<NewsfeedCollection<Post>>("getComments", parameters, ct);
        }

        /// <summary>
        /// Returns custom newsfeed lists.
        /// </summary>
        public async Task<Collection<string>> GetListsAsync(CancellationToken ct = default)
        {
            return await GetAsync<Collection<string>>("getLists", null, ct);
        }

        /// <summary>Calls the custom list save route. The reference OpenVK implementation returns 1 without saving.</summary>
        public Task<int> SaveListAsync(string title = null, int? listId = null, bool? noReposts = null,
            IEnumerable<long> sourceIds = null, CancellationToken ct = default)
        {
            var parameters = new Dictionary<string, string>();
            if (title != null)
                parameters.Add("title", title);
            if (sourceIds != null)
                parameters.Add("source_ids", string.Join(",", sourceIds.Select(id => id.ToString(CultureInfo.InvariantCulture))));
            if (listId.HasValue)
                parameters.Add("list_id", listId.Value.ToString(CultureInfo.InvariantCulture));
            if (noReposts.HasValue)
                parameters.Add("no_reposts", noReposts.Value ? "1" : "0");

            return PostAsync<int>("saveList", parameters, ct);
        }

        /// <summary>Calls the custom list deletion route. The reference OpenVK implementation returns 1 without deleting.</summary>
        public Task<int> DeleteListAsync(int listId, CancellationToken ct = default)
        {
            return PostAsync<int>("deleteList", new RequestParams().Add("list_id", listId).ToDictionary(), ct);
        }

        /// <summary>Calls the list subscription route. The reference OpenVK implementation returns 1 without changing the subscription.</summary>
        public Task<int> ToggleListSubscriptionAsync(int listId, int? groupId = null, bool add = true, CancellationToken ct = default)
        {
            return PostAsync<int>("toggleListSubscription", new RequestParams()
                .Add("list_id", listId).Add("group_id", groupId).Add("add", add ? 1 : 0).ToDictionary(), ct);
        }

        /// <summary>Returns custom feed lists. The reference OpenVK implementation returns an empty collection.</summary>
        public Task<ExtendedCollection<JObject>> GetCustomListsAsync(bool extended = false, CancellationToken ct = default)
        {
            return GetAsync<ExtendedCollection<JObject>>("getLists",
                new RequestParams().Add("extended", extended ? 1 : 0).ToDictionary(), ct);
        }
    }
}
