
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Policy attestations to record on the new profile, keyed by attestation key (for example `efs_edc_20261119`). Each value says how the platform established the attestation. A key sent with `null` records nothing. Keys must be attestation keys that Anthropic has published; any other key is rejected. Needs the `platform-efs-attestation-2026-11-05` beta header, and only platforms that Anthropic has approved for this can send it.
    /// </summary>
    public sealed partial class BetaCreateUserProfileRequestPolicyAttestations
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}