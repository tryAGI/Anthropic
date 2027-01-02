
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaClaudeTagCreateBundleDomainRequestBody
    {
        /// <summary>
        /// The requests to cover.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaClaudeTagBundleDomainMatchParam Match { get; set; }

        /// <summary>
        /// What happens to those requests.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaClaudeTagBundleDomainActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaClaudeTagBundleDomainAction Action { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagCreateBundleDomainRequestBody" /> class.
        /// </summary>
        /// <param name="match">
        /// The requests to cover.
        /// </param>
        /// <param name="action">
        /// What happens to those requests.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagCreateBundleDomainRequestBody(
            global::Anthropic.BetaClaudeTagBundleDomainMatchParam match,
            global::Anthropic.BetaClaudeTagBundleDomainAction action)
        {
            this.Match = match ?? throw new global::System.ArgumentNullException(nameof(match));
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagCreateBundleDomainRequestBody" /> class.
        /// </summary>
        public BetaClaudeTagCreateBundleDomainRequestBody()
        {
        }

    }
}