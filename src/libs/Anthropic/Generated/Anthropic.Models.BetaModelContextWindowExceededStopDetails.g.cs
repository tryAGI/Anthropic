
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The turn filled the model's context window.
    /// </summary>
    public sealed partial class BetaModelContextWindowExceededStopDetails
    {
        /// <summary>
        /// Default Value: model_context_window_exceeded
        /// </summary>
        /// <default>"model_context_window_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "model_context_window_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaModelContextWindowExceededStopDetails" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: model_context_window_exceeded
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaModelContextWindowExceededStopDetails(
            string type = "model_context_window_exceeded")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaModelContextWindowExceededStopDetails" /> class.
        /// </summary>
        public BetaModelContextWindowExceededStopDetails()
        {
        }

    }
}