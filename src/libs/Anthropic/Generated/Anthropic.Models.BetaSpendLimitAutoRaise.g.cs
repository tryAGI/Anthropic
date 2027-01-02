
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An automatic raise on a per-user limit, set when a member's spend-limit<br/>
    /// increase request was approved automatically. Anthropic reverts the limit<br/>
    /// some time after `expires_at`, unless it is set to a different amount<br/>
    /// first.
    /// </summary>
    public sealed partial class BetaSpendLimitAutoRaise
    {
        /// <summary>
        /// RFC 3339 datetime at which the raise expires: the start of the limit's next period. The limit keeps the raised amount until Anthropic reverts it some time later, so this can be in the past.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ExpiresAt { get; set; }

        /// <summary>
        /// What the revert does: restore the member's earlier per-user amount, or remove this limit so an inherited one applies again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reverts_to")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaSpendLimitAutoRaiseRevertsToJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaSpendLimitAutoRaiseRevertsTo RevertsTo { get; set; }

        /// <summary>
        /// Tagged ID (`slir_...`) of the spend-limit increase request whose automatic approval set this limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit_increase_request_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SpendLimitIncreaseRequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitAutoRaise" /> class.
        /// </summary>
        /// <param name="expiresAt">
        /// RFC 3339 datetime at which the raise expires: the start of the limit's next period. The limit keeps the raised amount until Anthropic reverts it some time later, so this can be in the past.
        /// </param>
        /// <param name="revertsTo">
        /// What the revert does: restore the member's earlier per-user amount, or remove this limit so an inherited one applies again.
        /// </param>
        /// <param name="spendLimitIncreaseRequestId">
        /// Tagged ID (`slir_...`) of the spend-limit increase request whose automatic approval set this limit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpendLimitAutoRaise(
            global::System.DateTime expiresAt,
            global::Anthropic.BetaSpendLimitAutoRaiseRevertsTo revertsTo,
            string spendLimitIncreaseRequestId)
        {
            this.ExpiresAt = expiresAt;
            this.RevertsTo = revertsTo;
            this.SpendLimitIncreaseRequestId = spendLimitIncreaseRequestId ?? throw new global::System.ArgumentNullException(nameof(spendLimitIncreaseRequestId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimitAutoRaise" /> class.
        /// </summary>
        public BetaSpendLimitAutoRaise()
        {
        }

    }
}