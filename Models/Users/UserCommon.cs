using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Users
{
    /// <summary>
    /// Represents common user profile information.
    /// </summary>
    public class UserCommon : UserBase
    {
        /// <summary>
        /// The user's nickname.
        /// </summary>
        [JsonProperty("nickname")]
        public string Nickname { get; set; }

        /// <summary>
        /// The user's screen name (short address).
        /// </summary>
        [JsonProperty("screen_name")]
        public string ScreenName { get; set; }

        /// <summary>
        /// The user's gender (1 for female, 2 for male, 0 for unspecified).
        /// </summary>
        [JsonProperty("sex")]
        public int? Sex { get; set; }

        /// <summary>
        /// The user's birth date.
        /// </summary>
        [JsonProperty("bdate")]
        public string Bdate { get; set; }

        /// <summary>
        /// The visibility of the user's birth date.
        /// </summary>
        [JsonProperty("bdate_visibility")]
        public int? BdateVisibility { get; set; }

        /// <summary>
        /// The user's status message.
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; }

        /// <summary>
        /// URL of the 200x200px profile photo.
        /// </summary>
        [JsonProperty("photo_200")]
        public string Photo200 { get; set; }

        /// <summary>
        /// URL of the 50x50px profile photo.
        /// </summary>
        [JsonProperty("photo_50")]
        public string Photo50 { get; set; }

        /// <summary>
        /// URL of the 100x100px profile photo.
        /// </summary>
        [JsonProperty("photo_100")]
        public string Photo100 { get; set; }

        /// <summary>
        /// URL of the general profile photo.
        /// </summary>
        [JsonProperty("photo")]
        public string Photo { get; set; }

        /// <summary>
        /// Legacy alias of <see cref="Photo50"/> emitted by OpenVK.
        /// </summary>
        [JsonProperty("photo_rec")]
        public string PhotoRec { get; set; }

        /// <summary>
        /// Legacy alias of <see cref="Photo100"/> emitted by OpenVK.
        /// </summary>
        [JsonProperty("photo_medium")]
        public string PhotoMedium { get; set; }

        /// <summary>
        /// URL of the medium-sized profile photo.
        /// </summary>
        [JsonProperty("photo_medium_rec")]
        public string PhotoMediumRec { get; set; }

        /// <summary>
        /// Legacy alias of <see cref="Photo200"/> emitted by OpenVK.
        /// </summary>
        [JsonProperty("photo_big")]
        public string PhotoBig { get; set; }

        /// <summary>First name in nominative case.</summary>
        [JsonProperty("first_name_nom")]
        public string FirstNameNom { get; set; }

        /// <summary>Last name in nominative case.</summary>
        [JsonProperty("last_name_nom")]
        public string LastNameNom { get; set; }

        /// <summary>
        /// First name in genitive case.
        /// </summary>
        [JsonProperty("first_name_gen")]
        public string FirstNameGen { get; set; }

        /// <summary>
        /// Last name in genitive case.
        /// </summary>
        [JsonProperty("last_name_gen")]
        public string LastNameGen { get; set; }

        /// <summary>First name in dative case.</summary>
        [JsonProperty("first_name_dat")]
        public string FirstNameDat { get; set; }

        /// <summary>Last name in dative case.</summary>
        [JsonProperty("last_name_dat")]
        public string LastNameDat { get; set; }

        /// <summary>First name in accusative case.</summary>
        [JsonProperty("first_name_acc")]
        public string FirstNameAcc { get; set; }

        /// <summary>Last name in accusative case.</summary>
        [JsonProperty("last_name_acc")]
        public string LastNameAcc { get; set; }

        /// <summary>First name in instrumental case.</summary>
        [JsonProperty("first_name_ins")]
        public string FirstNameIns { get; set; }

        /// <summary>Last name in instrumental case.</summary>
        [JsonProperty("last_name_ins")]
        public string LastNameIns { get; set; }

        /// <summary>First name in prepositional case.</summary>
        [JsonProperty("first_name_abl")]
        public string FirstNameAbl { get; set; }

        /// <summary>Last name in prepositional case.</summary>
        [JsonProperty("last_name_abl")]
        public string LastNameAbl { get; set; }

        /// <summary>
        /// Audio track broadcast as status.
        /// </summary>
        [JsonProperty("status_audio")]
        public Audio.Audio StatusAudio { get; set; }
    }
}
