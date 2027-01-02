
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The member had no per-user limit for this period before the raise. The<br/>
    /// revert removes this limit, and any inherited limit applies again.
    /// </summary>
    public sealed partial class BetaSpendLimitAutoRaiseRevertsToInherited
    {
        /// <summary>
        /// Always `inherited` for this variant.<br/>
        /// Default Value: inherited
        /// </summary>
        /// <default>"inherited"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "inherited";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitAutoRaiseRevertsToInherited" /> class.
        /// </summary>
        /// <param name="type">
        /// Always `inherited` for this variant.<br/>
        /// Default Value: inherited
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpendLimitAutoRaiseRevertsToInherited(
            string type = "inherited")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitAutoRaiseRevertsToInherited" /> class.
        /// </summary>
        public BetaSpendLimitAutoRaiseRevertsToInherited()
        {
        }

    }
}