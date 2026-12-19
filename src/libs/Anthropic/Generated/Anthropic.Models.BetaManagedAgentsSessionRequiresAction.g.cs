
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The agent is idle waiting on one or more blocking user-input events (tool confirmation, custom tool result, etc.). Resolving all of them transitions the session back to running. If the session has `async_tools` enabled, it can also go back to running after some of them are resolved, after an accepted `user.message`, or with no input from the client.
    /// </summary>
    public sealed partial class BetaManagedAgentsSessionRequiresAction
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"requires_action"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "requires_action";

        /// <summary>
        /// The ids of events the agent is blocked on. Resolving fewer than all re-emits `session.status_idle` with the remainder. If the session has `async_tools` enabled, it can go to `running` first, and the next idle event can list other ids. Several idle events can list the same id, so execute each call only once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EventIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSessionRequiresAction" /> class.
        /// </summary>
        /// <param name="eventIds">
        /// The ids of events the agent is blocked on. Resolving fewer than all re-emits `session.status_idle` with the remainder. If the session has `async_tools` enabled, it can go to `running` first, and the next idle event can list other ids. Several idle events can list the same id, so execute each call only once.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSessionRequiresAction(
            global::System.Collections.Generic.IList<string> eventIds,
            string type = "requires_action")
        {
            this.Type = type;
            this.EventIds = eventIds ?? throw new global::System.ArgumentNullException(nameof(eventIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSessionRequiresAction" /> class.
        /// </summary>
        public BetaManagedAgentsSessionRequiresAction()
        {
        }

    }
}