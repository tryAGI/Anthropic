
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request was resolved in some way other than automatic approval: an<br/>
    /// approve or deny call to this API, an admin's action in claude.ai, or an<br/>
    /// action by Anthropic.
    /// </summary>
    public sealed partial class BetaSpendLimitIncreaseRequestDecisionResolution
    {
        /// <summary>
        /// Always `decision` for this variant.<br/>
        /// Default Value: decision
        /// </summary>
        /// <default>"decision"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "decision";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitIncreaseRequestDecisionResolution" /> class.
        /// </summary>
        /// <param name="type">
        /// Always `decision` for this variant.<br/>
        /// Default Value: decision
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpendLimitIncreaseRequestDecisionResolution(
            string type = "decision")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitIncreaseRequestDecisionResolution" /> class.
        /// </summary>
        public BetaSpendLimitIncreaseRequestDecisionResolution()
        {
        }

    }
}