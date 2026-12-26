
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One version of an eligibility list: the organizations that Anthropic has determined meet the definition in one of its policies. Each version is complete, is one file, and never changes.<br/>
    /// Example: {"type":"eligibility_list","id":"elst_011CZkZEw1jJdr7oATSiWoB2","policy":"efs_edc_20261119","file":{"size_bytes":5641440,"sha256":"9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08"},"created_at":"2026-11-20T17:00:00Z"}
    /// </summary>
    public sealed partial class BetaEligibilityList
    {
        /// <summary>
        /// Object type. Always `eligibility_list`.
        /// </summary>
        /// <default>"eligibility_list"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "eligibility_list";

        /// <summary>
        /// Unique identifier for this version, prefixed `elst_`. Each version of a list has a new one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The policy attestation key that names this version's list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Policy { get; set; }

        /// <summary>
        /// The length and hash of this version's file, for checking a downloaded copy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaEligibilityListFile File { get; set; }

        /// <summary>
        /// When Anthropic published this version, in RFC 3339 format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEligibilityList" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this version, prefixed `elst_`. Each version of a list has a new one.
        /// </param>
        /// <param name="policy">
        /// The policy attestation key that names this version's list.
        /// </param>
        /// <param name="file">
        /// The length and hash of this version's file, for checking a downloaded copy.
        /// </param>
        /// <param name="createdAt">
        /// When Anthropic published this version, in RFC 3339 format.
        /// </param>
        /// <param name="type">
        /// Object type. Always `eligibility_list`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaEligibilityList(
            string id,
            string policy,
            global::Anthropic.BetaEligibilityListFile file,
            global::System.DateTime createdAt,
            string type = "eligibility_list")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Policy = policy ?? throw new global::System.ArgumentNullException(nameof(policy));
            this.File = file ?? throw new global::System.ArgumentNullException(nameof(file));
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEligibilityList" /> class.
        /// </summary>
        public BetaEligibilityList()
        {
        }

    }
}