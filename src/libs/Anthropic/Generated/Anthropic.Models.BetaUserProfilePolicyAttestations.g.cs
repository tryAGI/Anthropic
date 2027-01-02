
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Policy attestations recorded on this profile, keyed by attestation key (for example `efs_edc_20261119`). Each value says how the platform established the attestation. Send the `platform-efs-attestation-2026-11-05` beta header to read these; without that header this can be `{}` whatever the profile holds.
    /// </summary>
    public sealed partial class BetaUserProfilePolicyAttestations
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}