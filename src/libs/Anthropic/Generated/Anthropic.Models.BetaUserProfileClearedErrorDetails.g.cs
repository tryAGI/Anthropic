
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An earlier delete of a user profile removed it from the Workspace, and a user profile can't be attached to that Workspace again. Create a new Workspace for the user profile.
    /// </summary>
    public sealed partial class BetaUserProfileClearedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user_profile_cleared"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "user_profile_cleared";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfileClearedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaUserProfileClearedErrorDetails(
            string errorCode = "user_profile_cleared")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfileClearedErrorDetails" /> class.
        /// </summary>
        public BetaUserProfileClearedErrorDetails()
        {
        }

    }
}