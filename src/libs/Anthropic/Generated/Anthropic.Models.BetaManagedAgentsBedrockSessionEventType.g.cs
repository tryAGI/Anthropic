
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The `type` of a session event on Amazon Bedrock.
    /// </summary>
    public enum BetaManagedAgentsBedrockSessionEventType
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
    public static class BetaManagedAgentsBedrockSessionEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockSessionEventType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockSessionEventType.AgentCustomToolUse => "agent.custom_tool_use",
                BetaManagedAgentsBedrockSessionEventType.AgentMcpElicitation => "agent.mcp_elicitation",
                BetaManagedAgentsBedrockSessionEventType.AgentMcpToolResult => "agent.mcp_tool_result",
                BetaManagedAgentsBedrockSessionEventType.AgentMcpToolUse => "agent.mcp_tool_use",
                BetaManagedAgentsBedrockSessionEventType.AgentMessage => "agent.message",
                BetaManagedAgentsBedrockSessionEventType.AgentThinking => "agent.thinking",
                BetaManagedAgentsBedrockSessionEventType.AgentThreadContextCompacted => "agent.thread_context_compacted",
                BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageReceived => "agent.thread_message_received",
                BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageSent => "agent.thread_message_sent",
                BetaManagedAgentsBedrockSessionEventType.AgentToolResult => "agent.tool_result",
                BetaManagedAgentsBedrockSessionEventType.AgentToolUse => "agent.tool_use",
                BetaManagedAgentsBedrockSessionEventType.SessionError => "session.error",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusIdle => "session.status_idle",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusRescheduled => "session.status_rescheduled",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusRunning => "session.status_running",
                BetaManagedAgentsBedrockSessionEventType.SessionStatusTerminated => "session.status_terminated",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadCreated => "session.thread_created",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusIdle => "session.thread_status_idle",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRescheduled => "session.thread_status_rescheduled",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRunning => "session.thread_status_running",
                BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusTerminated => "session.thread_status_terminated",
                BetaManagedAgentsBedrockSessionEventType.SessionUpdated => "session.updated",
                BetaManagedAgentsBedrockSessionEventType.SessionUsage => "session.usage",
                BetaManagedAgentsBedrockSessionEventType.SpanModelRequestEnd => "span.model_request_end",
                BetaManagedAgentsBedrockSessionEventType.SpanModelRequestStart => "span.model_request_start",
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationEnd => "span.outcome_evaluation_end",
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationOngoing => "span.outcome_evaluation_ongoing",
                BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationStart => "span.outcome_evaluation_start",
                BetaManagedAgentsBedrockSessionEventType.SystemMessage => "system.message",
                BetaManagedAgentsBedrockSessionEventType.UserCustomToolResult => "user.custom_tool_result",
                BetaManagedAgentsBedrockSessionEventType.UserDefineOutcome => "user.define_outcome",
                BetaManagedAgentsBedrockSessionEventType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockSessionEventType.UserMcpElicitationResponse => "user.mcp_elicitation_response",
                BetaManagedAgentsBedrockSessionEventType.UserMessage => "user.message",
                BetaManagedAgentsBedrockSessionEventType.UserToolConfirmation => "user.tool_confirmation",
                BetaManagedAgentsBedrockSessionEventType.UserToolResult => "user.tool_result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockSessionEventType? ToEnum(string value)
        {
            return value switch
            {
                "agent.custom_tool_use" => BetaManagedAgentsBedrockSessionEventType.AgentCustomToolUse,
                "agent.mcp_elicitation" => BetaManagedAgentsBedrockSessionEventType.AgentMcpElicitation,
                "agent.mcp_tool_result" => BetaManagedAgentsBedrockSessionEventType.AgentMcpToolResult,
                "agent.mcp_tool_use" => BetaManagedAgentsBedrockSessionEventType.AgentMcpToolUse,
                "agent.message" => BetaManagedAgentsBedrockSessionEventType.AgentMessage,
                "agent.thinking" => BetaManagedAgentsBedrockSessionEventType.AgentThinking,
                "agent.thread_context_compacted" => BetaManagedAgentsBedrockSessionEventType.AgentThreadContextCompacted,
                "agent.thread_message_received" => BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageReceived,
                "agent.thread_message_sent" => BetaManagedAgentsBedrockSessionEventType.AgentThreadMessageSent,
                "agent.tool_result" => BetaManagedAgentsBedrockSessionEventType.AgentToolResult,
                "agent.tool_use" => BetaManagedAgentsBedrockSessionEventType.AgentToolUse,
                "session.error" => BetaManagedAgentsBedrockSessionEventType.SessionError,
                "session.status_idle" => BetaManagedAgentsBedrockSessionEventType.SessionStatusIdle,
                "session.status_rescheduled" => BetaManagedAgentsBedrockSessionEventType.SessionStatusRescheduled,
                "session.status_running" => BetaManagedAgentsBedrockSessionEventType.SessionStatusRunning,
                "session.status_terminated" => BetaManagedAgentsBedrockSessionEventType.SessionStatusTerminated,
                "session.thread_created" => BetaManagedAgentsBedrockSessionEventType.SessionThreadCreated,
                "session.thread_status_idle" => BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusIdle,
                "session.thread_status_rescheduled" => BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRescheduled,
                "session.thread_status_running" => BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusRunning,
                "session.thread_status_terminated" => BetaManagedAgentsBedrockSessionEventType.SessionThreadStatusTerminated,
                "session.updated" => BetaManagedAgentsBedrockSessionEventType.SessionUpdated,
                "session.usage" => BetaManagedAgentsBedrockSessionEventType.SessionUsage,
                "span.model_request_end" => BetaManagedAgentsBedrockSessionEventType.SpanModelRequestEnd,
                "span.model_request_start" => BetaManagedAgentsBedrockSessionEventType.SpanModelRequestStart,
                "span.outcome_evaluation_end" => BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationEnd,
                "span.outcome_evaluation_ongoing" => BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationOngoing,
                "span.outcome_evaluation_start" => BetaManagedAgentsBedrockSessionEventType.SpanOutcomeEvaluationStart,
                "system.message" => BetaManagedAgentsBedrockSessionEventType.SystemMessage,
                "user.custom_tool_result" => BetaManagedAgentsBedrockSessionEventType.UserCustomToolResult,
                "user.define_outcome" => BetaManagedAgentsBedrockSessionEventType.UserDefineOutcome,
                "user.interrupt" => BetaManagedAgentsBedrockSessionEventType.UserInterrupt,
                "user.mcp_elicitation_response" => BetaManagedAgentsBedrockSessionEventType.UserMcpElicitationResponse,
                "user.message" => BetaManagedAgentsBedrockSessionEventType.UserMessage,
                "user.tool_confirmation" => BetaManagedAgentsBedrockSessionEventType.UserToolConfirmation,
                "user.tool_result" => BetaManagedAgentsBedrockSessionEventType.UserToolResult,
                _ => null,
            };
        }
    }
}