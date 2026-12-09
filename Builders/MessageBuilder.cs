using OpenVkNetApi.Methods;
using OpenVkNetApi.Models.Photos;
using OpenVkNetApi.Models.RequestParameters.Messages;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace OpenVkNetApi.Builders
{
    /// <summary>
    /// Provides a fluent API for constructing and sending messages
    /// through the <c>messages.send</c> method of the OpenVK API.
    /// </summary>
    /// <remarks>
    /// This builder allows setting recipient information, message text,
    /// attachments, and uploading photos before sending the message.
    /// </remarks>
    public sealed class MessageBuilder
    {
        /// <summary>
        /// Provides access to the messages API methods.
        /// </summary>
        private readonly Messages _messages;

        /// <summary>
        /// Provides access to photo upload methods.
        /// </summary>
        private readonly Photos _photosApi;

        /// <summary>
        /// The target user identifier.
        /// </summary>
        private long? _userId;

        /// <summary>
        /// The target peer identifier.
        /// </summary>
        private long? _peerId;

        /// <summary>
        /// The message text content.
        /// </summary>
        private string _message = "";

        /// <summary>
        /// A collection of attachment strings formatted for API usage.
        /// </summary>
        private readonly List<string> _attachments = new List<string>();

        /// <summary>
        /// A collection of photos pending upload.
        /// </summary>
        private readonly List<PendingPhoto> _photos = new List<PendingPhoto>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MessageBuilder"/> class.
        /// </summary>
        /// <param name="messages">An instance of the messages API methods.</param>
        /// <param name="photosApi">An instance of the photos API methods.</param>
        internal MessageBuilder(Messages messages, Photos photosApi)
        {
            _messages = messages ?? throw new ArgumentNullException(nameof(messages));
            _photosApi = photosApi ?? throw new ArgumentNullException(nameof(photosApi));
        }

        /// <summary>
        /// Specifies the recipient by user identifier.
        /// </summary>
        /// <param name="userId">The identifier of the target user.</param>
        /// <returns>The current <see cref="MessageBuilder"/> instance.</returns>
        public MessageBuilder ToUser(long userId)
        {
            _userId = userId;
            _peerId = null;
            return this;
        }

        /// <summary>
        /// Specifies the recipient by peer identifier.
        /// </summary>
        /// <param name="peerId">
        /// The peer identifier (user, chat or community).
        /// </param>
        /// <returns>The current <see cref="MessageBuilder"/> instance.</returns>
        public MessageBuilder ToPeer(long peerId)
        {
            _peerId = peerId;
            _userId = null;
            return this;
        }

        /// <summary>
        /// Sets the message text.
        /// </summary>
        /// <param name="message">The text content of the message.</param>
        /// <returns>The current <see cref="MessageBuilder"/> instance.</returns>
        public MessageBuilder WithText(string message)
        {
            _message = message;
            return this;
        }

        /// <summary>
        /// Adds a photo that will be uploaded and attached to the message.
        /// </summary>
        /// <param name="stream">The stream containing photo data.</param>
        /// <param name="fileName">The file name of the photo.</param>
        /// <returns>The current <see cref="MessageBuilder"/> instance.</returns>
        public MessageBuilder AddPhoto(Stream stream, string fileName)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            _photos.Add(new PendingPhoto(stream, fileName));
            return this;
        }

        /// <summary>
        /// Attaches an already uploaded media object.
        /// </summary>
        /// <param name="type">
        /// The media type (for example: photo, video, audio, doc, sticker).
        /// </param>
        /// <param name="ownerId">The owner identifier of the media.</param>
        /// <param name="mediaId">The identifier of the media object.</param>
        /// <returns>The current <see cref="MessageBuilder"/> instance.</returns>
        public MessageBuilder Attach(string type, long ownerId, long mediaId)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Attachment type is required.", nameof(type));

            _attachments.Add(string.Format(CultureInfo.InvariantCulture, "{0}{1}_{2}", type.Trim(), ownerId, mediaId));
            return this;
        }

        /// <summary>
        /// Uploads pending photos (if any) and sends the constructed message.
        /// </summary>
        /// <param name="ct">
        /// A cancellation token that can be used to cancel the operation.
        /// </param>
        /// <returns>
        /// A list of identifiers of the sent messages.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if no recipient has been specified.
        /// </exception>
        public async Task<List<long>> SendAsync(CancellationToken ct = default)
        {
            if (!_userId.HasValue && !_peerId.HasValue)
                throw new InvalidOperationException("Recipient is not specified.");

            long targetPeerId = _peerId ?? _userId ?? 0;

            while (_photos.Count > 0)
            {
                var photo = _photos[0];
                var uploaded = await _photosApi
                    .UploadMessagesPhotoAsync(photo.Stream, photo.FileName, peerId: targetPeerId, ct: ct);
                _photos.RemoveAt(0);

                if (uploaded != null)
                {
                    foreach (var p in uploaded)
                    {
                        string attachment = string.IsNullOrEmpty(p.AccessKey)
                            ? string.Format(CultureInfo.InvariantCulture, "photo{0}_{1}", p.OwnerId, p.Id)
                            : string.Format(CultureInfo.InvariantCulture, "photo{0}_{1}_{2}", p.OwnerId, p.Id, p.AccessKey);
                        _attachments.Add(attachment);
                    }
                }
            }

            var sendParams = new MessagesSendParams
            {
                UserId = _userId,
                PeerId = _peerId,
                Message = _message,
                Attachment = _attachments.Count > 0
                    ? string.Join(",", _attachments)
                    : ""
            };

            return await _messages.SendAsync(sendParams, ct);
        }
    }
}
