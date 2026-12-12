
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaClaudeTagUpdateBundleRepositoriesRequestBody
    {
        /// <summary>
        /// The whole list, in the forms a read returns. Order and letter case are ignored. At most 1,000 distinct entries when the update adds one. Null or an empty list clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repositories")]
        public global::System.Collections.Generic.IList<string>? Repositories { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundleRepositoriesRequestBody" /> class.
        /// </summary>
        /// <param name="repositories">
        /// The whole list, in the forms a read returns. Order and letter case are ignored. At most 1,000 distinct entries when the update adds one. Null or an empty list clears it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagUpdateBundleRepositoriesRequestBody(
            global::System.Collections.Generic.IList<string>? repositories)
        {
            this.Repositories = repositories;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundleRepositoriesRequestBody" /> class.
        /// </summary>
        public BetaClaudeTagUpdateBundleRepositoriesRequestBody()
        {
        }

    }
}