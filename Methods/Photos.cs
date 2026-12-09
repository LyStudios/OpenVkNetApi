using OpenVkNetApi.Models;
using OpenVkNetApi.Models.Comments;
using OpenVkNetApi.Models.Photos;
using OpenVkNetApi.Models.RequestParameters.Photos;
using OpenVkNetApi.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace OpenVkNetApi.Methods
{
    /// <summary>
    /// Provides methods for working with photos.
    /// </summary>
    public class Photos : MethodBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Photos"/> class.
        /// </summary>
        /// <param name="api">The API instance.</param>
        public Photos(OpenVkApi api) : base(api, "photos") { }

        /// <summary>
        /// Determines the MIME type of a file based on its extension.
        /// </summary>
        /// <param name="fileName">The file name including extension.</param>
        /// <returns>The corresponding MIME type string. Returns <c>application/octet-stream</c> if the type is unknown.</returns>
        private string GetMimeType(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "application/octet-stream";

            var extension = (Path.GetExtension(fileName) ?? string.Empty).ToLowerInvariant();
            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".bmp":
                    return "image/bmp";
                default:
                    return "application/octet-stream";
            }
        }

        private static string SanitizeUploadFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "photo.jpg";

            var cleaned = fileName.Replace("\r", string.Empty).Replace("\n", string.Empty).Replace("\"", string.Empty).Trim();
            return string.IsNullOrEmpty(cleaned) ? "photo.jpg" : cleaned;
        }

        private async Task<UploadResult> SendUploadFormAsync(string uploadUrl, MultipartFormDataContent form, CancellationToken ct)
        {
            string resolvedUrl = _api.ResolveAbsoluteUrl(uploadUrl);
            using (var request = OpenVkApi.CreateRequest(HttpMethod.Post, resolvedUrl, _api.HttpClient))
            {
                request.Content = form;
                using (var uploadResponse = await _api.HttpClient.SendAsync(request, ct))
                {
                    var json = uploadResponse.Content == null
                        ? null
                        : await uploadResponse.Content.ReadAsStringAsync();

                    if (!uploadResponse.IsSuccessStatusCode)
                    {
                        if (!string.IsNullOrWhiteSpace(json))
                        {
                            try
                            {
                                var errorEnvelope = ResponseJson.Deserialize<Newtonsoft.Json.Linq.JObject>(json);
                                var apiError = errorEnvelope == null ? null : ResponseJson.GetApiError(errorEnvelope);
                                if (apiError != null)
                                {
                                    throw new OvkApiException(
                                        apiError.ErrorCode != 0 ? apiError.ErrorCode : (int)uploadResponse.StatusCode,
                                        apiError.ErrorDescription ?? apiError.ErrorMessage ?? apiError.Error ?? "Photo upload failed",
                                        apiError.Error, apiError.ValidationType, apiError.ValidationSid);
                                }
                            }
                            catch (Newtonsoft.Json.JsonException)
                            {
                            }
                        }

                        throw new HttpRequestException($"Photo upload failed with status code {uploadResponse.StatusCode}");
                    }

                    if (string.IsNullOrWhiteSpace(json))
                        throw new OvkApiException(-1, "Failed to process upload response.");

                    return ResponseJson.Deserialize<UploadResult>(json);
                }
            }
        }

        /// <summary>
        /// Uploads a photo stream to the specified upload server URL.
        /// </summary>
        /// <param name="uploadUrl">The upload server URL returned by the API.</param>
        /// <param name="photoStream">The stream containing the photo data.</param>
        /// <param name="fileName">The file name (used for MIME type detection).</param>
        /// <param name="isMultifileMode">
        /// Indicates whether the upload is performed in multifile mode
        /// (used for album uploads where the field name differs).
        /// </param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>
        /// An <see cref="UploadResult"/> object containing raw upload data
        /// (hash, photo, photos_list).
        /// </returns>
        /// <exception cref="HttpRequestException">Thrown if the upload request fails.</exception>
        /// <exception cref="OvkApiException">Thrown if the upload response is invalid.</exception>
        private async Task<UploadResult> UploadAsync(string uploadUrl, Stream photoStream, string fileName, bool isMultifileMode, CancellationToken ct)
        {
            if (photoStream == null)
                throw new ArgumentNullException(nameof(photoStream));

            string safeFileName = SanitizeUploadFileName(fileName);
            using (var form = new MultipartFormDataContent())
            using (var streamContent = new StreamContent(photoStream))
            {
                // determine MIME
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(GetMimeType(safeFileName));

                // Field name for multi-upload
                string fieldName = "photo";
                if (isMultifileMode)
                {
                    fieldName += "1";
                }

                form.Add(streamContent, fieldName, safeFileName);

                var uploadData = await SendUploadFormAsync(uploadUrl, form, ct);
                if (uploadData == null || string.IsNullOrEmpty(uploadData.Hash) ||
                    (string.IsNullOrEmpty(uploadData.Photo) && string.IsNullOrEmpty(uploadData.PhotosList) && string.IsNullOrEmpty(uploadData.File)))
                    throw new OvkApiException(-1, "Failed to process upload response.");

                return uploadData;
            }
        }

        /// <summary>
        /// Uploads a photo to a user's or group's wall.
        /// </summary>
        /// <param name="photoStream">A stream containing the photo data.</param>
        /// <param name="fileName">The name of the file (e.g., "image.jpg").</param>
        /// <param name="groupId">The ID of the group to upload the photo to. If null, uploads to the current user's wall.</param>
        /// <param name="caption">The caption for the photo.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of the uploaded <see cref="Photo"/> objects.</returns>
        public async Task<List<Photo>> UploadWallPhotoAsync(Stream photoStream, string fileName, int? groupId = null, string caption = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_api.AccessToken))
                throw new System.InvalidOperationException("API is not authorized. Call AuthorizeAsync() first.");
            if (photoStream == null)
                throw new ArgumentNullException(nameof(photoStream));

            var uploadServerInfo = await GetWallUploadServerAsync(groupId, ct);

            if (string.IsNullOrEmpty(uploadServerInfo?.UploadUrl))
                throw new OvkApiException(-1, "Failed to get wall upload URL.");

            var uploadData = await UploadAsync(uploadServerInfo.UploadUrl, photoStream, fileName, false, ct);

            return await SaveWallPhotoAsync(new PhotosSaveWallPhotoParams
            {
                Photo = uploadData.Photo,
                Hash = uploadData.Hash,
                GroupId = groupId ?? 0,
                Caption = caption
            }, ct);
        }

        /// <summary>
        /// Uploads a new profile or group avatar.
        /// </summary>
        /// <param name="photoStream">A stream containing the photo data.</param>
        /// <param name="fileName">The name of the file (e.g., "image.jpg").</param>
        /// <param name="ownerId">The user or group ID. Use a negative value for a group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="PhotosSaveOwnerPhoto"/> object with the result.</returns>
        public async Task<PhotosSaveOwnerPhoto> UploadOwnerPhotoAsync(Stream photoStream, string fileName, int? ownerId = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_api.AccessToken))
                throw new InvalidOperationException("API is not authorized. Call AuthorizeAsync() first.");
            if (photoStream == null)
                throw new ArgumentNullException(nameof(photoStream));

            var uploadServerInfo = await GetOwnerPhotoUploadServerAsync(ownerId, ct);
            if (string.IsNullOrEmpty(uploadServerInfo?.UploadUrl))
                throw new OvkApiException(-1, "Failed to get owner photo upload URL.");

            var uploadData = await UploadAsync(uploadServerInfo.UploadUrl, photoStream, fileName, false, ct);

            return await SaveOwnerPhotoAsync(uploadData.Photo, uploadData.Hash, ct);
        }

        /// <summary>
        /// Uploads a photo intended to be attached to a private message.
        /// </summary>
        /// <param name="stream">A stream containing the photo data.</param>
        /// <param name="fileName">The file name (e.g., "image.jpg").</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>
        /// A <see cref="Collection{Photo}"/> containing uploaded photo objects
        /// ready to be attached to a message.
        /// </returns>
        internal async Task<Collection<Photo>> UploadMessagePhotoAsync(Stream stream, string fileName, CancellationToken ct = default)
        {
            var items = await UploadMessagesPhotoAsync(stream, fileName, ct: ct);
            return new Collection<Photo>
            {
                Count = items?.Count ?? 0,
                Items = items ?? new List<Photo>()
            };
        }


        /// <summary>
        /// Uploads a photo to a specific album.
        /// </summary>
        /// <param name="photoStream">A stream containing the photo data.</param>
        /// <param name="fileName">The name of the file (e.g., "image.jpg").</param>
        /// <param name="albumId">The ID of the album to upload the photo to.</param>
        /// <param name="caption">The caption for the photo.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A collection of the uploaded <see cref="Photo"/> objects.</returns>
        public async Task<Collection<Photo>> UploadAlbumPhotoAsync(Stream photoStream, string fileName, int? albumId, string caption = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_api.AccessToken))
                throw new System.InvalidOperationException("API is not authorized. Call AuthorizeAsync() first.");
            if (photoStream == null)
                throw new ArgumentNullException(nameof(photoStream));

            var uploadServerInfo = await GetUploadServerAsync(albumId, ct);
            if (string.IsNullOrEmpty(uploadServerInfo?.UploadUrl))
                throw new OvkApiException(-1, "Failed to get album upload URL.");

            var uploadData = await UploadAsync(uploadServerInfo.UploadUrl, photoStream, fileName, true, ct);

            return await SaveAsync(new PhotosSaveParams
            {
                PhotosList = uploadData.PhotosList,
                Hash = uploadData.Hash,
                AlbumId = albumId,
                Caption = caption
            }, ct);
        }

        /// <summary>
        /// Uploads up to five photos to a specific album in one request.
        /// </summary>
        /// <param name="photos">A collection of tuples (Stream, fileName) representing photos to upload.</param>
        /// <param name="albumId">The album ID to upload the photos to.</param>
        /// <param name="caption">Optional caption for the photos.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A collection of uploaded <see cref="Photo"/> objects.</returns>
        public async Task<Collection<Photo>> UploadAlbumPhotosAsync(IEnumerable<Tuple<Stream, string>> photos, int? albumId, string caption = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_api.AccessToken))
                throw new InvalidOperationException("API is not authorized. Call AuthorizeAsync() first.");

            if (photos == null)
                throw new ArgumentNullException(nameof(photos));

            const int MaxPhotosPerUpload = 5;
            var batch = photos.Take(MaxPhotosPerUpload + 1).ToList();
            if (batch.Count == 0 || batch.Count > MaxPhotosPerUpload)
                throw new ArgumentException("Supply between one and five photos per upload.", nameof(photos));

            foreach (var photo in batch)
            {
                if (photo == null || photo.Item1 == null)
                    throw new ArgumentException("Every photo entry must include a non-null stream.", nameof(photos));
            }

            var uploadServerInfo = await GetUploadServerAsync(albumId, ct);
            if (string.IsNullOrEmpty(uploadServerInfo?.UploadUrl))
                throw new OvkApiException(-1, "Failed to get album upload URL.");

            using (var form = new MultipartFormDataContent())
            {
                int index = 1;
                foreach (var photo in batch)
                {
                    var stream = photo.Item1;
                    var fileName = SanitizeUploadFileName(photo.Item2);

                    var streamContent = new StreamContent(stream);
                    streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(GetMimeType(fileName));

                    form.Add(streamContent, "photo" + index, fileName);
                    index++;
                }

                var uploadData = await SendUploadFormAsync(uploadServerInfo.UploadUrl, form, ct);
                if (uploadData == null || string.IsNullOrEmpty(uploadData.Hash) || string.IsNullOrEmpty(uploadData.PhotosList))
                    throw new OvkApiException(-1, "Failed to process upload response.");

                return await SaveAsync(new PhotosSaveParams
                {
                    PhotosList = uploadData.PhotosList,
                    Hash = uploadData.Hash,
                    AlbumId = albumId,
                    Caption = caption
                }, ct);
            }
        }

        /// <summary>
        /// Returns the server address for owner photo upload.
        /// </summary>
        /// <param name="ownerId">The user or group ID. Use a negative value for a group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<PhotosOwnerPhotoUploadServer> GetOwnerPhotoUploadServerAsync(int? ownerId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .ToDictionary();

            return await GetAsync<PhotosOwnerPhotoUploadServer>("getOwnerPhotoUploadServer", parameters, ct);
        }

        /// <summary>
        /// Saves a photo after being successfully uploaded to an upload server.
        /// </summary>
        /// <param name="photo">The 'photo' parameter returned by the upload server.</param>
        /// <param name="hash">The 'hash' parameter returned by the upload server.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<PhotosSaveOwnerPhoto> SaveOwnerPhotoAsync(string photo, string hash, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("photo", photo)
                .Add("hash", hash)
                .ToDictionary();

            return await PostAsync<PhotosSaveOwnerPhoto>("saveOwnerPhoto", parameters, ct);
        }

        /// <summary>
        /// Returns the server address for wall photo upload.
        /// </summary>
        /// <param name="groupId">The group ID. If not specified, the current user's wall is used.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<PhotosUploadServer> GetWallUploadServerAsync(int? groupId = null, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId)
                .ToDictionary();

            return await GetAsync<PhotosUploadServer>("getWallUploadServer", parameters, ct);
        }

        /// <summary>
        /// Saves a photo to a user's or group's wall after being successfully uploaded.
        /// </summary>
        /// <param name="params">The request parameters, including photo data and hash.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<List<Photo>> SaveWallPhotoAsync(PhotosSaveWallPhotoParams @params, CancellationToken ct = default)
        {
            return await PostAsync<List<Photo>>("saveWallPhoto", @params, ct);
        }

        /// <summary>
        /// Returns the server address for photo upload into an album.
        /// </summary>
        /// <param name="albumId">The album ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<PhotosUploadServer> GetUploadServerAsync(int? albumId = null, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("album_id", albumId)
                .ToDictionary();

            return await GetAsync<PhotosUploadServer>("getUploadServer", parameters, ct);
        }

        /// <summary>
        /// Saves photos after successful upload.
        /// </summary>
        /// <param name="params">The request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<Collection<Photo>> SaveAsync(PhotosSaveParams @params, CancellationToken ct = default)
        {
            return await PostAsync<Collection<Photo>>("save", @params, ct);
        }

        /// <summary>
        /// Creates an empty photo album.
        /// </summary>
        /// <param name="title">The album title.</param>
        /// <param name="groupId">The group ID, if creating an album in a group.</param>
        /// <param name="description">The album description.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<Album> CreateAlbumAsync(string title, int groupId = 0, string description = "", CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("title", title)
                .Add("group_id", groupId)
                .Add("description", description)
                .ToDictionary();

            return await PostAsync<Album>("createAlbum", parameters, ct);
        }

        /// <summary>
        /// Edits a photo album.
        /// </summary>
        /// <param name="params">The request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<int> EditAlbumAsync(PhotosEditAlbumParams @params, CancellationToken ct = default)
        {
            return await PostAsync<int>("editAlbum", @params, ct);
        }

        /// <summary>
        /// Returns a list of photo albums.
        /// </summary>
        /// <param name="params">The request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<Collection<Album>> GetAlbumsAsync(PhotosGetAlbumsParams @params, CancellationToken ct = default)
        {
            return await GetAsync<Collection<Album>>("getAlbums", @params, ct);
        }

        /// <summary>
        /// Returns the number of photo albums.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<int> GetAlbumsCountAsync(int? userId = null, int? groupId = null, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("user_id", userId)
                .Add("group_id", groupId)
                .ToDictionary();

            return await GetAsync<int>("getAlbumsCount", parameters, ct);
        }

        /// <summary>
        /// Returns photo information by its ID.
        /// </summary>
        /// <param name="photos">A comma-separated list of photo IDs.</param>
        /// <param name="extended">Specifies if extended information should be returned.</param>
        /// <param name="photoSizes">Specifies if photo size information should be returned.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<List<Photo>> GetByIdAsync(string photos, bool extended = false, bool photoSizes = false, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("photos", photos)
                .Add("extended", extended ? 1 : 0)
                .Add("photo_sizes", photoSizes ? 1 : 0)
                .ToDictionary();

            return await GetAsync<List<Photo>>("getById", parameters, ct);
        }

        /// <summary>
        /// Returns a list of photos.
        /// </summary>
        /// <param name="params">The request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<Collection<Photo>> GetAsync(PhotosGetParams @params, CancellationToken ct = default)
        {
            return await GetAsync<Collection<Photo>>("get", @params, ct);
        }

        /// <summary>
        /// Deletes a photo album.
        /// </summary>
        /// <param name="albumId">The album ID.</param>
        /// <param name="groupId">The group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<int> DeleteAlbumAsync(int albumId, int groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("album_id", albumId)
                .Add("group_id", groupId)
                .ToDictionary();

            return await PostAsync<int>("deleteAlbum", parameters, ct);
        }

        /// <summary>
        /// Edits a photo's caption.
        /// </summary>
        /// <param name="ownerId">The photo owner's ID.</param>
        /// <param name="photoId">The photo ID.</param>
        /// <param name="caption">The new caption.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public Task<int> EditAsync(int ownerId, int photoId, string caption = "", CancellationToken ct = default)
        {
            return EditAsync(ownerId, photoId, caption, null, ct);
        }

        /// <summary>Edits a photo caption and optionally changes permissions to comment.</summary>
        public async Task<int> EditAsync(int ownerId, int photoId, string caption, int? noComments, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("photo_id", photoId)
                .Add("caption", caption)
                .Add("no_comments", noComments)
                .ToDictionary();

            return await PostAsync<int>("edit", parameters, ct);
        }

        /// <summary>
        /// Deletes one or more photos.
        /// </summary>
        /// <param name="ownerId">The owner ID.</param>
        /// <param name="photoId">The photo ID (if deleting a single photo).</param>
        /// <param name="photos">A comma-separated list of photo IDs (if deleting multiple photos).</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<int> DeleteAsync(int? ownerId = null, int? photoId = null, string photos = null, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("photo_id", photoId)
                .Add("photos", photos)
                .ToDictionary();

            return await PostAsync<int>("delete", parameters, ct);
        }

        /// <summary>
        /// Creates a new comment on a photo.
        /// </summary>
        /// <param name="params">The request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<int> CreateCommentAsync(PhotosCreateCommentParams @params, CancellationToken ct = default)
        {
            return await PostAsync<int>("createComment", @params, ct);
        }

        /// <summary>
        /// Returns all of a user's photos.
        /// </summary>
        /// <param name="params">The request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<Collection<Photo>> GetAllAsync(PhotosGetAllParams @params, CancellationToken ct = default)
        {
            return await GetAsync<Collection<Photo>>("getAll", @params, ct);
        }

        /// <summary>
        /// Returns a list of comments on a photo.
        /// </summary>
        /// <param name="params">The request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        public async Task<ExtendedCollection<PhotoComment>> GetCommentsAsync(PhotosGetCommentsParams @params, CancellationToken ct = default)
        {
            return await GetAsync<ExtendedCollection<PhotoComment>>("getComments", @params, ct);
        }

        /// <summary>
        /// Deletes a comment on a photo.
        /// OpenVK implements photo comment deletion via <c>wall.deleteComment</c>.
        /// </summary>
        /// <param name="commentId">The ID of the comment to delete.</param>
        /// <param name="ownerId">The owner ID of the photo.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An integer representing the API's success code (usually 1 on success).</returns>
        public async Task<int> DeleteCommentAsync(int commentId, int ownerId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("comment_id", commentId)
                .Add("owner_id", ownerId)
                .ToDictionary();

            return await PostAsync<int>("wall.deleteComment", parameters, ct);
        }

        /// <summary>
        /// Returns an upload server URL for a photo in a private message.
        /// </summary>
        /// <param name="groupId">The group ID, if uploading on behalf of a group.</param>
        /// <param name="peerId">Destination ID for message.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="PhotosUploadServer"/> instance.</returns>
        public async Task<PhotosUploadServer> GetMessagesUploadServerAsync(long groupId = 0, long peerId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .Add("peer_id", peerId != 0 ? peerId : (long?)null)
                .ToDictionary();

            return await GetAsync<PhotosUploadServer>("getMessagesUploadServer", parameters, ct);
        }

        /// <summary>
        /// Saves a photo uploaded for a private message.
        /// </summary>
        /// <param name="photo">Uploaded photo parameter string returned from upload server.</param>
        /// <param name="hash">Hash returned from upload server.</param>
        /// <param name="server">Optional server parameter returned from upload server.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of saved <see cref="Photo"/> objects.</returns>
        public async Task<List<Photo>> SaveMessagesPhotoAsync(string photo, string hash, string server = null, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("photo", photo)
                .Add("hash", hash)
                .Add("server", server)
                .ToDictionary();

            return await PostAsync<List<Photo>>("saveMessagesPhoto", parameters, ct);
        }

        /// <summary>
        /// Uploads a photo intended to be attached to a private message.
        /// </summary>
        /// <param name="photoStream">A stream containing the photo data.</param>
        /// <param name="fileName">The name of the file (e.g., "image.jpg").</param>
        /// <param name="groupId">The group ID, if uploading on behalf of a community.</param>
        /// <param name="peerId">Destination ID (peer) of the conversation.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of saved <see cref="Photo"/> objects.</returns>
        public async Task<List<Photo>> UploadMessagesPhotoAsync(Stream photoStream, string fileName, long groupId = 0, long peerId = 0, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_api.AccessToken))
                throw new InvalidOperationException("API is not authorized. Call AuthorizeAsync() first.");
            if (photoStream == null)
                throw new ArgumentNullException(nameof(photoStream));

            var server = await GetMessagesUploadServerAsync(groupId, peerId, ct);
            if (string.IsNullOrEmpty(server?.UploadUrl))
                throw new OvkApiException(-1, "Failed to get messages photo upload URL.");

            var uploadData = await UploadAsync(server.UploadUrl, photoStream, fileName, false, ct);
            return await SaveMessagesPhotoAsync(uploadData.Photo ?? uploadData.File, uploadData.Hash, uploadData.Server, ct);
        }

        /// <summary>
        /// Returns an upload server address for a chat cover photo.
        /// </summary>
        /// <param name="chatId">Chat ID.</param>
        /// <param name="groupId">Group ID, if uploading on behalf of a group.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="PhotosUploadServer"/> instance.</returns>
        public async Task<PhotosUploadServer> GetChatUploadServerAsync(long chatId, long groupId = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("chat_id", chatId)
                .Add("group_id", groupId != 0 ? groupId : (long?)null)
                .ToDictionary();

            return await GetAsync<PhotosUploadServer>("getChatUploadServer", parameters, ct);
        }

        /// <summary>
        /// Uploads a chat avatar photo and returns the upload result.
        /// </summary>
        /// <param name="photoStream">A stream containing the photo data.</param>
        /// <param name="fileName">The file name.</param>
        /// <param name="chatId">Chat ID.</param>
        /// <param name="groupId">Group ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The upload result containing file and hash.</returns>
        public async Task<ChatPhotoUploadResult> UploadChatPhotoAsync(Stream photoStream, string fileName, long chatId, long groupId = 0, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_api.AccessToken))
                throw new InvalidOperationException("API is not authorized. Call AuthorizeAsync() first.");
            if (photoStream == null)
                throw new ArgumentNullException(nameof(photoStream));

            var server = await GetChatUploadServerAsync(chatId, groupId, ct);
            if (string.IsNullOrEmpty(server?.UploadUrl))
                throw new OvkApiException(-1, "Failed to get chat photo upload URL.");

            var uploadData = await UploadAsync(server.UploadUrl, photoStream, fileName, false, ct);
            return new ChatPhotoUploadResult
            {
                File = uploadData.File ?? uploadData.Photo,
                Hash = uploadData.Hash
            };
        }

        /// <summary>
        /// Returns a list of photos on a user's profile.
        /// </summary>
        /// <param name="ownerId">Target user ID.</param>
        /// <param name="userId">Alias for user ID.</param>
        /// <param name="extended">Specifies whether to return additional information.</param>
        /// <param name="offset">Offset needed to return a specific subset of photos.</param>
        /// <param name="count">Number of photos to return.</param>
        /// <param name="photoSizes">Specifies whether to return photo sizes array.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A <see cref="Collection{Photo}"/> of photos.</returns>
        public async Task<Collection<Photo>> GetUserPhotosAsync(int ownerId = 0, int userId = 0, bool extended = false, int offset = 0, int count = 100, bool photoSizes = false, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("user_id", userId)
                .Add("extended", extended ? 1 : 0)
                .Add("offset", offset)
                .Add("count", count)
                .Add("photo_sizes", photoSizes ? 1 : 0)
                .ToDictionary();

            return await GetAsync<Collection<Photo>>("getUserPhotos", parameters, ct);
        }

        /// <summary>
        /// Returns a list of tags on a photo.
        /// </summary>
        /// <param name="ownerId">Photo owner ID.</param>
        /// <param name="photoId">Photo ID.</param>
        /// <param name="pid">Legacy photo ID.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A list of <see cref="PhotoTag"/> objects.</returns>
        public async Task<List<PhotoTag>> GetTagsAsync(int ownerId = 0, int photoId = 0, int pid = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("photo_id", photoId)
                .Add("pid", pid)
                .ToDictionary();

            return await GetAsync<List<PhotoTag>>("getTags", parameters, ct);
        }

        /// <summary>
        /// Adds a tag on a photo.
        /// </summary>
        public async Task<int> PutTagAsync(
            int ownerId, int photoId = 0, int uid = 0, float x = 0.0f, float y = 0.0f, float x2 = 100.0f,
            float y2 = 100.0f, int pid = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("photo_id", photoId)
                .Add("pid", pid)
                .Add("uid", uid)
                .Add("x", x)
                .Add("y", y)
                .Add("x2", x2)
                .Add("y2", y2)
                .ToDictionary();

            return await PostAsync<int>("putTag", parameters, ct);
        }

        /// <summary>
        /// Removes a tag from a photo.
        /// </summary>
        public async Task<int> DeleteTagAsync(int ownerId, int tagId, int photoId = 0, int pid = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("tag_id", tagId)
                .Add("photo_id", photoId)
                .Add("pid", pid)
                .ToDictionary();

            return await PostAsync<int>("deleteTag", parameters, ct);
        }

        /// <summary>
        /// Confirms a tag on a photo.
        /// </summary>
        public async Task<int> ConfirmTagAsync(int ownerId, int tagId, int photoId = 0, int pid = 0, CancellationToken ct = default)
        {
            var parameters = new RequestParams()
                .Add("owner_id", ownerId)
                .Add("tag_id", tagId)
                .Add("photo_id", photoId)
                .Add("pid", pid)
                .ToDictionary();

            return await PostAsync<int>("confirmTag", parameters, ct);
        }

        /// <summary>
        /// Adds a comment on a photo (alias to <see cref="CreateCommentAsync"/>).
        /// </summary>
        public Task<int> AddCommentAsync(PhotosCreateCommentParams @params, CancellationToken ct = default)
        {
            return CreateCommentAsync(@params, ct);
        }

        /// <summary>Calls the legacy photos.addComment route with its original parameter names.</summary>
        public Task<int> AddCommentAsync(long ownerId, long pid = 0, long photoId = 0, string message = null,
            string text = null, long replyToCid = 0, long replyToComment = 0, string attachments = null,
            int fromGroup = 0, CancellationToken ct = default)
        {
            return PostAsync<int>("addComment", new RequestParams()
                .Add("owner_id", ownerId).Add("pid", pid).Add("photo_id", photoId).Add("message", message)
                .Add("text", text).Add("reply_to_cid", replyToCid).Add("reply_to_comment", replyToComment)
                .Add("attachments", attachments).Add("from_group", fromGroup).ToDictionary(), ct);
        }
    }
}
