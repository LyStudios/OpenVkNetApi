using Newtonsoft.Json;
using OpenVkNetApi.Models.Users;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Account
{
    /// <summary>
    /// Represents the response from <c>account.getProfileInfo</c>.
    /// Used in <see cref="OpenVkNetApi.Methods.Account.GetProfileInfoAsync"/>.
    /// Contains detailed information about a user's profile.
    /// </summary>
    public class ProfileInfo : UserCommon
    {
        /// <summary>
        /// Indicates if this is a service account.
        /// </summary>
        [JsonProperty("is_service_account")]
        public bool? IsServiceAccount { get; set; }

        /// <summary>
        /// Indicates if the profile is verified.
        /// </summary>
        [JsonProperty("is_verified")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsVerified { get; set; }

        /// <summary>
        /// Indicates if the profile is verified when returned inside wall profiles (<c>verified</c>).
        /// </summary>
        [JsonProperty("verified")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? Verified { get; set; }

        /// <summary>
        /// The verification status message.
        /// </summary>
        [JsonProperty("verification_status")]
        public string VerificationStatus { get; set; }

        /// <summary>Indicates whether the current user can create custom sticker packs.</summary>
        [JsonProperty("can_create_stickers")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanCreateStickers { get; set; }

        /// <summary>User's maiden name.</summary>
        [JsonProperty("maiden_name")]
        public string MaidenName { get; set; }

        /// <summary>
        /// The user's home town.
        /// </summary>
        [JsonProperty("home_town")]
        public string HomeTown { get; set; }

        /// <summary>The user's country object.</summary>
        [JsonProperty("country")]
        public Country Country { get; set; }

        /// <summary>The user's city object.</summary>
        [JsonProperty("city")]
        public City City { get; set; }

        /// <summary>
        /// The user's phone number.
        /// </summary>
        [JsonProperty("phone")]
        public string Phone { get; set; }

        /// <summary>
        /// The user's relationship status.
        /// </summary>
        [JsonProperty("relation")]
        public int? Relation { get; set; }

        /// <summary>Relationship partner profile, if set.</summary>
        [JsonProperty("relation_partner")]
        public User RelationPartner { get; set; }

        /// <summary>Pending name change request, if any.</summary>
        [JsonProperty("name_request")]
        public AccountNameRequest NameRequest { get; set; }

        /// <summary>Indicates if the profile is closed (populated when returned in wall profiles).</summary>
        [JsonProperty("is_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsClosed { get; set; }

        /// <summary>Indicates if the current user can access the closed profile.</summary>
        [JsonProperty("can_access_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanAccessClosed { get; set; }

        /// <summary>Deactivation reason string, or <c>null</c> for active accounts.</summary>
        [JsonProperty("deactivated")]
        [JsonConverter(typeof(DeactivatedConverter))]
        public string Deactivated { get; set; }

        /// <summary>Indicates if the user is currently online.</summary>
        [JsonProperty("online")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? Online { get; set; }

        /// <summary>Indicates if the user is online from a mobile device.</summary>
        [JsonProperty("online_mobile")]
        public int? OnlineMobile { get; set; }

        /// <summary>Base profile photo URL emitted by OpenVK.</summary>
        [JsonProperty("photo_base")]
        public string PhotoBase { get; set; }

        /// <summary>
        /// The audio file set as the user's status.
        /// </summary>
        [JsonProperty("audio_status")]
        public Audio.Audio AudioStatus { get; set; }
    }
}
