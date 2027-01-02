
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request adds and removes more ranges than one request can. Make the change over several requests.
    /// </summary>
    public sealed partial class BetaIpAllowlistTooManyChangesErrorDetails
    {
        /// <summary>
        /// The number of ranges the request adds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("added")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Added { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_too_many_changes"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_too_many_changes";

        /// <summary>
        /// The most changes one request can make.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_changes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxChanges { get; set; }

        /// <summary>
        /// The number of ranges the request removes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("removed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Removed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistTooManyChangesErrorDetails" /> class.
        /// </summary>
        /// <param name="added">
        /// The number of ranges the request adds.
        /// </param>
        /// <param name="maxChanges">
        /// The most changes one request can make.
        /// </param>
        /// <param name="removed">
        /// The number of ranges the request removes.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistTooManyChangesErrorDetails(
            int added,
            int maxChanges,
            int removed,
            string errorCode = "ip_allowlist_too_many_changes")
        {
            this.Added = added;
            this.ErrorCode = errorCode;
            this.MaxChanges = maxChanges;
            this.Removed = removed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistTooManyChangesErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistTooManyChangesErrorDetails()
        {
        }

    }
}