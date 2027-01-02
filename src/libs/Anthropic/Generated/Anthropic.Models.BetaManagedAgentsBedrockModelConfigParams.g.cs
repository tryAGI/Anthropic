
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An object that defines additional configuration control over model use<br/>
    /// Example: {"id":"us.anthropic.claude-sonnet-5-5"}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockModelConfigParams
    {
        /// <summary>
        /// The inference profile ID of the model, such as `us.anthropic.claude-sonnet-5-5`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// How hard Claude works on each inference call. Accepts a bare level string (`"high"`) or `{"type": "high"}`. When omitted, the model's default level applies, if the model has one. An agent update that omits it and sends the stored model ID keeps the stored level, if the model still accepts that level.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        public global::Anthropic.BetaManagedAgentsEffortParams? Effort { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockModelConfigParams" /> class.
        /// </summary>
        /// <param name="id">
        /// The inference profile ID of the model, such as `us.anthropic.claude-sonnet-5-5`.
        /// </param>
        /// <param name="effort">
        /// How hard Claude works on each inference call. Accepts a bare level string (`"high"`) or `{"type": "high"}`. When omitted, the model's default level applies, if the model has one. An agent update that omits it and sends the stored model ID keeps the stored level, if the model still accepts that level.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockModelConfigParams(
            string id,
            global::Anthropic.BetaManagedAgentsEffortParams? effort)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Effort = effort;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockModelConfigParams" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockModelConfigParams()
        {
        }

    }
}