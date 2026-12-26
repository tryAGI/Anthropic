
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Confirms that a Slack channel was removed from Claude Tag.
    /// </summary>
    public sealed partial class BetaClaudeTagDeletedSlackChannel
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"slack_channel_deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "slack_channel_deleted";

        /// <summary>
        /// The removed channel's identifier, starting with `slch_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slack_channel_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SlackChannelId { get; set; }

        /// <summary>
        /// The removed channel's identifier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagDeletedSlackChannel" /> class.
        /// </summary>
        /// <param name="slackChannelId">
        /// The removed channel's identifier, starting with `slch_`.
        /// </param>
        /// <param name="id">
        /// The removed channel's identifier.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagDeletedSlackChannel(
            string slackChannelId,
            string id,
            string type = "slack_channel_deleted")
        {
            this.Type = type;
            this.SlackChannelId = slackChannelId ?? throw new global::System.ArgumentNullException(nameof(slackChannelId));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagDeletedSlackChannel" /> class.
        /// </summary>
        public BetaClaudeTagDeletedSlackChannel()
        {
        }

    }
}