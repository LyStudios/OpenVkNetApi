using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models;
using OpenVkNetApi.Models.Enums;
using OpenVkNetApi.Models.RequestParameters.Wall;
using OpenVkNetApi.Models.Wall;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Methods
{
    /// <summary>
    /// Provides methods for working with wall posts.
    /// Encapsulates the <c>wall.*</c> methods of the OpenVK API.
    /// </summary>
    public class Wall : MethodBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Wall"/> class.
        /// </summary>
        /// <param name="api">An API instance to make requests with.</param>
        public Wall(OpenVkApi api) : base(api, "wall") { }

        /// <summary>
        /// Returns a list of posts from a user's or community's wall.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallGet"/> object containing wall posts.</returns>
        public async Task<WallGet> GetAsync(WallGetParams @params, CancellationToken ct = default)
        {
            return await GetAsync<WallGet>("get", @params, ct);
        }

        /// <summary>
        /// Returns a list of wall posts by their IDs.
        /// </summary>
        /// <param name="posts">A comma-separated list of post IDs in the format 'owner_id_post_id'.</param>
        /// <param name="extended">True to return extended information.</param>
        /// <param name="fields">A list of additional profile fields to return.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallGetById"/> object containing the requested posts.</returns>
        [AllowAnonymous]
        public async Task<WallGetById> GetByIdAsync(string posts, bool extended = false, UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("posts", posts)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .ToDictionary();

            return await GetAsync<WallGetById>("getById", parameters, ct);
        }

        /// <summary>
        /// Creates a new post on a wall.
        /// </summary>
        /// <param name="params">Parameters for the post.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallPostId"/> object with the ID of the created post.</returns>
        public async Task<WallPostId> PostAsync(WallPostParams @params, CancellationToken ct = default)
        {
            return await PostAsync<WallPostId>("post", @params, ct);
        }

        /// <summary>
        /// Reposts an object to a user's or community's wall.
        /// </summary>
        /// <param name="params">Parameters for the repost.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallRepost"/> object with the result.</returns>
        public async Task<WallRepost> RepostAsync(WallRepostParams @params, CancellationToken ct = default)
        {
            return await PostAsync<WallRepost>("repost", @params, ct);
        }

        /// <summary>
        /// Returns a list of comments on a wall post.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallGetComments"/> object containing comments.</returns>
        public async Task<WallGetComments> GetCommentsAsync(WallGetCommentsParams @params, CancellationToken ct = default)
        {
            return await GetAsync<WallGetComments>("getComments", @params, ct);
        }

        /// <summary>
        /// Returns a single comment on a wall post.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallGetComment"/> object.</returns>
        public async Task<WallGetComment> GetCommentAsync(WallGetCommentParams @params, CancellationToken ct = default)
        {
            return await GetAsync<WallGetComment>("getComment", @params, ct);
        }

        /// <summary>
        /// Creates a new comment on a wall post.
        /// </summary>
        /// <param name="params">Parameters for the comment creation.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallCreateComment"/> object with the ID of the created comment.</returns>
        public async Task<WallCreateComment> CreateCommentAsync(WallCreateCommentParams @params, CancellationToken ct = default)
        {
            return await PostAsync<WallCreateComment>("createComment", @params, ct);
        }

        /// <summary>
        /// Deletes a comment on a wall post.
        /// </summary>
        /// <param name="commentId">The comment ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public Task<int> DeleteCommentAsync(int commentId, CancellationToken ct = default)
        {
            return DeleteCommentAsync(commentId, null, null, ct);
        }

        /// <summary>Deletes a wall comment using its ID or the legacy ID and owner.</summary>
        public async Task<int> DeleteCommentAsync(int commentId, long? cid, long? ownerId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("comment_id", commentId)
                .Add("cid", cid)
                .Add("owner_id", ownerId)
                .ToDictionary();

            return await PostAsync<int>("deleteComment", parameters, ct);
        }

        /// <summary>
        /// Deletes a wall post.
        /// </summary>
        /// <param name="ownerId">The wall owner's ID.</param>
        /// <param name="postId">The post ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public async Task<int> DeleteAsync(int ownerId, int postId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("post_id", postId)
                .ToDictionary();

            return await PostAsync<int>("delete", parameters, ct);
        }

        /// <summary>
        /// Edits a wall post.
        /// </summary>
        /// <param name="params">Parameters for the edit operation.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallPostId"/> object with the result.</returns>
        public async Task<WallPostId> EditAsync(WallEditParams @params, CancellationToken ct = default)
        {
            return await PostAsync<WallPostId>("edit", @params, ct);
        }

        /// <summary>
        /// Edits a comment on a wall post.
        /// </summary>
        /// <param name="params">Parameters for the edit operation.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public async Task<int> EditCommentAsync(WallEditCommentParams @params, CancellationToken ct = default)
        {
            return await PostAsync<int>("editComment", @params, ct);
        }

        /// <summary>
        /// Checks a link for potential copyright restrictions.
        /// </summary>
        /// <param name="link"> The URL to be checked. </param>
        /// <param name="ct"> A <see cref="CancellationToken"/> that can be used to cancel the request. </param>
        /// <returns> An integer representing the API's result code. Typically returns <c>1</c> if the link passes the check.
        /// </returns>
        public async Task<int> CheckCopyrightLinkAsync(string link, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("link", link)
                .ToDictionary();

            return await GetAsync<int>("checkCopyrightLink", parameters, ct);
        }

        /// <summary>
        /// Pins a post to the top of a wall.
        /// </summary>
        /// <param name="ownerId">The wall owner's ID.</param>
        /// <param name="postId">The post ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public async Task<int> PinAsync(int ownerId, int postId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("post_id", postId)
                .ToDictionary();

            return await PostAsync<int>("pin", parameters, ct);
        }

        /// <summary>
        /// Unpins a post from a wall.
        /// </summary>
        /// <param name="ownerId">The wall owner's ID.</param>
        /// <param name="postId">The post ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public async Task<int> UnpinAsync(int ownerId, int postId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("post_id", postId)
                .ToDictionary();

            return await PostAsync<int>("unpin", parameters, ct);
        }

        /// <summary>
        /// Returns a list of wall posts near the geographical location of the specified post.
        /// OpenVK returns a flat array of <see cref="WallNearbyPost"/> entries, which are populated into <see cref="WallGet.NearbyPosts"/>.
        /// Prefer <see cref="GetNearbyPostsAsync"/> to work directly with the nearby post list.
        /// </summary>
        /// <param name="ownerId">ID of the post owner.</param>
        /// <param name="postId">ID of the post containing geo coordinates.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="WallGet"/> object containing nearby wall posts.</returns>
        public async Task<WallGet> GetNearbyAsync(int ownerId, int postId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("post_id", postId)
                .ToDictionary();

            var result = await GetAsync<JToken>("getNearby", parameters, ct);
            if (result is JArray)
            {
                var nearby = ResponseJson.Convert<List<WallNearbyPost>>(result) ?? new List<WallNearbyPost>();
                return new WallGet
                {
                    Count = nearby.Count,
                    Items = new List<Post>(),
                    NearbyPosts = nearby
                };
            }

            if (result is JObject)
                return ResponseJson.Convert<WallGet>(result);

            return new WallGet
            {
                Items = new List<Post>(),
                NearbyPosts = new List<WallNearbyPost>()
            };
        }

        /// <summary>
        /// Returns a list of wall posts near the geographical location of the specified post.
        /// </summary>
        /// <param name="ownerId">ID of the post owner.</param>
        /// <param name="postId">ID of the post containing geo coordinates.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of <see cref="WallNearbyPost"/> entries.</returns>
        public async Task<List<WallNearbyPost>> GetNearbyPostsAsync(int ownerId, int postId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("post_id", postId)
                .ToDictionary();

            var result = await GetAsync<JToken>("getNearby", parameters, ct);
            if (result is JArray)
                return ResponseJson.Convert<List<WallNearbyPost>>(result) ?? new List<WallNearbyPost>();

            if (result is JObject obj && obj["items"] is JArray items)
                return ResponseJson.Convert<List<WallNearbyPost>>(items) ?? new List<WallNearbyPost>();

            return new List<WallNearbyPost>();
        }

        /// <summary>
        /// Adds a comment on a wall post (alias to <see cref="CreateCommentAsync"/>).
        /// </summary>
        public Task<WallCreateComment> AddCommentAsync(WallCreateCommentParams @params, CancellationToken ct = default)
        {
            return CreateCommentAsync(@params, ct);
        }

        /// <summary>
        /// Returns a list of years for which posts exist on the owner's wall.
        /// </summary>
        /// <param name="ownerId">Target owner ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of years.</returns>
        public async Task<List<int>> GetArchiveYearsAsync(int ownerId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .ToDictionary();

            return await GetAsync<List<int>>("getArchiveYears", parameters, ct);
        }

        /// <summary>
        /// Archives a post on the user's or community's wall.
        /// </summary>
        /// <param name="ownerId">Post owner ID.</param>
        /// <param name="postId">Post ID to archive.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A boolean indicating success.</returns>
        public async Task<bool> ArchiveAsync(int ownerId, int postId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("post_id", postId)
                .ToDictionary();

            var result = await PostAsync<int>("archive", parameters, ct);
            return result == 1;
        }

        /// <summary>
        /// Reveals (unarchives) a post on the user's or community's wall.
        /// </summary>
        /// <param name="ownerId">Post owner ID.</param>
        /// <param name="postId">Post ID to unarchive.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A boolean indicating success.</returns>
        public async Task<bool> RevealAsync(int ownerId, int postId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("post_id", postId)
                .ToDictionary();

            var result = await PostAsync<int>("reveal", parameters, ct);
            return result == 1;
        }

        /// <summary>
        /// Returns subscriptions to wall posts.
        /// </summary>
        /// <param name="offset">Offset for pagination.</param>
        /// <param name="count">Number of posts to return.</param>
        /// <param name="extended">Whether to return extended profiles.</param>
        /// <param name="fields">User and group fields to return.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="Collection{Post}"/> of posts.</returns>
        public async Task<Collection<Post>> GetSubscriptionsAsync(int offset = 0, int count = 20, bool extended = false, UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("offset", offset)
                .Add("count", count)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .ToDictionary();

            return await GetAsync<Collection<Post>>("getSubscriptions", parameters, ct);
        }

        /// <summary>Opens comments on a wall post.</summary>
        public Task<int> OpenCommentsAsync(long ownerId, long postId, CancellationToken ct = default)
        {
            return PostAsync<int>("openComments",
                new RequestParams().Add("owner_id", ownerId).Add("post_id", postId).ToDictionary(), ct);
        }

        /// <summary>Closes comments on a wall post.</summary>
        public Task<int> CloseCommentsAsync(long ownerId, long postId, CancellationToken ct = default)
        {
            return PostAsync<int>("closeComments",
                new RequestParams().Add("owner_id", ownerId).Add("post_id", postId).ToDictionary(), ct);
        }

        /// <summary>Calls the legacy wall.addComment route with its original parameter names.</summary>
        public Task<WallCreateComment> AddCommentAsync(long ownerId, long postId, string text = null,
            string message = null, long replyToCid = 0, long replyToComment = 0, string attachments = null,
            int fromGroup = 0, int stickerId = 0, CancellationToken ct = default)
        {
            return PostAsync<WallCreateComment>("addComment", new RequestParams()
                .Add("owner_id", ownerId).Add("post_id", postId).Add("text", text).Add("message", message)
                .Add("reply_to_cid", replyToCid).Add("reply_to_comment", replyToComment)
                .Add("attachments", attachments).Add("from_group", fromGroup).Add("sticker_id", stickerId)
                .ToDictionary(), ct);
        }
    }
}
