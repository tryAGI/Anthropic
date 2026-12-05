
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Per-project activity data for a given day, for projects in the new<br/>
    /// projects experience.
    /// </summary>
    public sealed partial class BetaAnalyticsSessionProjectActivity
    {
        /// <summary>
        /// List-price (rate-card) value of the requests sessions made in this project, as a decimal string in the minor unit of `currency`. Undiscounted, and it does not tie to billed spend. Null under the same conditions as `estimated_overage_spend`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attributed_list_price")]
        public string? AttributedListPrice { get; set; }

        /// <summary>
        /// Project creation timestamp in RFC 3339 format. Null if no creation was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// User who created the project. Null if no creation was recorded, or if the creator's account no longer exists.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public global::Anthropic.BetaAnalyticsProjectCreatorActor? CreatedBy { get; set; }

        /// <summary>
        /// Currency for this row's monetary fields (`estimated_overage_spend` and `attributed_list_price`), as an uppercase ISO-4217 code. Always "USD" when either amount is populated; null whenever both amounts are null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        public string? Currency { get; set; }

        /// <summary>
        /// Number of sessions (the project chat or a thread) that made at least one request to Claude. A failed or cancelled request counts only if its list price is above zero. Null on aggregated rows where a distinct count cannot be computed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("distinct_session_count")]
        public int? DistinctSessionCount { get; set; }

        /// <summary>
        /// Number of distinct users with activity in the project on the requested day, or, in date-range mode, over the requested window — recomputed as an exact distinct count over the window's per-member daily rows, never a sum of per-day values. A user has activity if they sent a message, or if a session or routine they started made a request to Claude. A failed or cancelled request counts only if its list price is above zero.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("distinct_user_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int DistinctUserCount { get; set; }

        /// <summary>
        /// Estimated overage spend attributed to this project, as a decimal string in the minor unit of `currency` (cents for USD): an allocation of each member's daily post-discount, pre-credit metered overage spend on each product these sessions billed under, across that member's projects, in proportion to the list price of the requests their sessions made in each. Usage outside a project is not represented. An estimate, not a billing number. Null when spend reporting is not enabled for this organization or spend data is temporarily unavailable. Date-range rollup mode returns the window's sum.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("estimated_overage_spend")]
        public string? EstimatedOverageSpend { get; set; }

        /// <summary>
        /// Number of messages users sent in the project on the requested day
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MessageCount { get; set; }

        /// <summary>
        /// Product the project's usage bills under for its whole life, set when the project is created: `claude_code` or `chat_cowork_unified` (Chat and Cowork unified). Omitted when the product is not known. More values may be added. Not a `group_by[]` or `filter[]` dimension here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product")]
        public string? Product { get; set; }

        /// <summary>
        /// Tagged project identifier (e.g. `chan_...`)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        /// Name a member gave the project. Null when there is no name to show: the project has no name, is private, is deleted, or cannot be resolved.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_name")]
        public string? ProjectName { get; set; }

        /// <summary>
        /// State of the project now, not on the requested day. `active` or `archived`, or null when the project is deleted or cannot be resolved. More values may be added.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_status")]
        public global::Anthropic.BetaAnalyticsSessionProjectActivityProjectStatus? ProjectStatus { get; set; }

        /// <summary>
        /// Tagged RBAC group identifier (`rbac_group_...`), matching the spend-limits API spelling. Present only when the request grouped by `rbac_group_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rbac_group_id")]
        public string? RbacGroupId { get; set; }

        /// <summary>
        /// Resolved RBAC group display name, alongside `rbac_group_id` when name resolution is available. Null if the group has been deleted or its name could not be resolved; `rbac_group_id` remains the stable key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rbac_group_name")]
        public string? RbacGroupName { get; set; }

        /// <summary>
        /// Tagged user identifier (e.g. `user_...`). Present only when the request grouped by `user_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAnalyticsSessionProjectActivity" /> class.
        /// </summary>
        /// <param name="distinctUserCount">
        /// Number of distinct users with activity in the project on the requested day, or, in date-range mode, over the requested window — recomputed as an exact distinct count over the window's per-member daily rows, never a sum of per-day values. A user has activity if they sent a message, or if a session or routine they started made a request to Claude. A failed or cancelled request counts only if its list price is above zero.
        /// </param>
        /// <param name="messageCount">
        /// Number of messages users sent in the project on the requested day
        /// </param>
        /// <param name="projectId">
        /// Tagged project identifier (e.g. `chan_...`)
        /// </param>
        /// <param name="attributedListPrice">
        /// List-price (rate-card) value of the requests sessions made in this project, as a decimal string in the minor unit of `currency`. Undiscounted, and it does not tie to billed spend. Null under the same conditions as `estimated_overage_spend`.
        /// </param>
        /// <param name="createdAt">
        /// Project creation timestamp in RFC 3339 format. Null if no creation was recorded.
        /// </param>
        /// <param name="createdBy">
        /// User who created the project. Null if no creation was recorded, or if the creator's account no longer exists.
        /// </param>
        /// <param name="currency">
        /// Currency for this row's monetary fields (`estimated_overage_spend` and `attributed_list_price`), as an uppercase ISO-4217 code. Always "USD" when either amount is populated; null whenever both amounts are null.
        /// </param>
        /// <param name="distinctSessionCount">
        /// Number of sessions (the project chat or a thread) that made at least one request to Claude. A failed or cancelled request counts only if its list price is above zero. Null on aggregated rows where a distinct count cannot be computed.
        /// </param>
        /// <param name="estimatedOverageSpend">
        /// Estimated overage spend attributed to this project, as a decimal string in the minor unit of `currency` (cents for USD): an allocation of each member's daily post-discount, pre-credit metered overage spend on each product these sessions billed under, across that member's projects, in proportion to the list price of the requests their sessions made in each. Usage outside a project is not represented. An estimate, not a billing number. Null when spend reporting is not enabled for this organization or spend data is temporarily unavailable. Date-range rollup mode returns the window's sum.
        /// </param>
        /// <param name="product">
        /// Product the project's usage bills under for its whole life, set when the project is created: `claude_code` or `chat_cowork_unified` (Chat and Cowork unified). Omitted when the product is not known. More values may be added. Not a `group_by[]` or `filter[]` dimension here.
        /// </param>
        /// <param name="projectName">
        /// Name a member gave the project. Null when there is no name to show: the project has no name, is private, is deleted, or cannot be resolved.
        /// </param>
        /// <param name="projectStatus">
        /// State of the project now, not on the requested day. `active` or `archived`, or null when the project is deleted or cannot be resolved. More values may be added.
        /// </param>
        /// <param name="rbacGroupId">
        /// Tagged RBAC group identifier (`rbac_group_...`), matching the spend-limits API spelling. Present only when the request grouped by `rbac_group_id`.
        /// </param>
        /// <param name="rbacGroupName">
        /// Resolved RBAC group display name, alongside `rbac_group_id` when name resolution is available. Null if the group has been deleted or its name could not be resolved; `rbac_group_id` remains the stable key.
        /// </param>
        /// <param name="userId">
        /// Tagged user identifier (e.g. `user_...`). Present only when the request grouped by `user_id`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAnalyticsSessionProjectActivity(
            int distinctUserCount,
            int messageCount,
            string projectId,
            string? attributedListPrice,
            global::System.DateTime? createdAt,
            global::Anthropic.BetaAnalyticsProjectCreatorActor? createdBy,
            string? currency,
            int? distinctSessionCount,
            string? estimatedOverageSpend,
            string? product,
            string? projectName,
            global::Anthropic.BetaAnalyticsSessionProjectActivityProjectStatus? projectStatus,
            string? rbacGroupId,
            string? rbacGroupName,
            string? userId)
        {
            this.AttributedListPrice = attributedListPrice;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.Currency = currency;
            this.DistinctSessionCount = distinctSessionCount;
            this.DistinctUserCount = distinctUserCount;
            this.EstimatedOverageSpend = estimatedOverageSpend;
            this.MessageCount = messageCount;
            this.Product = product;
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.ProjectName = projectName;
            this.ProjectStatus = projectStatus;
            this.RbacGroupId = rbacGroupId;
            this.RbacGroupName = rbacGroupName;
            this.UserId = userId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAnalyticsSessionProjectActivity" /> class.
        /// </summary>
        public BetaAnalyticsSessionProjectActivity()
        {
        }

    }
}