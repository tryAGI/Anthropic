
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A network rule of a Bundle. It allows or blocks requests in the sessions that can use the Bundle.<br/>
    /// Example: {"type":"bundle_domain","id":"apr_01SvpyRQK3nN6eH9uhRA7n1q","bundle_id":"capp_011CZkZjLP1cWxj5EtMmdgbq","match":{"hosts":["example.com"],"ports":[443],"methods":["GET","HEAD","OPTIONS"],"path_patterns":["^/docs(/|$)"],"condition":null},"action":{"type":"allow"},"read_only":false,"created_at":"2026-12-01T17:00:00Z","updated_at":"2026-12-01T17:00:00Z"}
    /// </summary>
    public sealed partial class BetaClaudeTagBundleDomain
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bundle_domain"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bundle_domain";

        /// <summary>
        /// The Bundle Domain's identifier. Starts with `apr_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The Bundle's identifier. Starts with `capp_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BundleId { get; set; }

        /// <summary>
        /// The requests it covers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaClaudeTagBundleDomainMatch Match { get; set; }

        /// <summary>
        /// What happens to those requests.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaClaudeTagBundleDomainActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaClaudeTagBundleDomainAction Action { get; set; }

        /// <summary>
        /// True when this API cannot update or delete the Bundle Domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("read_only")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ReadOnly { get; set; }

        /// <summary>
        /// Time the Bundle Domain was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Time of the last change to the Bundle Domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomain" /> class.
        /// </summary>
        /// <param name="id">
        /// The Bundle Domain's identifier. Starts with `apr_`.
        /// </param>
        /// <param name="bundleId">
        /// The Bundle's identifier. Starts with `capp_`.
        /// </param>
        /// <param name="match">
        /// The requests it covers.
        /// </param>
        /// <param name="action">
        /// What happens to those requests.
        /// </param>
        /// <param name="readOnly">
        /// True when this API cannot update or delete the Bundle Domain.
        /// </param>
        /// <param name="createdAt">
        /// Time the Bundle Domain was created.
        /// </param>
        /// <param name="updatedAt">
        /// Time of the last change to the Bundle Domain.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleDomain(
            string id,
            string bundleId,
            global::Anthropic.BetaClaudeTagBundleDomainMatch match,
            global::Anthropic.BetaClaudeTagBundleDomainAction action,
            bool readOnly,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string type = "bundle_domain")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.BundleId = bundleId ?? throw new global::System.ArgumentNullException(nameof(bundleId));
            this.Match = match ?? throw new global::System.ArgumentNullException(nameof(match));
            this.Action = action;
            this.ReadOnly = readOnly;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomain" /> class.
        /// </summary>
        public BetaClaudeTagBundleDomain()
        {
        }

    }
}