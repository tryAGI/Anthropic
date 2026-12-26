
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockSessionEventDiscriminatorType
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
    public static class BetaManagedAgentsBedrockSessionEventDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockSessionEventDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentCustomToolUse => "agent.custom_tool_use",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMcpElicitation => "agent.mcp_elicitation",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMcpToolResult => "agent.mcp_tool_result",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMcpToolUse => "agent.mcp_tool_use",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMessage => "agent.message",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThinking => "agent.thinking",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThreadContextCompacted => "agent.thread_context_compacted",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThreadMessageReceived => "agent.thread_message_received",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThreadMessageSent => "agent.thread_message_sent",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentToolResult => "agent.tool_result",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentToolUse => "agent.tool_use",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionDeleted => "session.deleted",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionError => "session.error",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusIdle => "session.status_idle",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusRescheduled => "session.status_rescheduled",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusRunning => "session.status_running",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusTerminated => "session.status_terminated",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadCreated => "session.thread_created",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusIdle => "session.thread_status_idle",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusRescheduled => "session.thread_status_rescheduled",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusRunning => "session.thread_status_running",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusTerminated => "session.thread_status_terminated",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionUpdated => "session.updated",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionUsage => "session.usage",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanModelRequestEnd => "span.model_request_end",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanModelRequestStart => "span.model_request_start",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanOutcomeEvaluationEnd => "span.outcome_evaluation_end",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanOutcomeEvaluationOngoing => "span.outcome_evaluation_ongoing",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanOutcomeEvaluationStart => "span.outcome_evaluation_start",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.SystemMessage => "system.message",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserCustomToolResult => "user.custom_tool_result",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserDefineOutcome => "user.define_outcome",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserMcpElicitationResponse => "user.mcp_elicitation_response",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserMessage => "user.message",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserToolConfirmation => "user.tool_confirmation",
                BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserToolResult => "user.tool_result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockSessionEventDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent.custom_tool_use" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentCustomToolUse,
                "agent.mcp_elicitation" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMcpElicitation,
                "agent.mcp_tool_result" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMcpToolResult,
                "agent.mcp_tool_use" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMcpToolUse,
                "agent.message" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentMessage,
                "agent.thinking" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThinking,
                "agent.thread_context_compacted" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThreadContextCompacted,
                "agent.thread_message_received" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThreadMessageReceived,
                "agent.thread_message_sent" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentThreadMessageSent,
                "agent.tool_result" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentToolResult,
                "agent.tool_use" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.AgentToolUse,
                "session.deleted" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionDeleted,
                "session.error" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionError,
                "session.status_idle" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusIdle,
                "session.status_rescheduled" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusRescheduled,
                "session.status_running" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusRunning,
                "session.status_terminated" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionStatusTerminated,
                "session.thread_created" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadCreated,
                "session.thread_status_idle" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusIdle,
                "session.thread_status_rescheduled" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusRescheduled,
                "session.thread_status_running" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusRunning,
                "session.thread_status_terminated" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionThreadStatusTerminated,
                "session.updated" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionUpdated,
                "session.usage" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SessionUsage,
                "span.model_request_end" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanModelRequestEnd,
                "span.model_request_start" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanModelRequestStart,
                "span.outcome_evaluation_end" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanOutcomeEvaluationEnd,
                "span.outcome_evaluation_ongoing" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanOutcomeEvaluationOngoing,
                "span.outcome_evaluation_start" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SpanOutcomeEvaluationStart,
                "system.message" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.SystemMessage,
                "user.custom_tool_result" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserCustomToolResult,
                "user.define_outcome" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserDefineOutcome,
                "user.interrupt" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserInterrupt,
                "user.mcp_elicitation_response" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserMcpElicitationResponse,
                "user.message" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserMessage,
                "user.tool_confirmation" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserToolConfirmation,
                "user.tool_result" => BetaManagedAgentsBedrockSessionEventDiscriminatorType.UserToolResult,
                _ => null,
            };
        }
    }
}