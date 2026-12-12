
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The attestation was recorded without saying how it was established.
    /// </summary>
    public sealed partial class BetaUserProfilePolicyAttestationUnspecified
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"unspecified"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "unspecified";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfilePolicyAttestationUnspecified" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaUserProfilePolicyAttestationUnspecified(
            string type = "unspecified")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfilePolicyAttestationUnspecified" /> class.
        /// </summary>
        public BetaUserProfilePolicyAttestationUnspecified()
        {
        }

    }
}