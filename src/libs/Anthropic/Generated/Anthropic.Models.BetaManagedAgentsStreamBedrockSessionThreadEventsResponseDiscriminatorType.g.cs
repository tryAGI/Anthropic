
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType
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
    public static class BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentCustomToolUse => "agent.custom_tool_use",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMcpElicitation => "agent.mcp_elicitation",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMcpToolResult => "agent.mcp_tool_result",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMcpToolUse => "agent.mcp_tool_use",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMessage => "agent.message",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThinking => "agent.thinking",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThreadContextCompacted => "agent.thread_context_compacted",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThreadMessageReceived => "agent.thread_message_received",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThreadMessageSent => "agent.thread_message_sent",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentToolResult => "agent.tool_result",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentToolUse => "agent.tool_use",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.EventDelta => "event_delta",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.EventStart => "event_start",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionDeleted => "session.deleted",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionError => "session.error",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusIdle => "session.status_idle",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusRescheduled => "session.status_rescheduled",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusRunning => "session.status_running",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusTerminated => "session.status_terminated",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadCreated => "session.thread_created",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusIdle => "session.thread_status_idle",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusRescheduled => "session.thread_status_rescheduled",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusRunning => "session.thread_status_running",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusTerminated => "session.thread_status_terminated",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionUpdated => "session.updated",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionUsage => "session.usage",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanModelRequestEnd => "span.model_request_end",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanModelRequestStart => "span.model_request_start",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanOutcomeEvaluationEnd => "span.outcome_evaluation_end",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanOutcomeEvaluationOngoing => "span.outcome_evaluation_ongoing",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanOutcomeEvaluationStart => "span.outcome_evaluation_start",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SystemMessage => "system.message",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserCustomToolResult => "user.custom_tool_result",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserDefineOutcome => "user.define_outcome",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserMcpElicitationResponse => "user.mcp_elicitation_response",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserMessage => "user.message",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserToolConfirmation => "user.tool_confirmation",
                BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserToolResult => "user.tool_result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent.custom_tool_use" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentCustomToolUse,
                "agent.mcp_elicitation" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMcpElicitation,
                "agent.mcp_tool_result" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMcpToolResult,
                "agent.mcp_tool_use" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMcpToolUse,
                "agent.message" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentMessage,
                "agent.thinking" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThinking,
                "agent.thread_context_compacted" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThreadContextCompacted,
                "agent.thread_message_received" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThreadMessageReceived,
                "agent.thread_message_sent" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentThreadMessageSent,
                "agent.tool_result" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentToolResult,
                "agent.tool_use" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.AgentToolUse,
                "event_delta" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.EventDelta,
                "event_start" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.EventStart,
                "session.deleted" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionDeleted,
                "session.error" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionError,
                "session.status_idle" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusIdle,
                "session.status_rescheduled" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusRescheduled,
                "session.status_running" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusRunning,
                "session.status_terminated" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionStatusTerminated,
                "session.thread_created" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadCreated,
                "session.thread_status_idle" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusIdle,
                "session.thread_status_rescheduled" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusRescheduled,
                "session.thread_status_running" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusRunning,
                "session.thread_status_terminated" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionThreadStatusTerminated,
                "session.updated" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionUpdated,
                "session.usage" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SessionUsage,
                "span.model_request_end" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanModelRequestEnd,
                "span.model_request_start" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanModelRequestStart,
                "span.outcome_evaluation_end" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanOutcomeEvaluationEnd,
                "span.outcome_evaluation_ongoing" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanOutcomeEvaluationOngoing,
                "span.outcome_evaluation_start" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SpanOutcomeEvaluationStart,
                "system.message" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.SystemMessage,
                "user.custom_tool_result" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserCustomToolResult,
                "user.define_outcome" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserDefineOutcome,
                "user.interrupt" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserInterrupt,
                "user.mcp_elicitation_response" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserMcpElicitationResponse,
                "user.message" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserMessage,
                "user.tool_confirmation" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserToolConfirmation,
                "user.tool_result" => BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType.UserToolResult,
                _ => null,
            };
        }
    }
}