
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request was approved automatically under the organization's<br/>
    /// auto-approval setting. The member's per-user limit for the request's<br/>
    /// `period` was raised by a fixed amount for the rest of that period. While<br/>
    /// the raise is in place, that limit's `auto_raise` field says when it<br/>
    /// expires.
    /// </summary>
    public sealed partial class BetaSpendLimitIncreaseRequestAutoApprovalResolution
    {
        /// <summary>
        /// The per-user limit the approval set, as a non-negative integer decimal string in the minor unit of `currency`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Amount { get; set; }

        /// <summary>
        /// ISO 4217 code of the currency of `amount` and `increase_amount`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Currency { get; set; }

        /// <summary>
        /// What the approval added to the limit that stopped the member, as a non-negative integer decimal string in the minor unit of `currency`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("increase_amount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IncreaseAmount { get; set; }

        /// <summary>
        /// Always `auto_approval` for this variant.<br/>
        /// Default Value: auto_approval
        /// </summary>
        /// <default>"auto_approval"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "auto_approval";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitIncreaseRequestAutoApprovalResolution" /> class.
        /// </summary>
        /// <param name="amount">
        /// The per-user limit the approval set, as a non-negative integer decimal string in the minor unit of `currency`.
        /// </param>
        /// <param name="currency">
        /// ISO 4217 code of the currency of `amount` and `increase_amount`.
        /// </param>
        /// <param name="increaseAmount">
        /// What the approval added to the limit that stopped the member, as a non-negative integer decimal string in the minor unit of `currency`.
        /// </param>
        /// <param name="type">
        /// Always `auto_approval` for this variant.<br/>
        /// Default Value: auto_approval
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpendLimitIncreaseRequestAutoApprovalResolution(
            string amount,
            string currency,
            string increaseAmount,
            string type = "auto_approval")
        {
            this.Amount = amount ?? throw new global::System.ArgumentNullException(nameof(amount));
            this.Currency = currency ?? throw new global::System.ArgumentNullException(nameof(currency));
            this.IncreaseAmount = increaseAmount ?? throw new global::System.ArgumentNullException(nameof(increaseAmount));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitIncreaseRequestAutoApprovalResolution" /> class.
        /// </summary>
        public BetaSpendLimitIncreaseRequestAutoApprovalResolution()
        {
        }

    }
}