
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaGetUsageV1OrganizationsAnalyticsUsageGetTags
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claude_apps")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>? ClaudeApps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claude_project")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>? ClaudeProject { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaGetUsageV1OrganizationsAnalyticsUsageGetTags" /> class.
        /// </summary>
        /// <param name="claudeApps"></param>
        /// <param name="claudeProject"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaGetUsageV1OrganizationsAnalyticsUsageGetTags(
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>? claudeApps,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>? claudeProject)
        {
            this.ClaudeApps = claudeApps;
            this.ClaudeProject = claudeProject;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaGetUsageV1OrganizationsAnalyticsUsageGetTags" /> class.
        /// </summary>
        public BetaGetUsageV1OrganizationsAnalyticsUsageGetTags()
        {
        }

    }
}