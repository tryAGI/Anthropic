
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A configured spend limit: a cap on metered spend for one scope and period.
    /// </summary>
    public sealed partial class BetaSpendLimit
    {
        /// <summary>
        /// Limit amount as a non-negative integer decimal string in the minor unit of `currency` (cents for USD): "50000" is $500.00. `null` means no numeric cap is configured at this scope — see the effective report for whether a limit applies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount")]
        public string? Amount { get; set; }

        /// <summary>
        /// Read-only. The automatic raise on this limit, or `null` if it has none. Only a Claude Enterprise member's per-user limit can have one. The raise is set when the member's spend-limit increase request is approved automatically, and Anthropic reverts the limit some time after the raise's `expires_at`. Setting the limit to a different amount before the revert, through this API or in claude.ai, ends the raise for good: this field becomes `null` and the limit is not reverted, even if a later write sets the raised amount again. Setting the same amount leaves the raise in place, and the limit still reverts. A later period's automatic approval can start a new raise on the same limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auto_raise")]
        public global::Anthropic.BetaSpendLimitAutoRaise? AutoRaise { get; set; }

        /// <summary>
        /// RFC 3339 datetime at which the spend limit was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// ISO 4217 code of the organization's billing currency; the unit for `amount`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Currency { get; set; }

        /// <summary>
        /// Unique tagged ID of the spend limit (`spl_...`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Read-only. `false` when extra usage is switched off for this organization (`organization` limit); `amount` is kept and applies again when it's switched back on. Always `true` for other limits.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsEnabled { get; set; }

        /// <summary>
        /// Length of the window the limit resets over. `amount` caps spend within each period.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("period")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaSpendLimitPeriodJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaSpendLimitPeriod Period { get; set; }

        /// <summary>
        /// What the limit applies to. A tagged union on `type`; each variant carries the identifier for its scope.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.Scope4JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.Scope4 Scope { get; set; }

        /// <summary>
        /// Object type. Always `spend_limit`.<br/>
        /// Default Value: spend_limit
        /// </summary>
        /// <default>"spend_limit"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "spend_limit";

        /// <summary>
        /// RFC 3339 datetime at which the spend limit was last modified.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimit" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// RFC 3339 datetime at which the spend limit was created.
        /// </param>
        /// <param name="currency">
        /// ISO 4217 code of the organization's billing currency; the unit for `amount`.
        /// </param>
        /// <param name="id">
        /// Unique tagged ID of the spend limit (`spl_...`).
        /// </param>
        /// <param name="isEnabled">
        /// Read-only. `false` when extra usage is switched off for this organization (`organization` limit); `amount` is kept and applies again when it's switched back on. Always `true` for other limits.
        /// </param>
        /// <param name="period">
        /// Length of the window the limit resets over. `amount` caps spend within each period.
        /// </param>
        /// <param name="scope">
        /// What the limit applies to. A tagged union on `type`; each variant carries the identifier for its scope.
        /// </param>
        /// <param name="updatedAt">
        /// RFC 3339 datetime at which the spend limit was last modified.
        /// </param>
        /// <param name="amount">
        /// Limit amount as a non-negative integer decimal string in the minor unit of `currency` (cents for USD): "50000" is $500.00. `null` means no numeric cap is configured at this scope — see the effective report for whether a limit applies.
        /// </param>
        /// <param name="autoRaise">
        /// Read-only. The automatic raise on this limit, or `null` if it has none. Only a Claude Enterprise member's per-user limit can have one. The raise is set when the member's spend-limit increase request is approved automatically, and Anthropic reverts the limit some time after the raise's `expires_at`. Setting the limit to a different amount before the revert, through this API or in claude.ai, ends the raise for good: this field becomes `null` and the limit is not reverted, even if a later write sets the raised amount again. Setting the same amount leaves the raise in place, and the limit still reverts. A later period's automatic approval can start a new raise on the same limit.
        /// </param>
        /// <param name="type">
        /// Object type. Always `spend_limit`.<br/>
        /// Default Value: spend_limit
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpendLimit(
            global::System.DateTime createdAt,
            string currency,
            string id,
            bool isEnabled,
            global::Anthropic.BetaSpendLimitPeriod period,
            global::Anthropic.Scope4 scope,
            global::System.DateTime updatedAt,
            string? amount,
            global::Anthropic.BetaSpendLimitAutoRaise? autoRaise,
            string type = "spend_limit")
        {
            this.Amount = amount;
            this.AutoRaise = autoRaise;
            this.CreatedAt = createdAt;
            this.Currency = currency ?? throw new global::System.ArgumentNullException(nameof(currency));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.IsEnabled = isEnabled;
            this.Period = period;
            this.Scope = scope;
            this.Type = type;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpendLimit" /> class.
        /// </summary>
        public BetaSpendLimit()
        {
        }

    }
}