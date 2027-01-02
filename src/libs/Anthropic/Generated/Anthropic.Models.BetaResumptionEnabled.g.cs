
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Pause the turn at a limit.
    /// </summary>
    public sealed partial class BetaResumptionEnabled
    {
        /// <summary>
        /// The token in `stop_details.resumption` of the response that this request continues.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        public string? Token { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"enabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "enabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionEnabled" /> class.
        /// </summary>
        /// <param name="token">
        /// The token in `stop_details.resumption` of the response that this request continues.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionEnabled(
            string? token,
            string type = "enabled")
        {
            this.Token = token;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionEnabled" /> class.
        /// </summary>
        public BetaResumptionEnabled()
        {
        }

    }
}