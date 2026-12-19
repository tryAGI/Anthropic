
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The platform found the end customer in a version of the attestation key's eligibility list.
    /// </summary>
    public sealed partial class BetaUserProfilePolicyAttestationListMatch
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"list"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "list";

        /// <summary>
        /// ID of the version of the attestation key's eligibility list in which the platform found the end customer, prefixed `elst_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eligibility_list_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EligibilityListId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfilePolicyAttestationListMatch" /> class.
        /// </summary>
        /// <param name="eligibilityListId">
        /// ID of the version of the attestation key's eligibility list in which the platform found the end customer, prefixed `elst_`.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaUserProfilePolicyAttestationListMatch(
            string eligibilityListId,
            string type = "list")
        {
            this.Type = type;
            this.EligibilityListId = eligibilityListId ?? throw new global::System.ArgumentNullException(nameof(eligibilityListId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfilePolicyAttestationListMatch" /> class.
        /// </summary>
        public BetaUserProfilePolicyAttestationListMatch()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaUserProfilePolicyAttestationListMatch"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaUserProfilePolicyAttestationListMatch FromEligibilityListId(string eligibilityListId)
        {
            return new BetaUserProfilePolicyAttestationListMatch
            {
                EligibilityListId = eligibilityListId,
            };
        }

    }
}