
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// At least one listed message ended in a refusal.
    /// </summary>
    public sealed partial class BetaComplianceReviewRefusalAction
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"refusal"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "refusal";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaComplianceReviewRefusalAction" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaComplianceReviewRefusalAction(
            string type = "refusal")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaComplianceReviewRefusalAction" /> class.
        /// </summary>
        public BetaComplianceReviewRefusalAction()
        {
        }

    }
}