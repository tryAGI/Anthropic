
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The platform itself applied the definition in the attestation key's policy. Only platforms that Anthropic has approved to apply the definition themselves may use this type. Others use `list`.
    /// </summary>
    public sealed partial class BetaUserProfilePolicyAttestationDefinition
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"policy"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "policy";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfilePolicyAttestationDefinition" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaUserProfilePolicyAttestationDefinition(
            string type = "policy")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUserProfilePolicyAttestationDefinition" /> class.
        /// </summary>
        public BetaUserProfilePolicyAttestationDefinition()
        {
        }

    }
}