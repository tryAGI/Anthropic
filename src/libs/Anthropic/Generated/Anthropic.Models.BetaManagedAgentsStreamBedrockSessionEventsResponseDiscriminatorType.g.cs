
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AgentCustomToolUse,
        /// <summary>
        ///
        /// </summary>
        AgentMcpElicitation,
        /// <summary>
        ///
        /// </summary>
        AgentMcpToolResult,
        /// <summary>
        ///
        /// </summary>
        AgentMcpToolUse,
        /// <summary>
        ///
        /// </summary>
        AgentMessage,
        /// <summary>
        ///
        /// </summary>
        AgentThinking,
        /// <summary>
        ///
        /// </summary>
        AgentThreadContextCompacted,
        /// <summary>
        ///
        /// </summary>
        AgentThreadMessageReceived,
        /// <summary>
        ///
        /// </summary>
        AgentThreadMessageSent,
        /// <summary>
        ///
        /// </summary>
        AgentToolResult,
        /// <summary>
        ///
        /// </summary>
        AgentToolUse,
        /// <summary>
        ///
        /// </summary>
        EventDelta,
        /// <summary>
        ///
        /// </summary>
        EventStart,
        /// <summary>
        ///
        /// </summary>
        SessionDeleted,
        /// <summary>
        ///
        /// </summary>
        SessionError,
        /// <summary>
        ///
        /// </summary>
        SessionStatusIdle,
        /// <summary>
        ///
        /// </summary>
        SessionStatusRescheduled,
        /// <summary>
        ///
        /// </summary>
        SessionStatusRunning,
        /// <summary>
        ///
        /// </summary>
        SessionStatusTerminated,
        /// <summary>
        ///
        /// </summary>
        SessionThreadCreated,
        /// <summary>
        ///
        /// </summary>
        SessionThreadStatusIdle,
        /// <summary>
        ///
        /// </summary>
        SessionThreadStatusRescheduled,
        /// <summary>
        ///
        /// </summary>
        SessionThreadStatusRunning,
        /// <summary>
        ///
        /// </summary>
        SessionThreadStatusTerminated,
        /// <summary>
        ///
        /// </summary>
        SessionUpdated,
        /// <summary>
        ///
        /// </summary>
        SessionUsage,
        /// <summary>
        ///
        /// </summary>
        SpanModelRequestEnd,
        /// <summary>
        ///
        /// </summary>
        SpanModelRequestStart,
        /// <summary>
        ///
        /// </summary>
        SpanOutcomeEvaluationEnd,
        /// <summary>
        ///
        /// </summary>
        SpanOutcomeEvaluationOngoing,
        /// <summary>
        ///
        /// </summary>
        SpanOutcomeEvaluationStart,
        /// <summary>
        ///
        /// </summary>
        SystemMessage,
        /// <summary>
        ///
        /// </summary>
        UserCustomToolResult,
        /// <summary>
        ///
        /// </summary>
        UserDefineOutcome,
        /// <summary>
        ///
        /// </summary>
        UserInterrupt,
        /// <summary>
        ///
        /// </summary>
        UserMcpElicitationResponse,
        /// <summary>
        ///
        /// </summary>
        UserMessage,
        /// <summary>
        ///
        /// </summary>
        UserToolConfirmation,
        /// <summary>
        ///
        /// </summary>
        UserToolResult,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentCustomToolUse => "agent.custom_tool_use",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMcpElicitation => "agent.mcp_elicitation",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMcpToolResult => "agent.mcp_tool_result",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMcpToolUse => "agent.mcp_tool_use",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMessage => "agent.message",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThinking => "agent.thinking",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThreadContextCompacted => "agent.thread_context_compacted",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThreadMessageReceived => "agent.thread_message_received",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThreadMessageSent => "agent.thread_message_sent",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentToolResult => "agent.tool_result",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentToolUse => "agent.tool_use",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.EventDelta => "event_delta",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.EventStart => "event_start",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionDeleted => "session.deleted",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionError => "session.error",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusIdle => "session.status_idle",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusRescheduled => "session.status_rescheduled",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusRunning => "session.status_running",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusTerminated => "session.status_terminated",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadCreated => "session.thread_created",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusIdle => "session.thread_status_idle",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusRescheduled => "session.thread_status_rescheduled",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusRunning => "session.thread_status_running",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusTerminated => "session.thread_status_terminated",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionUpdated => "session.updated",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionUsage => "session.usage",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanModelRequestEnd => "span.model_request_end",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanModelRequestStart => "span.model_request_start",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanOutcomeEvaluationEnd => "span.outcome_evaluation_end",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanOutcomeEvaluationOngoing => "span.outcome_evaluation_ongoing",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanOutcomeEvaluationStart => "span.outcome_evaluation_start",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SystemMessage => "system.message",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserCustomToolResult => "user.custom_tool_result",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserDefineOutcome => "user.define_outcome",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserMcpElicitationResponse => "user.mcp_elicitation_response",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserMessage => "user.message",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserToolConfirmation => "user.tool_confirmation",
                BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserToolResult => "user.tool_result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent.custom_tool_use" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentCustomToolUse,
                "agent.mcp_elicitation" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMcpElicitation,
                "agent.mcp_tool_result" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMcpToolResult,
                "agent.mcp_tool_use" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMcpToolUse,
                "agent.message" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentMessage,
                "agent.thinking" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThinking,
                "agent.thread_context_compacted" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThreadContextCompacted,
                "agent.thread_message_received" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThreadMessageReceived,
                "agent.thread_message_sent" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentThreadMessageSent,
                "agent.tool_result" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentToolResult,
                "agent.tool_use" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.AgentToolUse,
                "event_delta" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.EventDelta,
                "event_start" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.EventStart,
                "session.deleted" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionDeleted,
                "session.error" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionError,
                "session.status_idle" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusIdle,
                "session.status_rescheduled" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusRescheduled,
                "session.status_running" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusRunning,
                "session.status_terminated" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionStatusTerminated,
                "session.thread_created" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadCreated,
                "session.thread_status_idle" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusIdle,
                "session.thread_status_rescheduled" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusRescheduled,
                "session.thread_status_running" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusRunning,
                "session.thread_status_terminated" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionThreadStatusTerminated,
                "session.updated" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionUpdated,
                "session.usage" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SessionUsage,
                "span.model_request_end" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanModelRequestEnd,
                "span.model_request_start" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanModelRequestStart,
                "span.outcome_evaluation_end" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanOutcomeEvaluationEnd,
                "span.outcome_evaluation_ongoing" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanOutcomeEvaluationOngoing,
                "span.outcome_evaluation_start" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SpanOutcomeEvaluationStart,
                "system.message" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.SystemMessage,
                "user.custom_tool_result" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserCustomToolResult,
                "user.define_outcome" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserDefineOutcome,
                "user.interrupt" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserInterrupt,
                "user.mcp_elicitation_response" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserMcpElicitationResponse,
                "user.message" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserMessage,
                "user.tool_confirmation" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserToolConfirmation,
                "user.tool_result" => BetaManagedAgentsStreamBedrockSessionEventsResponseDiscriminatorType.UserToolResult,
                _ => null,
            };
        }
    }
}