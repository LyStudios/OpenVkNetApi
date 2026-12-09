using OpenVkNetApi.Models;

namespace OpenVkNetApi.Models.Attachments
{
    /// <summary>
    /// Represents a wall post attachment (<c>type = "wall"</c>).
    /// </summary>
    public sealed class WallAttachment : Attachment
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WallAttachment"/> class.
        /// </summary>
        public WallAttachment()
        {
            Type = "wall";
        }

        /// <summary>
        /// Gets or sets the attached wall post.
        /// </summary>
        public Post Wall { get; set; }
    }
}
