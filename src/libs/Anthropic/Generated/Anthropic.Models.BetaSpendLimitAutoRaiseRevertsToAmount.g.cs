
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The member had a per-user limit before the raise. The revert restores<br/>
    /// this amount.
    /// </summary>
    public sealed partial class BetaSpendLimitAutoRaiseRevertsToAmount
    {
        /// <summary>
        /// The per-user limit the member had before the raise, as a non-negative integer decimal string in the minor unit of the limit's `currency`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Amount { get; set; }

        /// <summary>
        /// Always `amount` for this variant.<br/>
        /// Default Value: amount
        /// </summary>
        /// <default>"amount"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "amount";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitAutoRaiseRevertsToAmount" /> class.
        /// </summary>
        /// <param name="amount">
        /// The per-user limit the member had before the raise, as a non-negative integer decimal string in the minor unit of the limit's `currency`.
        /// </param>
        /// <param name="type">
        /// Always `amount` for this variant.<br/>
        /// Default Value: amount
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpendLimitAutoRaiseRevertsToAmount(
            string amount,
            string type = "amount")
        {
            this.Amount = amount ?? throw new global::System.ArgumentNullException(nameof(amount));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitAutoRaiseRevertsToAmount" /> class.
        /// </summary>
        public BetaSpendLimitAutoRaiseRevertsToAmount()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaSpendLimitAutoRaiseRevertsToAmount"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaSpendLimitAutoRaiseRevertsToAmount FromAmount(string amount)
        {
            return new BetaSpendLimitAutoRaiseRevertsToAmount
            {
                Amount = amount,
            };
        }

    }
}