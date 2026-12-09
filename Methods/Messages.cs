using Newtonsoft.Json.Linq;
using OpenVkNetApi.Builders;
using OpenVkNetApi.Models;
using OpenVkNetApi.Models.Enums;
using OpenVkNetApi.Models.Groups;
using OpenVkNetApi.Models.Messages;
using OpenVkNetApi.Models.Photos;
using OpenVkNetApi.Models.RequestParameters.Messages;
using OpenVkNetApi.Models.Users;
using OpenVkNetApi.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OpenVkNetApi.Methods
{
    /// <summary>
    /// Provides methods for working with private messages.
    /// Encapsulates the <c>messages.*</c> methods of the OpenVK API.
    /// </summary>
    public class Messages : MethodBase
    {
        private readonly Photos _photosApi;
        /// <summary>
        /// Initializes a new instance of the <see cref="Messages"/> class.
        /// </summary>
        /// <param name="api">An API instance to make requests with.</param>
        public Messages(OpenVkApi api) : base(api, "messages")
        {
            _photosApi = api.Photos;
        }

        /// <summary>
        /// Creates a new <see cref="MessageBuilder"/> instance for fluent message construction.
        /// </summary>
        /// <returns>A new <see cref="MessageBuilder"/>.</returns>
        public MessageBuilder CreateBuilder()
        {
            return new MessageBuilder(this, _photosApi);
        }

        /// <summary>
        /// Returns a list of messages by their IDs.
        /// </summary>
        /// <param name="messageIds">A comma-separated list of message IDs.</param>
        /// <param name="previewLength">The number of characters to return from the message text.</param>
        /// <param name="extended">True to return extended information.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="Collection{Message}"/> of message objects.</returns>
        public Task<Collection<Message>> GetByIdAsync(string messageIds, int previewLength = 0, bool extended = false, CancellationToken ct = default)
        {
            return GetByIdAsync(messageIds, previewLength, extended, null, ct);
        }

        /// <summary>Returns messages with the requested profile fields.</summary>
        public async Task<Collection<Message>> GetByIdAsync(string messageIds, int previewLength, bool extended, string fields, CancellationToken ct = default)
        {
            return await GetAsync<Collection<Message>>("getById",
                BuildGetByIdParameters(messageIds, previewLength, extended).Add("fields", fields).ToDictionary(), ct);
        }

        /// <summary>Returns messages and related profiles with the requested user fields.</summary>
        /// <param name="messageIds">A comma-separated list of message IDs.</param>
        /// <param name="fields">Additional fields for the related user profiles.</param>
        /// <param name="previewLength">Maximum message preview length.</param>
        /// <param name="ct">A cancellation token for the request.</param>
        public Task<ExtendedCollection<Message>> GetByIdWithFieldsAsync(string messageIds, UserFields fields = UserFields.None,
            int previewLength = 0, CancellationToken ct = default)
        {
            return GetAsync<ExtendedCollection<Message>>("getById",
                BuildGetByIdParameters(messageIds, previewLength, true).Add("fields", fields).ToDictionary(), ct);
        }

        private static RequestParams BuildGetByIdParameters(string messageIds, int previewLength, bool extended)
        {
            return new RequestParams()
                .Add("message_ids", messageIds)
                .Add("preview_length", previewLength)
                .Add("extended", extended ? 1 : 0);
        }

        /// <summary>
        /// Returns a list of messages by their IDs.
        /// </summary>
        /// <param name="messageIds">A collection of message IDs.</param>
        /// <param name="previewLength">The number of characters to return from the message text.</param>
        /// <param name="extended">True to return extended information.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="Collection{Message}"/> of message objects.</returns>
        public async Task<Collection<Message>> GetByIdAsync(IEnumerable<long> messageIds, int previewLength = 0, bool extended = false, CancellationToken ct = default)
        {
            return await GetByIdAsync(FormatIds(messageIds), previewLength, extended, ct);
        }

        private static string FormatIds(IEnumerable<long> ids)
        {
            if (ids == null)
                return string.Empty;

            return string.Join(",", ids.Select(id => id.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        }

        /// <summary>
        /// Sends a message.
        /// </summary>
        /// <param name="params">Parameters for the message.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The ID of the sent message, or an array of IDs if multiple recipients were specified.</returns>
        public async Task<List<long>> SendAsync(MessagesSendParams @params, CancellationToken ct = default)
        {
            var result = await PostAsync<JToken>("send", @params, ct);

            if (result is JArray array)
            {
                var ids = new List<long>(array.Count);
                foreach (var item in array)
                {
                    if (item is JObject peerOutcome)
                    {
                        var messageId = ResponseJson.TryGetLong(peerOutcome["message_id"]);
                        if (messageId.HasValue)
                            ids.Add(messageId.Value);
                    }
                    else
                    {
                        var messageId = ResponseJson.TryGetLong(item);
                        if (messageId.HasValue)
                            ids.Add(messageId.Value);
                    }
                }
                return ids;
            }

            return new List<long> { ResponseJson.Convert<long>(result) };
        }

        /// <summary>
        /// Sends a message to up to 25 peers and returns the result or error for each recipient.
        /// </summary>
        /// <param name="peerIds">The recipient peer IDs.</param>
        /// <param name="parameters">The message and its options. The peer IDs determine the recipients.</param>
        /// <param name="ct">A cancellation token for the request.</param>
        public Task<List<MessageSendPeerResult>> SendToPeersAsync(IEnumerable<long> peerIds, MessagesSendParams parameters,
            CancellationToken ct = default)
        {
            if (peerIds == null)
                throw new ArgumentNullException(nameof(peerIds));
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            var recipients = peerIds.Take(26).ToList();
            if (recipients.Count == 0 || recipients.Count > 25 || recipients.Contains(0))
                throw new ArgumentException("Specify between 1 and 25 nonzero peer IDs.", nameof(peerIds));

            var requestParameters = RequestParams.FromObject(parameters);
            requestParameters.Remove("peer_id");
            requestParameters.Remove("user_id");
            requestParameters.Remove("chat_id");
            requestParameters.Remove("domain");
            requestParameters["peer_ids"] = FormatIds(recipients);
            return PostAsync<List<MessageSendPeerResult>>("send", requestParameters, ct);
        }

        /// <summary>
        /// Deletes one or more messages.
        /// </summary>
        /// <param name="messageIds">A comma-separated list of message IDs to delete.</param>
        /// <param name="spam">True to mark the messages as spam.</param>
        /// <param name="deleteForAll">True to delete the messages for all recipients.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <c>Dictionary&lt;string, int&gt;</c> object with the results of the deletion.</returns>
        public Task<Dictionary<string, int>> DeleteAsync(string messageIds, bool spam = false, bool deleteForAll = false, CancellationToken ct = default)
        {
            return DeleteAsync(messageIds, spam, deleteForAll, null, null, null, null, null, ct);
        }

        /// <summary>Deletes messages in the specified conversation or community.</summary>
        public async Task<Dictionary<string, int>> DeleteAsync(
            string messageIds, bool spam, bool deleteForAll, long? peerId, long? chatId, long? groupId,
            string domain, long? userId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("message_ids", messageIds)
                .Add("spam", spam ? 1 : 0)
                .Add("delete_for_all", deleteForAll ? 1 : 0)
                .Add("peer_id", peerId)
                .Add("chat_id", chatId)
                .Add("group_id", groupId)
                .Add("domain", domain)
                .Add("user_id", userId)
                .ToDictionary();
            return await PostAsync<Dictionary<string, int>>("delete", parameters, ct);
        }

        /// <summary>
        /// Deletes one or more messages.
        /// </summary>
        /// <param name="messageIds">A collection of message IDs to delete.</param>
        /// <param name="spam">True to mark the messages as spam.</param>
        /// <param name="deleteForAll">True to delete the messages for all recipients.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <c>Dictionary&lt;string, int&gt;</c> object with the results of the deletion.</returns>
        public async Task<Dictionary<string, int>> DeleteAsync(IEnumerable<long> messageIds, bool spam = false, bool deleteForAll = false, CancellationToken ct = default)
        {
            return await DeleteAsync(FormatIds(messageIds), spam, deleteForAll, ct);
        }

        /// <summary>
        /// Restores a deleted message.
        /// </summary>
        /// <param name="messageId">The ID of the message to restore.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public Task<int> RestoreAsync(long messageId, CancellationToken ct = default)
        {
            return RestoreAsync(messageId, null, null, null, null, ct);
        }

        /// <summary>Restores a message in the specified conversation or community.</summary>
        public async Task<int> RestoreAsync(long messageId, long? peerId, long? groupId, string domain, long? userId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("message_id", messageId)
                .Add("peer_id", peerId)
                .Add("group_id", groupId)
                .Add("domain", domain)
                .Add("user_id", userId)
                .ToDictionary();

            return await PostAsync<int>("restore", parameters, ct);
        }

        /// <summary>
        /// Returns a list of the current user's conversations.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="ExtendedCollection{ConversationAndMessage}"/> object containing conversations.</returns>
        public async Task<ExtendedCollection<ConversationAndMessage>> GetConversationsAsync(MessagesGetConversationsParams @params, CancellationToken ct = default)
        {
            return await GetAsync<ExtendedCollection<ConversationAndMessage>>("getConversations", @params, ct);
        }

        /// <summary>
        /// Returns information about conversations by their IDs.
        /// </summary>
        /// <param name="peerIds">A comma-separated list of peer IDs.</param>
        /// <param name="extended">True to return extended information.</param>
        /// <param name="fields">A list of additional profile fields to return.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{Conversation}"/> containing conversations.</returns>
        public Task<ExtendedCollection<Conversation>> GetConversationsByIdAsync(string peerIds, bool extended = false, UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            return GetConversationsByIdAsync(peerIds, extended, fields, null, ct);
        }

        /// <summary>Returns the requested conversations in the context of a community.</summary>
        public async Task<ExtendedCollection<Conversation>> GetConversationsByIdAsync(string peerIds, bool extended, UserFields fields, long? groupId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_ids", peerIds)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<Conversation>>("getConversationsById", parameters, ct);
        }

        /// <summary>
        /// Returns information about conversations by their IDs.
        /// </summary>
        /// <param name="peerIds">A collection of peer IDs.</param>
        /// <param name="extended">True to return extended information.</param>
        /// <param name="fields">A list of additional profile fields to return.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{Conversation}"/> containing conversations.</returns>
        public async Task<ExtendedCollection<Conversation>> GetConversationsByIdAsync(IEnumerable<long> peerIds, bool extended = false, UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            return await GetConversationsByIdAsync(FormatIds(peerIds), extended, fields, ct);
        }

        /// <summary>
        /// Returns a list of messages from a conversation's history.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="ExtendedCollection{Message}"/> object containing messages.</returns>
        public async Task<ExtendedCollection<Message>> GetHistoryAsync(MessagesGetHistoryParams @params, CancellationToken ct = default)
        {
            return await GetAsync<ExtendedCollection<Message>>("getHistory", @params, ct);
        }

        /// <summary>
        /// Returns updates to a user's conversations using the long polling mechanism.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="LongPollHistory"/> object with updates.</returns>
        public async Task<LongPollHistory> GetLongPollHistoryAsync(MessagesGetLongPollHistoryParams @params, CancellationToken ct = default)
        {
            return await GetAsync<LongPollHistory>("getLongPollHistory", @params, ct);
        }

        /// <summary>
        /// Returns the server and credentials for the long poll connection.
        /// </summary>
        /// <param name="needPts">True to return the 'pts' field.</param>
        /// <param name="lpVersion">The long poll version.</param>
        /// <param name="groupId">The group ID (if for a community).</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="LongPollServerInfo"/> object with connection data.</returns>
        public Task<LongPollServerInfo> GetLongPollServerAsync(int needPts = 1, int lpVersion = 3, long? groupId = null, CancellationToken ct = default)
        {
            return GetLongPollServerAsync(needPts, lpVersion, groupId, null, ct);
        }

        /// <summary>Returns Long Poll connection information with the requested SSL flag.</summary>
        public async Task<LongPollServerInfo> GetLongPollServerAsync(int needPts, int lpVersion, long? groupId, int? useSsl, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("need_pts", needPts)
                .Add("lp_version", lpVersion)
                .Add("group_id", groupId)
                .Add("use_ssl", useSsl)
                .ToDictionary();

            return await PostAsync<LongPollServerInfo>("getLongPollServer", parameters, ct);
        }

        /// <summary>
        /// Edits a message.
        /// </summary>
        /// <param name="params">Parameters for the edit operation.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public async Task<int> EditAsync(MessagesEditParams @params, CancellationToken ct = default)
        {
            return await PostAsync<int>("edit", @params, ct);
        }

        /// <summary>
        /// Sends activity status (e.g., typing) to a conversation peer.
        /// </summary>
        /// <param name="userId">The ID of the user (deprecated/alias for peerId).</param>
        /// <param name="type">The type of activity (currently only "typing" is supported).</param>
        /// <param name="peerId">The ID of the peer conversation.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public Task<int> SetActivityAsync(long userId = 0, string type = "typing", long peerId = 0, CancellationToken ct = default)
        {
            return SetActivityAsync(userId, type, peerId, null, ct);
        }

        /// <summary>Sets typing activity in the context of a community.</summary>
        public async Task<int> SetActivityAsync(long userId, string type, long peerId, long? groupId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("user_id", userId != 0 ? userId : (long?)null)
                .Add("type", type)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("group_id", groupId)
                .ToDictionary();

            return await PostAsync<int>("setActivity", parameters, ct);
        }

        /// <summary>
        /// Creates a new group chat.
        /// </summary>
        /// <param name="title">The title of the chat.</param>
        /// <param name="userIds">A list of user IDs to include in the chat.</param>
        /// <param name="groupId">The group ID (if called on behalf of a community).</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The ID of the created chat.</returns>
        public async Task<long> CreateChatAsync(string title, IEnumerable<long> userIds = null, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("title", title)
                .Add("user_ids", userIds)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<long>("createChat", parameters, ct);
        }

        /// <summary>
        /// Returns information about a group chat by its ID.
        /// </summary>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="extended">True to return extended information.</param>
        /// <param name="fields">A list of additional profile fields to return.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="Chat"/> object.</returns>
        public Task<Chat> GetChatAsync(long chatId, bool extended = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            return GetChatAsync(chatId, extended, fields, groupId, null, ct);
        }

        /// <summary>Returns chat information with the requested grammatical case for names.</summary>
        public async Task<Chat> GetChatAsync(long chatId, bool extended, UserFields fields, long groupId, string nameCase, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("name_case", nameCase)
                .ToDictionary();

            return await GetAsync<Chat>("getChat", parameters, ct);
        }

        /// <summary>
        /// Returns information about multiple group chats by their IDs.
        /// </summary>
        /// <param name="chatIds">A collection of chat IDs.</param>
        /// <param name="extended">True to return extended information.</param>
        /// <param name="fields">A list of additional profile fields to return.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of <see cref="Chat"/> objects.</returns>
        public async Task<List<Chat>> GetChatAsync(IEnumerable<long> chatIds, bool extended = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_ids", chatIds)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await GetAsync<List<Chat>>("getChat", parameters, ct);
        }

        /// <summary>
        /// Returns a list of users participating in a chat.
        /// </summary>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="fields">Profile fields to return.</param>
        /// <param name="nameCase">Grammatical case for user names.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of <see cref="User"/> objects.</returns>
        public async Task<List<User>> GetChatUsersAsync(long chatId, UserFields fields = UserFields.None, string nameCase = "nom", long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId)
                .Add("fields", fields)
                .Add("name_case", nameCase)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            var result = await GetAsync<JToken>("getChatUsers", parameters, ct);
            if (result is JArray array)
                ResponseJson.NormalizeEntityIdArray(array);

            return ResponseJson.Convert<List<User>>(result);
        }

        /// <summary>
        /// Adds a new user to a chat.
        /// </summary>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="userId">The ID of the user to add.</param>
        /// <param name="peerId">The peer ID (optional alternative).</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> AddChatUserAsync(long chatId, long userId, long peerId = 0, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .Add("user_id", userId)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<int>("addChatUser", parameters, ct);
        }

        /// <summary>
        /// Removes a user from a chat.
        /// </summary>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="userId">The ID of the user to remove.</param>
        /// <param name="peerId">The peer ID (optional alternative).</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> RemoveChatUserAsync(long chatId, long userId, long peerId = 0, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .Add("user_id", userId)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<int>("removeChatUser", parameters, ct);
        }

        /// <summary>
        /// Edits the title of a group chat.
        /// </summary>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="title">The new title of the chat.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> EditChatAsync(long chatId, string title, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId)
                .Add("title", title)
                .ToDictionary();

            return await PostAsync<int>("editChat", parameters, ct);
        }

        /// <summary>
        /// Sets a new photo for a chat.
        /// </summary>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="file">The uploaded file parameter returned by the upload server.</param>
        /// <param name="hash">The upload hash parameter.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="ChatPhotoResult"/> with updated chat data.</returns>
        public async Task<ChatPhotoResult> SetChatPhotoAsync(long chatId, string file, string hash, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId)
                .Add("file", file)
                .Add("hash", hash)
                .ToDictionary();

            return await PostAsync<ChatPhotoResult>("setChatPhoto", parameters, ct);
        }

        /// <summary>
        /// Deletes the photo of a chat.
        /// </summary>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="ChatPhotoResult"/> with updated chat data.</returns>
        public async Task<ChatPhotoResult> DeleteChatPhotoAsync(long chatId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId)
                .ToDictionary();

            return await PostAsync<ChatPhotoResult>("deleteChatPhoto", parameters, ct);
        }

        /// <summary>
        /// Generates or returns an invite link to join a group chat.
        /// </summary>
        /// <param name="peerId">The peer ID of the chat (> 2000000000).</param>
        /// <param name="chatId">The chat ID (if peerId not provided).</param>
        /// <param name="reset">True to generate a new invite link and invalidate the previous one.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The invite link URL string.</returns>
        public Task<string> GetInviteLinkAsync(long peerId = 0, long chatId = 0, bool reset = false, long groupId = 0, CancellationToken ct = default)
        {
            return GetInviteLinkAsync(peerId, chatId, reset, groupId, null, null, ct);
        }

        /// <summary>Returns a chat invitation link with history or topic options.</summary>
        public async Task<string> GetInviteLinkAsync(
            long peerId, long chatId, bool reset, long groupId, int? canSeeHistory, int? forTopic,
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .Add("reset", reset ? 1 : 0)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("can_see_history", canSeeHistory)
                .Add("for_topic", forTopic)
                .ToDictionary();

            var res = await GetAsync<JObject>("getInviteLink", parameters, ct);
            return res?["link"]?.ToString();
        }

        /// <summary>
        /// Returns preview information for a chat using an invite link.
        /// </summary>
        /// <param name="link">The invite link URL or code.</param>
        /// <param name="fields">Profile fields to return for chat members.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="ChatPreviewDetails"/> containing chat preview data.</returns>
        [AllowAnonymous]
        public Task<ChatPreviewDetails> GetChatPreviewAsync(string link, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            return GetChatPreviewAsync(link, fields, groupId, null, ct);
        }

        /// <summary>Previews a chat invitation with the supplied action.</summary>
        public async Task<ChatPreviewDetails> GetChatPreviewAsync(string link, UserFields fields, long groupId, string act, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("link", link)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("act", act)
                .ToDictionary();

            return await GetAsync<ChatPreviewDetails>("getChatPreview", parameters, ct);
        }

        /// <summary>
        /// Joins a chat using an invite link.
        /// </summary>
        /// <param name="link">The invite link URL or code.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The ID of the joined chat.</returns>
        public Task<long> JoinChatByInviteLinkAsync(string link, long groupId = 0, CancellationToken ct = default)
        {
            return JoinChatByInviteLinkAsync(link, groupId, null, ct);
        }

        /// <summary>Joins a chat by invitation with the supplied action.</summary>
        public async Task<long> JoinChatByInviteLinkAsync(string link, long groupId, string act, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("link", link)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("act", act)
                .ToDictionary();

            var res = await PostAsync<JObject>("joinChatByInviteLink", parameters, ct);
            return ResponseJson.TryGetLong(res?["chat_id"]) ?? 0;
        }

        /// <summary>
        /// Joins a chat linked to a board topic.
        /// </summary>
        /// <param name="groupId">The community ID.</param>
        /// <param name="topicId">The discussion topic ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The ID of the joined chat.</returns>
        public async Task<long> JoinChatByTopicAsync(long groupId, long topicId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId)
                .Add("topic_id", topicId)
                .ToDictionary();

            var res = await PostAsync<JToken>("joinChatByTopic", parameters, ct);
            if (res is JObject obj)
            {
                var chatId = ResponseJson.TryGetLong(obj["chat_id"]);
                if (chatId.HasValue)
                    return chatId.Value;
            }

            return ResponseJson.TryGetLong(res) ?? 1;
        }

        /// <summary>
        /// Appoints a chat member as a moderator (admin).
        /// </summary>
        /// <param name="userId">The ID of the user to appoint.</param>
        /// <param name="peerId">The peer ID of the chat.</param>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> SetChatModeratorAsync(long userId, long peerId = 0, long chatId = 0, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("user_id", userId)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<int>("setChatModerator", parameters, ct);
        }

        /// <summary>
        /// Dismisses a moderator back to a regular chat member.
        /// </summary>
        /// <param name="userId">The ID of the user to dismiss.</param>
        /// <param name="peerId">The peer ID of the chat.</param>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> RemoveChatModeratorAsync(long userId, long peerId = 0, long chatId = 0, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("user_id", userId)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<int>("removeChatModerator", parameters, ct);
        }

        /// <summary>
        /// Returns the list of moderators and the owner of a group chat.
        /// </summary>
        /// <param name="peerId">The peer ID of the chat.</param>
        /// <param name="chatId">The chat ID.</param>
        /// <param name="extended">True to return extended profile information.</param>
        /// <param name="fields">Profile fields to return for moderators.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="ChatModerators"/> object.</returns>
        public async Task<ChatModerators> GetChatModeratorsAsync(long peerId = 0, long chatId = 0, bool extended = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await GetAsync<ChatModerators>("getChatModerators", parameters, ct);
        }

        /// <summary>
        /// Pins a message in a conversation.
        /// </summary>
        /// <param name="peerId">The peer ID of the conversation.</param>
        /// <param name="messageId">The message ID.</param>
        /// <param name="conversationMessageId">The conversation-specific message ID (cmid).</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The pinned <see cref="Message"/> object.</returns>
        public Task<Message> PinAsync(long peerId, long messageId = 0, long conversationMessageId = 0, CancellationToken ct = default)
        {
            return PinAsync(peerId, messageId, conversationMessageId, null, null, null, null, ct);
        }

        /// <summary>Pins a message with additional conversation and community selectors.</summary>
        public async Task<Message> PinAsync(
            long peerId, long messageId, long conversationMessageId, long? cmid, string domain, long? userId,
            long? groupId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("message_id", messageId != 0 ? messageId : (long?)null)
                .Add("conversation_message_id", conversationMessageId != 0 ? conversationMessageId : (long?)null)
                .Add("cmid", cmid)
                .Add("domain", domain)
                .Add("user_id", userId)
                .Add("group_id", groupId)
                .ToDictionary();

            return await PostAsync<Message>("pin", parameters, ct);
        }

        /// <summary>
        /// Unpins the currently pinned message in a conversation.
        /// </summary>
        /// <param name="peerId">The peer ID of the conversation.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public Task<int> UnpinAsync(long peerId, CancellationToken ct = default)
        {
            return UnpinAsync(peerId, null, null, null, ct);
        }

        /// <summary>Unpins a message with additional conversation and community selectors.</summary>
        public async Task<int> UnpinAsync(long peerId, string domain, long? userId, long? groupId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("domain", domain)
                .Add("user_id", userId)
                .Add("group_id", groupId)
                .ToDictionary();

            return await PostAsync<int>("unpin", parameters, ct);
        }

        /// <summary>
        /// Marks messages as read.
        /// </summary>
        /// <param name="messageIds">A list of message IDs to mark as read.</param>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="startMessageId">The message ID from which to mark read.</param>
        /// <param name="markConversationAsRead">True to mark the entire conversation as read.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public Task<int> MarkAsReadAsync(IEnumerable<long> messageIds = null, long peerId = 0, long startMessageId = 0, bool markConversationAsRead = false, long groupId = 0, CancellationToken ct = default)
        {
            return MarkAsReadAsync(messageIds, peerId, startMessageId, markConversationAsRead, groupId, null, null, null, ct);
        }

        /// <summary>Marks messages as read for a conversation selected by user, chat or domain.</summary>
        public async Task<int> MarkAsReadAsync(
            IEnumerable<long> messageIds, long peerId, long startMessageId, bool markConversationAsRead,
            long groupId, long? userId, long? chatId, string domain, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("message_ids", messageIds)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("start_message_id", startMessageId != 0 ? startMessageId : (long?)null)
                .Add("mark_conversation_as_read", markConversationAsRead ? 1 : 0)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("user_id", userId)
                .Add("chat_id", chatId)
                .Add("domain", domain)
                .ToDictionary();

            return await PostAsync<int>("markAsRead", parameters, ct);
        }

        /// <summary>
        /// Marks or unmarks messages as important (starred).
        /// </summary>
        /// <param name="messageIds">A list of message IDs.</param>
        /// <param name="important">True to mark as important, false to unmark.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of message IDs that were marked.</returns>
        public Task<List<long>> MarkAsImportantAsync(IEnumerable<long> messageIds, bool important = true, CancellationToken ct = default)
        {
            return MarkAsImportantAsync(messageIds, important, null, null, null, null, null, null, null, ct);
        }

        /// <summary>Marks messages selected by global or conversation-local IDs as important.</summary>
        public async Task<List<long>> MarkAsImportantAsync(
            IEnumerable<long> messageIds, bool important, string cmids, string conversationMessageIds, long? peerId,
            long? groupId, long? userId, long? chatId, string domain, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("message_ids", messageIds)
                .Add("important", important ? 1 : 0)
                .Add("cmids", cmids)
                .Add("conversation_message_ids", conversationMessageIds)
                .Add("peer_id", peerId)
                .Add("group_id", groupId)
                .Add("user_id", userId)
                .Add("chat_id", chatId)
                .Add("domain", domain)
                .ToDictionary();

            return await PostAsync<List<long>>("markAsImportant", parameters, ct);
        }

        /// <summary>
        /// Returns a list of the current user's important messages.
        /// </summary>
        /// <param name="count">The number of messages to return.</param>
        /// <param name="offset">Offset for pagination.</param>
        /// <param name="startMessageId">Start message ID.</param>
        /// <param name="previewLength">Preview length for message text.</param>
        /// <param name="extended">True to return extended profile information.</param>
        /// <param name="fields">Profile fields to return.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{Message}"/> containing important messages.</returns>
        public Task<ExtendedCollection<Message>> GetImportantMessagesAsync(int count = 20, int offset = 0, long startMessageId = 0, int previewLength = 0, bool extended = false, UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            return GetImportantMessagesAsync(count, offset, startMessageId, previewLength, extended, fields, null, ct);
        }

        /// <summary>Returns important messages in the context of a community.</summary>
        public async Task<ExtendedCollection<Message>> GetImportantMessagesAsync(
            int count, int offset, long startMessageId, int previewLength, bool extended, UserFields fields,
            long? groupId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("count", count)
                .Add("offset", offset)
                .Add("start_message_id", startMessageId != 0 ? startMessageId : (long?)null)
                .Add("preview_length", previewLength)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId)
                .ToDictionary();

            var raw = await GetAsync<JObject>("getImportantMessages", parameters, ct);
            if (raw == null)
                return new ExtendedCollection<Message> { Items = new List<Message>() };

            if (raw["messages"] is JObject nestedMessages)
            {
                var messagesCollection = ResponseJson.Convert<Collection<Message>>(nestedMessages);
                return new ExtendedCollection<Message>
                {
                    Count = messagesCollection?.Count ?? 0,
                    Items = messagesCollection?.Items ?? new List<Message>(),
                    Profiles = raw["profiles"] is JArray profiles ? ResponseJson.Convert<List<User>>(profiles) : null,
                    Groups = raw["groups"] is JArray groups ? ResponseJson.Convert<List<Group>>(groups) : null
                };
            }

            return ResponseJson.Convert<ExtendedCollection<Message>>(raw);
        }

        /// <summary>
        /// Returns messages by their conversation-specific message IDs (cmid).
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="conversationMessageIds">List of conversation-specific message IDs.</param>
        /// <param name="extended">True to return extended profile information.</param>
        /// <param name="fields">Profile fields to return.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{Message}"/> containing messages.</returns>
        public async Task<ExtendedCollection<Message>> GetByConversationMessageIdAsync(long peerId, IEnumerable<long> conversationMessageIds, bool extended = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("conversation_message_ids", conversationMessageIds)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<Message>>("getByConversationMessageId", parameters, ct);
        }

        /// <summary>
        /// Returns the message nearest to the specified Unix timestamp date.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="date">The target Unix timestamp date.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The nearest <see cref="Message"/> object.</returns>
        public Task<Message> GetNearestMessageForDateAsync(long peerId, long date, long groupId = 0, CancellationToken ct = default)
        {
            return GetNearestMessageForDateAsync(peerId, date, groupId, null, null, ct);
        }

        /// <summary>Finds the nearest message by date using a user or chat ID.</summary>
        public async Task<Message> GetNearestMessageForDateAsync(long peerId, long date, long groupId, long? userId, long? chatId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("date", date)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("user_id", userId)
                .Add("chat_id", chatId)
                .ToDictionary();

            var envelope = await _api.CallRawAsync("messages.getNearestMessageForDate", parameters, useGet: true, ct: ct);
            if (envelope.TryGetValue("response", out var response) &&
                (response.Type == JTokenType.Null || (response is JObject brokerEnvelope &&
                    brokerEnvelope.Count == 1 && brokerEnvelope["response"]?.Type == JTokenType.Null)))
                return null;

            return ResponseJson.Convert<Message>(OpenVkApi.GetResponse(envelope));
        }

        /// <summary>
        /// Returns media attachments (photos, audio, videos, documents) from a conversation's history.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="mediaType">The media type (photo, video, audio, doc, link, market, wall, share).</param>
        /// <param name="startFrom">Starting point string for pagination.</param>
        /// <param name="count">Number of attachments to return.</param>
        /// <param name="photoSizes">True to return multiple photo sizes.</param>
        /// <param name="fields">Profile fields to return.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{HistoryAttachmentItem}"/> containing attachment items and pagination cursor.</returns>
        public Task<ExtendedCollection<HistoryAttachmentItem>> GetHistoryAttachmentsAsync(long peerId, string mediaType = "photo", string startFrom = "", int count = 30, bool photoSizes = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            return GetHistoryAttachmentsAsync(peerId, mediaType, startFrom, count, photoSizes, fields, groupId, null, null, null, null, null, null, ct);
        }

        /// <summary>Returns conversation attachments with optional forwarding and ordering controls.</summary>
        public async Task<ExtendedCollection<HistoryAttachmentItem>> GetHistoryAttachmentsAsync(
            long peerId, string mediaType, string startFrom, int count, bool photoSizes, UserFields fields,
            long groupId, int? extended, int? preserveOrder, int? maxForwardsLevel, long? userId, long? chatId,
            string domain, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("media_type", mediaType)
                .Add("start_from", startFrom)
                .Add("count", count)
                .Add("photo_sizes", photoSizes ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("extended", extended)
                .Add("preserve_order", preserveOrder)
                .Add("max_forwards_level", maxForwardsLevel)
                .Add("user_id", userId)
                .Add("chat_id", chatId)
                .Add("domain", domain)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<HistoryAttachmentItem>>("getHistoryAttachments", parameters, ct);
        }

        /// <summary>
        /// Searches for messages matching a search query.
        /// </summary>
        /// <param name="query">Search query string.</param>
        /// <param name="peerId">Filter by conversation peer ID.</param>
        /// <param name="date">Filter by date timestamp.</param>
        /// <param name="previewLength">Preview length for message text.</param>
        /// <param name="offset">Offset for pagination.</param>
        /// <param name="count">Number of messages to return.</param>
        /// <param name="extended">True to return extended profile information.</param>
        /// <param name="fields">Profile fields to return.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{Message}"/> of found messages.</returns>
        public Task<ExtendedCollection<Message>> SearchAsync(string query, long peerId = 0, long? date = null, int previewLength = 0, int offset = 0, int count = 20, bool extended = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            return SearchAsync(query, peerId, date, previewLength, offset, count, extended, fields, groupId, null, null, null, ct);
        }

        /// <summary>Searches messages in a conversation selected by peer ID, user, chat or domain.</summary>
        public async Task<ExtendedCollection<Message>> SearchAsync(
            string query, long peerId, long? date, int previewLength, int offset, int count, bool extended,
            UserFields fields, long groupId, string domain, long? userId, long? chatId,
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("q", query)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("date", date)
                .Add("preview_length", previewLength)
                .Add("offset", offset)
                .Add("count", count)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("domain", domain)
                .Add("user_id", userId)
                .Add("chat_id", chatId)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<Message>>("search", parameters, ct);
        }

        /// <summary>
        /// Searches for conversations matching a query string.
        /// </summary>
        /// <param name="query">Search query string.</param>
        /// <param name="count">Number of conversations to return.</param>
        /// <param name="extended">True to return extended profile information.</param>
        /// <param name="fields">Profile fields to return.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{Conversation}"/> of found conversations.</returns>
        public async Task<ExtendedCollection<Conversation>> SearchConversationsAsync(string query, int count = 20, bool extended = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("q", query)
                .Add("count", count)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            var result = await GetAsync<JObject>("searchConversations", parameters, ct).ConfigureAwait(false);
            if (result["items"] is JArray items)
            {
                foreach (var item in items.Children<JObject>().ToList())
                {
                    if (item["conversation"] is JObject conversation)
                        item.Replace(conversation.DeepClone());
                }
            }

            foreach (var field in new[] { "profiles", "groups" })
            {
                if (result[field] is JArray entities)
                {
                    foreach (var id in entities.Where(entity => entity.Type == JTokenType.Integer).ToList())
                        id.Replace(new JObject { ["id"] = id.DeepClone() });
                }
            }

            return ResponseJson.Convert<ExtendedCollection<Conversation>>(result);
        }

        /// <summary>
        /// Returns the full list of members in a conversation.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="extended">True to return extended profile information.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{ConversationMember}"/> of conversation members.</returns>
        public async Task<ExtendedCollection<ConversationMember>> GetConversationMembersAsync(long peerId, bool extended = false, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("extended", extended ? 1 : 0)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<ConversationMember>>("getConversationMembers", parameters, ct);
        }

        /// <summary>
        /// Marks or unmarks a conversation as important.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="important">True to mark as important, false to unmark.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> MarkAsImportantConversationAsync(long peerId, bool important = true, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("important", important ? 1 : 0)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<int>("markAsImportantConversation", parameters, ct);
        }

        /// <summary>
        /// Marks or unmarks a conversation as answered.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="answered">True to mark as answered, false to unmark.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> MarkAsAnsweredConversationAsync(long peerId, bool answered = true, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("answered", answered ? 1 : 0)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<int>("markAsAnsweredConversation", parameters, ct);
        }

        /// <summary>
        /// Deletes all messages in a conversation for the current user.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="userId">The user ID (optional alternative).</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> DeleteConversationAsync(long peerId, long userId = 0, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("user_id", userId != 0 ? userId : (long?)null)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await PostAsync<int>("deleteConversation", parameters, ct);
        }

        /// <summary>
        /// Returns the last activity timestamp and online status for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="UserLastActivity"/> object.</returns>
        [AllowAnonymous]
        public async Task<UserLastActivity> GetLastActivityAsync(long userId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("user_id", userId)
                .ToDictionary();

            return await GetAsync<UserLastActivity>("getLastActivity", parameters, ct);
        }

        /// <summary>
        /// Returns a list of members who have viewed a specific message in a conversation.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="conversationMessageId">The conversation message ID (cmid).</param>
        /// <param name="messageId">The global message ID.</param>
        /// <param name="extended">True to return extended profile information.</param>
        /// <param name="fields">Profile fields to return for viewers.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An <see cref="ExtendedCollection{MessageViewer}"/> of message viewers.</returns>
        public async Task<ExtendedCollection<MessageViewer>> GetMessageViewersAsync(long peerId, long conversationMessageId = 0, long messageId = 0, bool extended = false, UserFields fields = UserFields.None, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("conversation_message_id", conversationMessageId != 0 ? conversationMessageId : (long?)null)
                .Add("message_id", messageId != 0 ? messageId : (long?)null)
                .Add("extended", extended ? 1 : 0)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<MessageViewer>>("getMessageViewers", parameters, ct);
        }

        /// <summary>
        /// Submits a complaint/report about a message.
        /// </summary>
        /// <param name="peerId">The conversation peer ID.</param>
        /// <param name="messageId">The conversation message ID (cmid) to report.</param>
        /// <param name="type">The reason type (e.g., "spam", "insult", "porn", "advertisement").</param>
        /// <param name="comment">Additional comment describing the violation.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> ReportAsync(long peerId, long messageId, string type = "spam", string comment = "", long? groupId = null, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("message_id", messageId)
                .Add("type", type)
                .Add("comment", comment)
                .Add("group_id", groupId)
                .ToDictionary();

            return await PostAsync<int>("report", parameters, ct);
        }

        /// <summary>
        /// Returns the count of unread messages for the current user.
        /// </summary>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The number of unread messages.</returns>
        public async Task<int> GetUnreadMessagesCountAsync(long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            var res = await GetAsync<JObject>("getUnreadMessages", parameters, ct);
            return ResponseJson.TryGetInt(res?["count"]) ?? ResponseJson.TryGetInt(res?["messages"]) ?? 0;
        }

        /// <summary>
        /// Returns the count of unread conversations for the current user.
        /// </summary>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The number of unread conversations.</returns>
        public async Task<int> GetUnreadConversationsCountAsync(long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            var res = await GetAsync<JObject>("getUnreadConversations", parameters, ct);
            return ResponseJson.TryGetInt(res?["count"]) ?? 0;
        }

        /// <summary>Returns the broker's unread conversation data for the specified communities.</summary>
        public Task<JToken> GetUnreadConversationsAsync(IEnumerable<long> groupIds, long groupId = 0,
            CancellationToken ct = default)
        {
            return GetAsync<JToken>("getUnreadConversations", new RequestParams()
                .Add("group_id", groupId)
                .Add("group_ids", groupIds)
                .ToDictionary(), ct);
        }

        /// <summary>
        /// Returns the IM identity as an object, normalizing a numeric broker response to the id field.
        /// </summary>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The identity object, which contains the IM identity in the id field.</returns>
        public async Task<JObject> GetMeAsync(long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            var identity = await GetAsync<JToken>("getMe", parameters, ct);
            if (identity is JObject existing)
                return existing;
            if (identity.Type == JTokenType.Integer)
                return new JObject { ["id"] = identity };

            throw new OvkApiException(-1, "The server returned an invalid IM identity.");
        }

        /// <summary>Returns the numeric user or community identity assigned by the IM service.</summary>
        public async Task<long> GetMeIdAsync(long groupId = 0, CancellationToken ct = default)
        {
            var identity = await GetMeAsync(groupId, ct);
            if (identity["id"]?.Type != JTokenType.Integer)
                throw new OvkApiException(-1, "The server returned an IM identity without a numeric ID.");

            return identity["id"].Value<long>();
        }

        /// <summary>
        /// Allows a community to send messages to the current user.
        /// </summary>
        /// <param name="groupId">The group ID.</param>
        /// <param name="key">Optional verification key.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> AllowMessagesFromGroupAsync(long groupId, string key = "", CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId)
                .Add("key", key)
                .ToDictionary();

            return await PostAsync<int>("allowMessagesFromGroup", parameters, ct);
        }

        /// <summary>
        /// Denies a community from sending messages to the current user.
        /// </summary>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> DenyMessagesFromGroupAsync(long groupId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId)
                .ToDictionary();

            return await PostAsync<int>("denyMessagesFromGroup", parameters, ct);
        }

        /// <summary>
        /// Checks whether a community is allowed to send messages to the specified user.
        /// </summary>
        /// <param name="groupId">The group ID.</param>
        /// <param name="userId">The user ID to check.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns><c>true</c> if messages from the group are allowed; otherwise, <c>false</c>.</returns>
        public async Task<bool> IsMessagesFromGroupAllowedAsync(long groupId, long userId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId)
                .Add("user_id", userId != 0 ? userId : (long?)null)
                .ToDictionary();

            var res = await GetAsync<JObject>("isMessagesFromGroupAllowed", parameters, ct);
            return ResponseJson.TryGetInt(res?["is_allowed"]) == 1;
        }

        #region Folders

        /// <summary>
        /// Creates a new dialog folder.
        /// </summary>
        /// <param name="name">Name of the folder.</param>
        /// <param name="includedPeerIds">Peer IDs to include in the folder.</param>
        /// <param name="type">Type of the folder ("custom").</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The ID of the created folder.</returns>
        public async Task<int> CreateFolderAsync(string name, IEnumerable<long> includedPeerIds = null, string type = "custom", CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("name", name)
                .Add("type", type)
                .Add("included_peer_ids", includedPeerIds)
                .ToDictionary();

            var res = await PostAsync<JObject>("createFolder", parameters, ct);
            return ResponseJson.TryGetInt(res?["folder_id"]) ?? 0;
        }

        /// <summary>
        /// Creates a new dialog folder using parameter object.
        /// </summary>
        public async Task<int> CreateFolderAsync(MessagesCreateFolderParams @params, CancellationToken ct = default)
        {
            var res = await PostAsync<JObject>("createFolder", @params, ct);
            return ResponseJson.TryGetInt(res?["folder_id"]) ?? 0;
        }

        /// <summary>
        /// Returns a list of dialog folders.
        /// </summary>
        public async Task<Collection<MessageFolder>> GetFoldersAsync(bool withPeers = false, UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("with_peers", withPeers ? 1 : 0)
                .Add("fields", fields)
                .ToDictionary();

            return await GetAsync<Collection<MessageFolder>>("getFolders", parameters, ct);
        }

        /// <summary>
        /// Returns a list of dialog folders using parameter object.
        /// </summary>
        public async Task<Collection<MessageFolder>> GetFoldersAsync(MessagesGetFoldersParams @params, CancellationToken ct = default)
        {
            return await GetAsync<Collection<MessageFolder>>("getFolders", @params, ct);
        }

        /// <summary>
        /// Updates a dialog folder.
        /// </summary>
        public async Task<bool> UpdateFolderAsync(
            int folderId, string name = null, IEnumerable<long> addPeerIds = null,
            IEnumerable<long> removePeerIds = null, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("folder_id", folderId)
                .Add("name", name)
                .Add("add_included_peer_ids", addPeerIds)
                .Add("remove_included_peer_ids", removePeerIds)
                .ToDictionary();

            var res = await PostAsync<int>("updateFolder", parameters, ct);
            return res == 1;
        }

        /// <summary>
        /// Updates a dialog folder using parameter object.
        /// </summary>
        public async Task<bool> UpdateFolderAsync(MessagesUpdateFolderParams @params, CancellationToken ct = default)
        {
            var res = await PostAsync<int>("updateFolder", @params, ct);
            return res == 1;
        }

        /// <summary>
        /// Deletes a dialog folder.
        /// </summary>
        public async Task<bool> DeleteFolderAsync(int folderId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("folder_id", folderId)
                .ToDictionary();

            var res = await PostAsync<int>("deleteFolder", parameters, ct);
            return res == 1;
        }

        /// <summary>
        /// Reorders dialog folders.
        /// </summary>
        public async Task<bool> ReorderFoldersAsync(IEnumerable<int> folderIds, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("folder_ids", folderIds)
                .ToDictionary();

            var res = await PostAsync<int>("reorderFolders", parameters, ct);
            return res == 1;
        }

        /// <summary>
        /// Reorders dialog folders using parameter object.
        /// </summary>
        public async Task<bool> ReorderFoldersAsync(MessagesReorderFoldersParams @params, CancellationToken ct = default)
        {
            var res = await PostAsync<int>("reorderFolders", @params, ct);
            return res == 1;
        }

        /// <summary>
        /// Returns recommended dialog folders.
        /// </summary>
        public async Task<List<MessageFolder>> GetRecommendedFoldersAsync(UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("fields", fields)
                .ToDictionary();

            var res = await GetAsync<JToken>("getRecommendedFolders", parameters, ct);
            if (res is JArray)
                return ResponseJson.Convert<List<MessageFolder>>(res) ?? new List<MessageFolder>();
            if (res is JObject obj && obj["items"] != null)
                return ResponseJson.Convert<List<MessageFolder>>(obj["items"]) ?? new List<MessageFolder>();
            return new List<MessageFolder>();
        }

        #endregion

        #region Roles and Permissions

        /// <summary>
        /// Changes a participant's role in a group chat (e.g., "admin" or "member").
        /// </summary>
        public async Task<bool> SetMemberRoleAsync(long peerId, long memberId, string role, long chatId = 0, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId)
                .Add("member_id", memberId)
                .Add("user_id", memberId)
                .Add("role", role)
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            var res = await PostAsync<int>("setMemberRole", parameters, ct);
            return res == 1;
        }

        /// <summary>
        /// Changes a participant's role using parameter object.
        /// </summary>
        public async Task<bool> SetMemberRoleAsync(MessagesSetMemberRoleParams @params, CancellationToken ct = default)
        {
            var res = await PostAsync<int>("setMemberRole", @params, ct);
            return res == 1;
        }

        /// <summary>
        /// Sets granular permissions in a chat.
        /// </summary>
        public async Task<bool> SetChatPermissionsAsync(MessagesSetChatPermissionsParams @params, CancellationToken ct = default)
        {
            var res = await PostAsync<int>("setChatPermissions", @params, ct);
            return res == 1;
        }

        /// <summary>
        /// Returns chat avatar photo history.
        /// </summary>
        public async Task<Collection<Photo>> GetChatAvatarHistoryAsync(long chatId, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId)
                .ToDictionary();

            return await GetAsync<Collection<Photo>>("getChatAvatarHistory", parameters, ct);
        }

        #endregion

        #region Counters and Sync

        /// <summary>
        /// Returns overall messaging counters (unread messages, requests, folders, calls, etc.).
        /// </summary>
        public async Task<MessagesCounters> GetCountersAsync(int filter = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("filter", filter)
                .ToDictionary();

            return await GetAsync<MessagesCounters>("getCounters", parameters, ct);
        }

        /// <summary>
        /// Returns reactions assets metadata.
        /// </summary>
        public async Task<ReactionsAssets> GetReactionsAssetsAsync(int reactionsHash = 0, int assetsHash = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("reactions_hash", reactionsHash)
                .Add("assets_hash", assetsHash)
                .ToDictionary();

            return await GetAsync<ReactionsAssets>("getReactionsAssets", parameters, ct);
        }

        /// <summary>
        /// Returns feature onboarding status.
        /// </summary>
        public async Task<FeatureOnboarding> GetFeatureOnboardingAsync(string type = "", string key = "", CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("type", type)
                .Add("key", key)
                .ToDictionary();

            return await GetAsync<FeatureOnboarding>("getFeatureOnboarding", parameters, ct);
        }

        /// <summary>
        /// Performs incremental sync of messages, conversations, and state.
        /// </summary>
        public async Task<MessagesDiff> GetDiffAsync(MessagesGetDiffParams @params, CancellationToken ct = default)
        {
            return await GetAsync<MessagesDiff>("getDiff", @params, ct);
        }

        /// <summary>
        /// Returns diff content payload.
        /// </summary>
        public async Task<List<ConversationDiffInfo>> GetDiffContentAsync(int nestedLimit = 0, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("nested_limit", nestedLimit)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            var res = await GetAsync<JObject>("getDiffContent", parameters, ct);
            return res?["items"] != null ? ResponseJson.Convert<List<ConversationDiffInfo>>(res["items"]) ?? new List<ConversationDiffInfo>() : new List<ConversationDiffInfo>();
        }

        #endregion

        #region Calls

        /// <summary>
        /// Returns groups available for making a call.
        /// </summary>
        public async Task<Collection<Group>> GetGroupsForCallAsync(UserFields fields = UserFields.None, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("fields", fields)
                .ToDictionary();

            return await GetAsync<Collection<Group>>("getGroupsForCall", parameters, ct);
        }

        /// <summary>Requests communities available for calls with the selected community fields.</summary>
        public Task<Collection<Group>> GetGroupsForCallWithFieldsAsync(GroupFields fields, CancellationToken ct = default)
        {
            return GetAsync<Collection<Group>>("getGroupsForCall",
                new RequestParams().Add("fields", fields).ToDictionary(), ct);
        }

        /// <summary>
        /// Returns list of recent calls.
        /// </summary>
        public async Task<ExtendedCollection<CallItem>> GetRecentCallsAsync(
            int count = 20, long startMessageId = 0, UserFields fields = UserFields.None, bool extended = false,
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("count", count)
                .Add("start_message_id", startMessageId != 0 ? startMessageId : (long?)null)
                .Add("fields", fields)
                .Add("extended", extended ? 1 : 0)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<CallItem>>("getRecentCalls", parameters, ct);
        }

        /// <summary>
        /// Returns list of scheduled calls.
        /// </summary>
        public async Task<ExtendedCollection<CallItem>> GetScheduledCallsAsync(
            int count = 20, string startFrom = "", UserFields fields = UserFields.None, bool extended = false,
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("count", count)
                .Add("start_from", startFrom)
                .Add("fields", fields)
                .Add("extended", extended ? 1 : 0)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<CallItem>>("getScheduledCalls", parameters, ct);
        }

        /// <summary>
        /// Returns list of current active calls.
        /// </summary>
        public async Task<ExtendedCollection<CallItem>> GetCurrentCallsAsync(UserFields fields = UserFields.None, bool extended = false, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("fields", fields)
                .Add("extended", extended ? 1 : 0)
                .ToDictionary();

            return await GetAsync<ExtendedCollection<CallItem>>("getCurrentCalls", parameters, ct);
        }

        #endregion

        #region Legacy Aliases

        /// <summary>
        /// Legacy method to retrieve messages list.
        /// </summary>
        public async Task<ExtendedCollection<Message>> GetAsync(MessagesGetParams @params, CancellationToken ct = default)
        {
            return await GetAsync<ExtendedCollection<Message>>("get", @params, ct);
        }

        /// <summary>
        /// Legacy method to retrieve list of dialogs.
        /// </summary>
        public async Task<ExtendedCollection<ConversationAndMessage>> GetDialogsAsync(MessagesGetDialogsParams @params, CancellationToken ct = default)
        {
            return await GetAsync<ExtendedCollection<ConversationAndMessage>>("getDialogs", @params, ct);
        }

        /// <summary>
        /// Searches dialogs matching the specified query.
        /// </summary>
        public async Task<List<ConversationAndMessage>> SearchDialogsAsync(
            string query, int limit = 20, UserFields fields = UserFields.None, long groupId = 0,
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("q", query)
                .Add("limit", limit)
                .Add("fields", fields)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await GetAsync<List<ConversationAndMessage>>("searchDialogs", parameters, ct);
        }

        /// <summary>
        /// Deletes all messages in a dialog (legacy alias for deleteConversation).
        /// </summary>
        public async Task<bool> DeleteDialogAsync(
            long peerId = 0, long userId = 0, int offset = 0, int count = 0, long groupId = 0, long chatId = 0,
            CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .Add("user_id", userId != 0 ? userId : (long?)null)
                .Add("offset", offset > 0 ? offset : (int?)null)
                .Add("count", count > 0 ? count : (int?)null)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("chat_id", chatId != 0 ? chatId : (long?)null)
                .ToDictionary();

            var res = await PostAsync<int>("deleteDialog", parameters, ct);
            return res == 1;
        }

        #endregion

        /// <summary>Returns the current user's editable groups for community messaging.</summary>
        public Task<Collection<Group>> GetEditableGroupsAsync(
            GroupFields fields = GroupFields.None, int offset = 0, int count = 100, CancellationToken ct = default)
        {
            return GetAsync<Collection<Group>>("getEditableGroups", new RequestParams()
                .Add("fields", fields).Add("offset", offset).Add("count", count).ToDictionary(), ct);
        }

        /// <summary>Returns the current user's managed groups for community messaging.</summary>
        public Task<Collection<Group>> GetManagedGroupsAsync(
            GroupFields fields = GroupFields.None, int offset = 0, int count = 100, CancellationToken ct = default)
        {
            return GetAsync<Collection<Group>>("getManagedGroups", new RequestParams()
                .Add("fields", fields).Add("offset", offset).Add("count", count).ToDictionary(), ct);
        }
    }
}
