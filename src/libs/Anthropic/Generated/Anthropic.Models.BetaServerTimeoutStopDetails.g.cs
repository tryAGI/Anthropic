
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The response reached the server timeout.
    /// </summary>
    public sealed partial class BetaServerTimeoutStopDetails
    {
        /// <summary>
        /// Whether this stop has a token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resumption")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaStopDetailsResumptionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaStopDetailsResumption Resumption { get; set; }

        /// <summary>
        /// Default Value: server_timeout
        /// </summary>
        /// <default>"server_timeout"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "server_timeout";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaServerTimeoutStopDetails" /> class.
        /// </summary>
        /// <param name="resumption">
        /// Whether this stop has a token.
        /// </param>
        /// <param name="type">
        /// Default Value: server_timeout
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaServerTimeoutStopDetails(
            global::Anthropic.BetaStopDetailsResumption resumption,
            string type = "server_timeout")
        {
            this.Resumption = resumption;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaServerTimeoutStopDetails" /> class.
        /// </summary>
        public BetaServerTimeoutStopDetails()
        {
        }

    }
}