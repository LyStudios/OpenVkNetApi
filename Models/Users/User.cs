using Newtonsoft.Json;
using OpenVkNetApi.Utils;
using System.Collections.Generic;

namespace OpenVkNetApi.Models.Users
{
    /// <summary>
    /// Represents a full user profile.
    /// </summary>
    public class User : UserCommon
    {
        /// <summary>
        /// Indicates if the user's profile is closed.
        /// </summary>
        [JsonProperty("is_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsClosed { get; set; }

        /// <summary>
        /// Indicates if the current user can access the closed profile.
        /// </summary>
        [JsonProperty("can_access_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanAccessClosed { get; set; }

        /// <summary>
        /// A string indicating if the account is deactivated (e.g., "deleted", "banned"), or <c>null</c> for active users.
        /// </summary>
        [JsonProperty("deactivated")]
        [JsonConverter(typeof(DeactivatedConverter))]
        public string Deactivated { get; set; }

        /// <summary>
        /// Reason for account ban if deactivated is "banned".
        /// </summary>
        [JsonProperty("ban_reason")]
        public string BanReason { get; set; }

        /// <summary>
        /// Indicates if the user is currently online.
        /// </summary>
        [JsonProperty("online")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? Online { get; set; }

        /// <summary>
        /// Indicates if the user is online from a mobile device (1 if true).
        /// </summary>
        [JsonProperty("online_mobile")]
        public int? OnlineMobile { get; set; }

        /// <summary>
        /// Indicates if the user's profile is verified.
        /// </summary>
        [JsonProperty("verified")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? Verified { get; set; }

        /// <summary>
        /// Indicates if the user has a profile photo.
        /// </summary>
        [JsonProperty("has_photo")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? HasPhoto { get; set; }

        /// <summary>
        /// The user's city.
        /// </summary>
        [JsonProperty("city")]
        public City City { get; set; }

        /// <summary>
        /// The user's country.
        /// </summary>
        [JsonProperty("country")]
        public Country Country { get; set; }

        /// <summary>
        /// The "About Me" section of the user's profile.
        /// </summary>
        [JsonProperty("about")]
        public string About { get; set; }

        /// <summary>
        /// The user's interests.
        /// </summary>
        [JsonProperty("interests")]
        public string Interests { get; set; }

        /// <summary>
        /// The user's favorite music.
        /// </summary>
        [JsonProperty("music")]
        public string Music { get; set; }

        /// <summary>
        /// The user's favorite movies.
        /// </summary>
        [JsonProperty("movies")]
        public string Movies { get; set; }

        /// <summary>
        /// The user's favorite TV shows.
        /// </summary>
        [JsonProperty("tv")]
        public string Tv { get; set; }

        /// <summary>
        /// The user's favorite books.
        /// </summary>
        [JsonProperty("books")]
        public string Books { get; set; }

        /// <summary>
        /// The user's favorite quotes.
        /// </summary>
        [JsonProperty("quotes")]
        public string Quotes { get; set; }

        /// <summary>
        /// The user's favorite games.
        /// </summary>
        [JsonProperty("games")]
        public string Games { get; set; }

        /// <summary>
        /// The user's Telegram username.
        /// </summary>
        [JsonProperty("telegram")]
        public string Telegram { get; set; }

        /// <summary>
        /// The user's email address.
        /// </summary>
        [JsonProperty("email")]
        public string Email { get; set; }

        /// <summary>
        /// The user's rating.
        /// </summary>
        [JsonProperty("rating")]
        public int? Rating { get; set; }

        /// <summary>
        /// The friendship status with the current user.
        /// </summary>
        [JsonProperty("friend_status")]
        public int? FriendStatus { get; set; }

        /// <summary>
        /// Information about when the user was last seen online.
        /// </summary>
        [JsonProperty("last_seen")]
        public LastSeen LastSeen { get; set; }

        /// <summary>
        /// Various counters for the user (e.g., friends, followers).
        /// </summary>
        [JsonProperty("counters")]
        public Counters Counters { get; set; }

        /// <summary>
        /// URL of the original 200px profile photo.
        /// </summary>
        [JsonProperty("photo_200_orig")]
        public string Photo200Orig { get; set; }

        /// <summary>
        /// URL of the original 400px profile photo.
        /// </summary>
        [JsonProperty("photo_400_orig")]
        public string Photo400Orig { get; set; }

        /// <summary>
        /// URL of the maximum size profile photo.
        /// </summary>
        [JsonProperty("photo_max")]
        public string PhotoMax { get; set; }

        /// <summary>
        /// URL of the maximum size original profile photo.
        /// </summary>
        [JsonProperty("photo_max_orig")]
        public string PhotoMaxOrig { get; set; }

        /// <summary>
        /// The user's profile background.
        /// </summary>
        [JsonProperty("background")]
        public List<string> Background { get; set; }

        /// <summary>
        /// A list of custom fields in the user's profile.
        /// </summary>
        [JsonProperty("custom_fields")]
        public List<CustomField> CustomFields { get; set; }

        /// <summary>
        /// The user's GUID.
        /// </summary>
        [JsonProperty("guid")]
        public string Guid { get; set; }

        /// <summary>
        /// The user's registration date in Unix time.
        /// </summary>
        [JsonProperty("reg_date")]
        public long? RegDate { get; set; }

        /// <summary>
        /// Indicates if the user's account is deactivated.
        /// </summary>
        [JsonProperty("is_dead")]
        public bool? IsDead { get; set; }

        /// <summary>
        /// Indicates if the user is blacklisted.
        /// </summary>
        [JsonProperty("blacklisted")]
        public bool? Blacklisted { get; set; }

        /// <summary>
        /// Indicates if the user is blacklisted by the current user.
        /// </summary>
        [JsonProperty("blacklisted_by_me")]
        public bool? BlacklistedByMe { get; set; }

        /// <summary>
        /// The positive numeric ID of the user.
        /// </summary>
        [JsonProperty("real_id")]
        public long? RealId { get; set; }

        /// <summary>
        /// Indicates if the user is a follower of the current user.
        /// </summary>
        [JsonProperty("follower")]
        public bool? Follower { get; set; }

        /// <summary>
        /// ID of the user's main profile photo.
        /// </summary>
        [JsonProperty("photo_id")]
        public string PhotoId { get; set; }

        /// <summary>
        /// Pretty photo ID with access key (<c>photo_pid</c>) emitted by OpenVK when <c>photo_id</c> is requested.
        /// </summary>
        [JsonProperty("photo_pid")]
        public string PhotoPid { get; set; }

        /// <summary>
        /// Base URL of the user's profile photo emitted by OpenVK.
        /// </summary>
        [JsonProperty("photo_base")]
        public string PhotoBase { get; set; }

        /// <summary>Relationship status code.</summary>
        [JsonProperty("relation")]
        public int? Relation { get; set; }

        /// <summary>Identifier of the user's relationship partner, when specified.</summary>
        [JsonProperty("relation_partner_id")]
        public long? RelationPartnerId { get; set; }

        /// <summary>First name of the user's relationship partner, when specified.</summary>
        [JsonProperty("relation_partner_first_name")]
        public string RelationPartnerFirstName { get; set; }

        /// <summary>Last name of the user's relationship partner, when specified.</summary>
        [JsonProperty("relation_partner_last_name")]
        public string RelationPartnerLastName { get; set; }

        /// <summary>User's mobile phone number when <c>contacts</c> is requested.</summary>
        [JsonProperty("mobile_phone")]
        public string MobilePhone { get; set; }

        /// <summary>User's home phone number when <c>contacts</c> is requested.</summary>
        [JsonProperty("home_phone")]
        public string HomePhone { get; set; }

        /// <summary>University name when <c>education</c> is requested.</summary>
        [JsonProperty("university_name")]
        public string UniversityName { get; set; }

        /// <summary>Graduation year string when <c>education</c> is requested.</summary>
        [JsonProperty("graduation")]
        public string Graduation { get; set; }

        /// <summary>User's hometown when <c>home_town</c> is requested.</summary>
        [JsonProperty("home_town")]
        public string HomeTown { get; set; }

        /// <summary>Whether the current user can send private messages to this user.</summary>
        [JsonProperty("can_write_private_message")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanWritePrivateMessage { get; set; }

        /// <summary>Whether the current user can invite this user.</summary>
        [JsonProperty("can_invite")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanInvite { get; set; }

        /// <summary>Whether the current user can post on this user's wall.</summary>
        [JsonProperty("can_post")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanPost { get; set; }

        /// <summary>Whether the current user can view all posts on this user's wall.</summary>
        [JsonProperty("can_see_all_posts")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanSeeAllPosts { get; set; }

        /// <summary>Whether the current user can view this user's audio library.</summary>
        [JsonProperty("can_see_audio")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanSeeAudio { get; set; }

        /// <summary>Whether the current user can send a friend request to this user.</summary>
        [JsonProperty("can_send_friend_request")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanSendFriendRequest { get; set; }

        /// <summary>Whether this user is a friend of the current user.</summary>
        [JsonProperty("is_friend")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsFriend { get; set; }

        /// <summary>Phone string returned inside <c>auth.getExchangeTokensInfo</c> profiles.</summary>
        [JsonProperty("phone")]
        public string Phone { get; set; }

        /// <summary>Whether the account is banned (returned inside <c>auth.getExchangeTokensInfo</c>).</summary>
        [JsonProperty("is_banned")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsBanned { get; set; }

        /// <summary>Whether the account is permanently banned (returned inside <c>auth.getExchangeTokensInfo</c>).</summary>
        [JsonProperty("is_banned_forever")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsBannedForever { get; set; }

        /// <summary>Whether the account is flagged as celebrity (returned inside <c>auth.getExchangeTokensInfo</c>).</summary>
        [JsonProperty("is_celebrity")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsCelebrity { get; set; }

        /// <summary>Whether the account is deactivated (returned inside <c>auth.getExchangeTokensInfo</c>).</summary>
        [JsonProperty("is_deactivated")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsDeactivated { get; set; }

        /// <summary>Whether the account is verified (returned inside <c>auth.getExchangeTokensInfo</c>).</summary>
        [JsonProperty("is_verified")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsVerified { get; set; }

        /// <summary>Account security level returned inside <c>auth.getExchangeTokensInfo</c>.</summary>
        [JsonProperty("account_security_level")]
        public int? AccountSecurityLevel { get; set; }

        /// <summary>Age group indicator returned inside <c>auth.getExchangeTokensInfo</c>.</summary>
        [JsonProperty("age_group")]
        public int? AgeGroup { get; set; }

        /// <summary>
        /// Entity model type string (e.g. "user").
        /// </summary>
        [JsonProperty("model")]
        public string Model { get; set; }
    }
}
