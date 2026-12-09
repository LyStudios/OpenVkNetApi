using System.Threading;
using System.Threading.Tasks;
using OpenVkNetApi.Models;
using OpenVkNetApi.Models.Notifications;
using OpenVkNetApi.Models.RequestParameters.Notifications;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Methods
{
    /// <summary>
    /// Provides methods for working with notifications.
    /// Encapsulates the <c>notifications.*</c> methods of the OpenVK API.
    /// </summary>
    public class Notifications : MethodBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Notifications"/> class.
        /// </summary>
        /// <param name="api">An API instance to make requests with.</param>
        public Notifications(OpenVkApi api) : base(api, "notifications") { }

        /// <summary>
        /// Returns a list of notifications for the current user.
        /// </summary>
        /// <param name="params">Parameters for the request.</param>
        /// <returns>An <see cref="ExtendedNotificationsCollection{Notification}"/> of notification objects.</returns>
        public async Task<ExtendedNotificationsCollection<Notification>> GetAsync(NotificationsGetParams @params)
        {
            return await GetAsync<ExtendedNotificationsCollection<Notification>>("get", @params);
        }

        /// <summary>
        /// Marks all notifications as viewed.
        /// </summary>
        /// <returns>An integer representing the API's success code (usually <c>1</c> on success).</returns>
        public async Task<int> MarkAsViewedAsync()
        {
            return await PostAsync<int>("markAsViewed");
        }

        /// <summary>
        /// Fetches new notifications.
        /// </summary>
        /// <param name="lastId">The ID of the last processed notification.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="NotificationsFetch"/> object.</returns>
        public async Task<NotificationsFetch> FetchAsync(string lastId = "0", CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("last_id", lastId)
                .ToDictionary();

            return await GetAsync<NotificationsFetch>("fetch", parameters, ct);
        }

        /// <summary>
        /// Returns notification settings and subscriptions.
        /// </summary>
        public async Task<NotificationsSettings> GetSettingsAsync(string deviceId = "", string from = "", string lang = "", CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("device_id", deviceId)
                .Add("from", from)
                .Add("lang", lang)
                .ToDictionary();

            return await GetAsync<NotificationsSettings>("getSettings", parameters, ct);
        }

        /// <summary>
        /// Returns a list of ignored sources for notifications.
        /// </summary>
        public Task<Collection<string>> GetIgnoredSourcesAsync(int offset = 0, int count = 0, CancellationToken ct = default)
        {
            return GetIgnoredSourcesAsync(offset, count, null, ct);
        }

        /// <summary>Returns ignored sources with the requested server fields.</summary>
        public async Task<Collection<string>> GetIgnoredSourcesAsync(int offset, int count, string fields, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("offset", offset)
                .Add("count", count)
                .Add("fields", fields)
                .ToDictionary();

            return await GetAsync<Collection<string>>("getIgnoredSources", parameters, ct);
        }
    }
}
