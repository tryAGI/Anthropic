
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The GitHub repositories a Bundle grants Claude write access or read-only access to.<br/>
    /// Example: {"type":"bundle_repositories","bundle_id":"capp_011CZkZjLP1cWxj5EtMmdgbq","repositories":["acme/api","acme-labs/*"],"read_only_repositories":["acme/docs"]}
    /// </summary>
    public sealed partial class BetaClaudeTagBundleRepositories
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bundle_repositories"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bundle_repositories";

        /// <summary>
        /// The Bundle's identifier, starting with `capp_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BundleId { get; set; }

        /// <summary>
        /// The repositories with write access. Entries of the form `owner/repo`, or `owner/*` for every repository Claude's GitHub App reaches in that GitHub organization, with `host/` in front on a GitHub Enterprise host. Each is spelled as GitHub spells it now, and the list is sorted by code point after lowercasing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repositories")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Repositories { get; set; }

        /// <summary>
        /// The repositories with read-only access, spelled and sorted like `repositories`. A repository with write access is only in `repositories`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("read_only_repositories")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ReadOnlyRepositories { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleRepositories" /> class.
        /// </summary>
        /// <param name="bundleId">
        /// The Bundle's identifier, starting with `capp_`.
        /// </param>
        /// <param name="repositories">
        /// The repositories with write access. Entries of the form `owner/repo`, or `owner/*` for every repository Claude's GitHub App reaches in that GitHub organization, with `host/` in front on a GitHub Enterprise host. Each is spelled as GitHub spells it now, and the list is sorted by code point after lowercasing.
        /// </param>
        /// <param name="readOnlyRepositories">
        /// The repositories with read-only access, spelled and sorted like `repositories`. A repository with write access is only in `repositories`.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleRepositories(
            string bundleId,
            global::System.Collections.Generic.IList<string> repositories,
            global::System.Collections.Generic.IList<string> readOnlyRepositories,
            string type = "bundle_repositories")
        {
            this.Type = type;
            this.BundleId = bundleId ?? throw new global::System.ArgumentNullException(nameof(bundleId));
            this.Repositories = repositories ?? throw new global::System.ArgumentNullException(nameof(repositories));
            this.ReadOnlyRepositories = readOnlyRepositories ?? throw new global::System.ArgumentNullException(nameof(readOnlyRepositories));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleRepositories" /> class.
        /// </summary>
        public BetaClaudeTagBundleRepositories()
        {
        }

    }
}