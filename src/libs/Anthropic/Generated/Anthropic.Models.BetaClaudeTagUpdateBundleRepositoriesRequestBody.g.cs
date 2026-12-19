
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
        /// The whole list of repositories with read-only access. Each entry the update adds has the form `owner/repo`. Order and letter case are ignored. At most 1,000 distinct entries when the update adds one. Null or an empty list clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("read_only_repositories")]
        public global::System.Collections.Generic.IList<string>? ReadOnlyRepositories { get; set; }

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
        /// <param name="readOnlyRepositories">
        /// The whole list of repositories with read-only access. Each entry the update adds has the form `owner/repo`. Order and letter case are ignored. At most 1,000 distinct entries when the update adds one. Null or an empty list clears it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagUpdateBundleRepositoriesRequestBody(
            global::System.Collections.Generic.IList<string>? repositories,
            global::System.Collections.Generic.IList<string>? readOnlyRepositories)
        {
            this.Repositories = repositories;
            this.ReadOnlyRepositories = readOnlyRepositories;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundleRepositoriesRequestBody" /> class.
        /// </summary>
        public BetaClaudeTagUpdateBundleRepositoriesRequestBody()
        {
        }

    }
}