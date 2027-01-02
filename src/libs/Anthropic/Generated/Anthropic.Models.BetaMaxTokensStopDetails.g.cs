
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The response reached `max_tokens`.
    /// </summary>
    public sealed partial class BetaMaxTokensStopDetails
    {
        /// <summary>
        /// Whether this stop has a token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resumption")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaStopDetailsResumptionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaStopDetailsResumption Resumption { get; set; }

        /// <summary>
        /// Default Value: max_tokens
        /// </summary>
        /// <default>"max_tokens"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "max_tokens";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMaxTokensStopDetails" /> class.
        /// </summary>
        /// <param name="resumption">
        /// Whether this stop has a token.
        /// </param>
        /// <param name="type">
        /// Default Value: max_tokens
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaMaxTokensStopDetails(
            global::Anthropic.BetaStopDetailsResumption resumption,
            string type = "max_tokens")
        {
            this.Resumption = resumption;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMaxTokensStopDetails" /> class.
        /// </summary>
        public BetaMaxTokensStopDetails()
        {
        }

    }
}