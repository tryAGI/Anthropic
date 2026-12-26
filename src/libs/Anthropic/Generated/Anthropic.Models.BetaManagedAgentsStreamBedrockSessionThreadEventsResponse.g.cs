#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Server-sent event in a single thread's stream.
    /// </summary>
    public readonly partial struct BetaManagedAgentsStreamBedrockSessionThreadEventsResponse : global::System.IEquatable<BetaManagedAgentsStreamBedrockSessionThreadEventsResponse>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType? Type { get; }

        /// <summary>
        /// A user message event in the session conversation.<br/>
        /// Example: {"type":"user.message","id":"sevt_011CZkZGPp1iBcp4kaQSihUm","content":[{"type":"text","text":"Summarize claim 2291."}],"processed_at":"2026-03-15T10:00:00Z","sent_by":{"type":"role_actor","role_id":"AROAEXAMPLEID","arn":"arn:aws:iam::111122223333:role/ExampleRole"}}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? UserMessage { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? UserMessage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserMessage))]
#endif
        public bool IsUserMessage => UserMessage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? value)
        {
            value = UserMessage;
            return IsUserMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent PickUserMessage() => UserMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserMessage' but the value was {ToString()}.");

        /// <summary>
        /// An interrupt event that pauses agent execution and returns control to the user.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? UserInterrupt { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? UserInterrupt { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserInterrupt))]
#endif
        public bool IsUserInterrupt => UserInterrupt != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserInterrupt(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? value)
        {
            value = UserInterrupt;
            return IsUserInterrupt;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent PickUserInterrupt() => UserInterrupt is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserInterrupt' but the value was {ToString()}.");

        /// <summary>
        /// A tool confirmation event that approves or denies a pending tool execution.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? UserToolConfirmation { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? UserToolConfirmation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserToolConfirmation))]
#endif
        public bool IsUserToolConfirmation => UserToolConfirmation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserToolConfirmation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? value)
        {
            value = UserToolConfirmation;
            return IsUserToolConfirmation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent PickUserToolConfirmation() => UserToolConfirmation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserToolConfirmation' but the value was {ToString()}.");

        /// <summary>
        /// Event sent by the client providing the result of a custom tool execution.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? UserCustomToolResult { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? UserCustomToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserCustomToolResult))]
#endif
        public bool IsUserCustomToolResult => UserCustomToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserCustomToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? value)
        {
            value = UserCustomToolResult;
            return IsUserCustomToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent PickUserCustomToolResult() => UserCustomToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserCustomToolResult' but the value was {ToString()}.");

        /// <summary>
        /// A stored `user.define_outcome` event. It holds the server-generated `outcome_id` that the `span.outcome_evaluation_*` events reference. Amazon Bedrock does not support outcomes: a request that sends this event fails with a 400 error. When the error has details, `error.details.error_code` is `feature_unsupported_on_platform`.<br/>
        /// Example: {"type":"user.define_outcome","id":"sevt_011CZkZSTx3mFgt7odUWmkyq","processed_at":"2026-03-15T10:02:14Z","outcome_id":"outc_011CZkZRSw2kEfs6ncTVmjxP","description":"Produce a 2-page summary as summary.md","max_iterations":3,"rubric":{"type":"text","content":"Must cover all five sections; cite sources inline."},"sent_by":null}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent? UserDefineOutcome { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent? UserDefineOutcome { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserDefineOutcome))]
#endif
        public bool IsUserDefineOutcome => UserDefineOutcome != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserDefineOutcome(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent? value)
        {
            value = UserDefineOutcome;
            return IsUserDefineOutcome;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent PickUserDefineOutcome() => UserDefineOutcome is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserDefineOutcome' but the value was {ToString()}.");

        /// <summary>
        /// Event sent by the client providing the result of an agent-toolset tool execution. Only valid on `self_hosted` environments, where sandbox-routed tools are executed by the client rather than the server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsUserToolResultEvent? UserToolResult { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsUserToolResultEvent? UserToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserToolResult))]
#endif
        public bool IsUserToolResult => UserToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsUserToolResultEvent? value)
        {
            value = UserToolResult;
            return IsUserToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsUserToolResultEvent PickUserToolResult() => UserToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserToolResult' but the value was {ToString()}.");

        /// <summary>
        /// A mid-conversation system message event. Carries system-role content that is appended to the session as a `role: "system"` turn.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? SystemMessage { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? SystemMessage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SystemMessage))]
#endif
        public bool IsSystemMessage => SystemMessage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSystemMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? value)
        {
            value = SystemMessage;
            return IsSystemMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent PickSystemMessage() => SystemMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SystemMessage' but the value was {ToString()}.");

        /// <summary>
        /// Event emitted when the agent calls a custom tool. When `evaluated_permission` is present, act on it as soon as this event arrives, without waiting for `session.status_idle`: on `allow`, run the tool and send `user.custom_tool_result`; on `ask`, send `user.tool_confirmation`; on `deny`, do not run the tool. The session stays `running` while it has other work to do, so an idle event for this call can come much later, or never. When `evaluated_permission` is absent, no decision is shown and the server may have refused the call: run it only once a `session.status_idle` lists its id in `stop_reason.event_ids`, even if that takes a long time or never happens. In either case, the server can close a call before the client answers it, for example at an interrupt: a result for this event's id that the client did not send then appears on the thread that made the call. The call is then over: do not start the tool, stop it if it is running, and send nothing more for this id.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent? AgentCustomToolUse { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent? AgentCustomToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentCustomToolUse))]
#endif
        public bool IsAgentCustomToolUse => AgentCustomToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentCustomToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent? value)
        {
            value = AgentCustomToolUse;
            return IsAgentCustomToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent PickAgentCustomToolUse() => AgentCustomToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentCustomToolUse' but the value was {ToString()}.");

        /// <summary>
        /// An agent response event in the session conversation.<br/>
        /// Example: {"type":"agent.message","id":"sevt_011CZkZHPq1jCdq5mbRTjiVn","content":[{"type":"text","text":"Let me look up order #1234 for you."}],"processed_at":"2026-03-15T10:00:00Z"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentMessageEvent? AgentMessage { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentMessageEvent? AgentMessage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentMessage))]
#endif
        public bool IsAgentMessage => AgentMessage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentMessageEvent? value)
        {
            value = AgentMessage;
            return IsAgentMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentMessageEvent PickAgentMessage() => AgentMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentMessage' but the value was {ToString()}.");

        /// <summary>
        /// Indicates the agent is making forward progress via extended thinking. A progress signal, not a content carrier.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentThinkingEvent? AgentThinking { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentThinkingEvent? AgentThinking { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThinking))]
#endif
        public bool IsAgentThinking => AgentThinking != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThinking(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentThinkingEvent? value)
        {
            value = AgentThinking;
            return IsAgentThinking;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentThinkingEvent PickAgentThinking() => AgentThinking is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThinking' but the value was {ToString()}.");

        /// <summary>
        /// Event emitted when the agent invokes a tool provided by an MCP server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent? AgentMcpToolUse { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent? AgentMcpToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentMcpToolUse))]
#endif
        public bool IsAgentMcpToolUse => AgentMcpToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentMcpToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent? value)
        {
            value = AgentMcpToolUse;
            return IsAgentMcpToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent PickAgentMcpToolUse() => AgentMcpToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentMcpToolUse' but the value was {ToString()}.");

        /// <summary>
        /// Event representing the result of an MCP tool execution.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent? AgentMcpToolResult { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent? AgentMcpToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentMcpToolResult))]
#endif
        public bool IsAgentMcpToolResult => AgentMcpToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentMcpToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent? value)
        {
            value = AgentMcpToolResult;
            return IsAgentMcpToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent PickAgentMcpToolResult() => AgentMcpToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentMcpToolResult' but the value was {ToString()}.");

        /// <summary>
        /// Event emitted when the agent invokes a built-in agent tool.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentToolUseEvent? AgentToolUse { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentToolUseEvent? AgentToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentToolUse))]
#endif
        public bool IsAgentToolUse => AgentToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentToolUseEvent? value)
        {
            value = AgentToolUse;
            return IsAgentToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentToolUseEvent PickAgentToolUse() => AgentToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentToolUse' but the value was {ToString()}.");

        /// <summary>
        /// The result of a tool call that the service ran or ended itself, such as a memory tool call, or a built-in tool call that was interrupted or denied. A call that goes to the sandbox normally gets a `user.tool_result` event instead, even when the sandbox does not start or stops answering. Clients cannot send either event.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent? AgentToolResult { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent? AgentToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentToolResult))]
#endif
        public bool IsAgentToolResult => AgentToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent? value)
        {
            value = AgentToolResult;
            return IsAgentToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent PickAgentToolResult() => AgentToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentToolResult' but the value was {ToString()}.");

        /// <summary>
        /// Delivery event written to the target thread's input stream when an agent-to-agent message arrives.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent? AgentThreadMessageReceived { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent? AgentThreadMessageReceived { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThreadMessageReceived))]
#endif
        public bool IsAgentThreadMessageReceived => AgentThreadMessageReceived != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThreadMessageReceived(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent? value)
        {
            value = AgentThreadMessageReceived;
            return IsAgentThreadMessageReceived;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent PickAgentThreadMessageReceived() => AgentThreadMessageReceived is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThreadMessageReceived' but the value was {ToString()}.");

        /// <summary>
        /// Observability event emitted to the sender's output stream when an agent-to-agent message is sent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent? AgentThreadMessageSent { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent? AgentThreadMessageSent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThreadMessageSent))]
#endif
        public bool IsAgentThreadMessageSent => AgentThreadMessageSent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThreadMessageSent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent? value)
        {
            value = AgentThreadMessageSent;
            return IsAgentThreadMessageSent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent PickAgentThreadMessageSent() => AgentThreadMessageSent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThreadMessageSent' but the value was {ToString()}.");

        /// <summary>
        /// Indicates that context compaction (summarization) occurred during the session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent? AgentThreadContextCompacted { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent? AgentThreadContextCompacted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentThreadContextCompacted))]
#endif
        public bool IsAgentThreadContextCompacted => AgentThreadContextCompacted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentThreadContextCompacted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent? value)
        {
            value = AgentThreadContextCompacted;
            return IsAgentThreadContextCompacted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent PickAgentThreadContextCompacted() => AgentThreadContextCompacted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentThreadContextCompacted' but the value was {ToString()}.");

        /// <summary>
        /// An error event indicating a problem occurred during session execution.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent? SessionError { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent? SessionError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionError))]
#endif
        public bool IsSessionError => SessionError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent? value)
        {
            value = SessionError;
            return IsSessionError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent PickSessionError() => SessionError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionError' but the value was {ToString()}.");

        /// <summary>
        /// Indicates the session is recovering from an error state and is rescheduled for execution.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent? SessionStatusRescheduled { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent? SessionStatusRescheduled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionStatusRescheduled))]
#endif
        public bool IsSessionStatusRescheduled => SessionStatusRescheduled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionStatusRescheduled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent? value)
        {
            value = SessionStatusRescheduled;
            return IsSessionStatusRescheduled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent PickSessionStatusRescheduled() => SessionStatusRescheduled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionStatusRescheduled' but the value was {ToString()}.");

        /// <summary>
        /// Indicates the session is actively running and the agent is working.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent? SessionStatusRunning { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent? SessionStatusRunning { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionStatusRunning))]
#endif
        public bool IsSessionStatusRunning => SessionStatusRunning != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionStatusRunning(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent? value)
        {
            value = SessionStatusRunning;
            return IsSessionStatusRunning;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent PickSessionStatusRunning() => SessionStatusRunning is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionStatusRunning' but the value was {ToString()}.");

        /// <summary>
        /// Indicates the agent has paused and is awaiting user input.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent? SessionStatusIdle { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent? SessionStatusIdle { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionStatusIdle))]
#endif
        public bool IsSessionStatusIdle => SessionStatusIdle != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionStatusIdle(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent? value)
        {
            value = SessionStatusIdle;
            return IsSessionStatusIdle;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent PickSessionStatusIdle() => SessionStatusIdle is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionStatusIdle' but the value was {ToString()}.");

        /// <summary>
        /// Indicates the session has terminated, either due to an error or completion.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent? SessionStatusTerminated { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent? SessionStatusTerminated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionStatusTerminated))]
#endif
        public bool IsSessionStatusTerminated => SessionStatusTerminated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionStatusTerminated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent? value)
        {
            value = SessionStatusTerminated;
            return IsSessionStatusTerminated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent PickSessionStatusTerminated() => SessionStatusTerminated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionStatusTerminated' but the value was {ToString()}.");

        /// <summary>
        /// Emitted when a child thread is created. Written to the parent thread's output stream so clients observing the session see child creation.<br/>
        /// Example: {"type":"session.thread_created","id":"sevt_011CZkZWXb7pJkx1shYaqoCu","session_thread_id":"sthr_011CZkZVWa6oJjw1rgXZpnBt","processed_at":"2026-03-15T10:00:00Z","agent_name":"Researcher","workflow_run_id":null}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent? SessionThreadCreated { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent? SessionThreadCreated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionThreadCreated))]
#endif
        public bool IsSessionThreadCreated => SessionThreadCreated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionThreadCreated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent? value)
        {
            value = SessionThreadCreated;
            return IsSessionThreadCreated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent PickSessionThreadCreated() => SessionThreadCreated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionThreadCreated' but the value was {ToString()}.");

        /// <summary>
        /// A session thread has begun executing. Emitted on the thread's own stream and cross-posted to the primary stream for child threads.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent? SessionThreadStatusRunning { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent? SessionThreadStatusRunning { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionThreadStatusRunning))]
#endif
        public bool IsSessionThreadStatusRunning => SessionThreadStatusRunning != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionThreadStatusRunning(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent? value)
        {
            value = SessionThreadStatusRunning;
            return IsSessionThreadStatusRunning;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent PickSessionThreadStatusRunning() => SessionThreadStatusRunning is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionThreadStatusRunning' but the value was {ToString()}.");

        /// <summary>
        /// A session thread has yielded and is awaiting input. Emitted on the thread's own stream and cross-posted to the primary stream for child threads.<br/>
        /// Example: {"type":"session.thread_status_idle","id":"sevt_011CZkZXYc8qKmy2tiZbrpDv","session_thread_id":"sthr_011CZkZVWa6oJjw1rgXZpnBt","processed_at":"2026-03-15T10:00:00Z","agent_name":"Researcher","stop_reason":{"type":"end_turn"},"stop_details":null}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent? SessionThreadStatusIdle { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent? SessionThreadStatusIdle { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionThreadStatusIdle))]
#endif
        public bool IsSessionThreadStatusIdle => SessionThreadStatusIdle != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionThreadStatusIdle(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent? value)
        {
            value = SessionThreadStatusIdle;
            return IsSessionThreadStatusIdle;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent PickSessionThreadStatusIdle() => SessionThreadStatusIdle is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionThreadStatusIdle' but the value was {ToString()}.");

        /// <summary>
        /// A session thread has terminated and will accept no further input. Emitted on the thread's own stream and cross-posted to the primary stream for child threads.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent? SessionThreadStatusTerminated { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent? SessionThreadStatusTerminated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionThreadStatusTerminated))]
#endif
        public bool IsSessionThreadStatusTerminated => SessionThreadStatusTerminated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionThreadStatusTerminated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent? value)
        {
            value = SessionThreadStatusTerminated;
            return IsSessionThreadStatusTerminated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent PickSessionThreadStatusTerminated() => SessionThreadStatusTerminated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionThreadStatusTerminated' but the value was {ToString()}.");

        /// <summary>
        /// A session thread hit a transient error and is retrying automatically. Emitted on the thread's own stream and cross-posted to the primary stream for child threads.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent? SessionThreadStatusRescheduled { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent? SessionThreadStatusRescheduled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionThreadStatusRescheduled))]
#endif
        public bool IsSessionThreadStatusRescheduled => SessionThreadStatusRescheduled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionThreadStatusRescheduled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent? value)
        {
            value = SessionThreadStatusRescheduled;
            return IsSessionThreadStatusRescheduled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent PickSessionThreadStatusRescheduled() => SessionThreadStatusRescheduled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionThreadStatusRescheduled' but the value was {ToString()}.");

        /// <summary>
        /// Emitted when a session update changed at least one field. The new configuration applies from the next turn.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent? SessionUpdated { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent? SessionUpdated { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionUpdated))]
#endif
        public bool IsSessionUpdated => SessionUpdated != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionUpdated(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent? value)
        {
            value = SessionUpdated;
            return IsSessionUpdated;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent PickSessionUpdated() => SessionUpdated is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionUpdated' but the value was {ToString()}.");

        /// <summary>
        /// Emitted when a session has been deleted. Terminates any active event stream — no further events will be emitted for this session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionDeletedEvent? SessionDeleted { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionDeletedEvent? SessionDeleted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionDeleted))]
#endif
        public bool IsSessionDeleted => SessionDeleted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionDeleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionDeletedEvent? value)
        {
            value = SessionDeleted;
            return IsSessionDeleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionDeletedEvent PickSessionDeleted() => SessionDeleted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionDeleted' but the value was {ToString()}.");

        /// <summary>
        /// Periodic snapshot of the session's cumulative usage and tracked list cost.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionUsageEvent? SessionUsage { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionUsageEvent? SessionUsage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionUsage))]
#endif
        public bool IsSessionUsage => SessionUsage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionUsage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionUsageEvent? value)
        {
            value = SessionUsage;
            return IsSessionUsage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionUsageEvent PickSessionUsage() => SessionUsage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionUsage' but the value was {ToString()}.");

        /// <summary>
        /// An MCP server needs a person to act before it can finish a tool call, for example to sign in or give consent at a link. MCP calls this an elicitation. The person is the one who signed in through an identity provider and created the session: the `person_actor` in the session's `created_by`. The service sends this event only on a session that a person created and whose agent names a gateway that takes the person's token. On any other session, for example one whose `created_by` is a `role_actor`, a tool call whose MCP server asks ends with an error result.<br/>
        /// Show the request to the person, then send a `user.mcp_elicitation_response` event. Until then, or until a `user.interrupt` reaches the thread, the call waits. Such an interrupt ends the tool call with an error result, and the service applies no answer after it. The wait has no default answer and no time limit, but you can answer only while the session accepts events: a terminated or archived session accepts none. If the person needs a new link, send `accept`. A new link comes only if the MCP server asks again.<br/>
        /// Act on this event when it arrives. Do not wait for `session.status_idle`, which comes only when every thread is idle. The `session.thread_status_idle` event of the waiting thread has `stop_reason.type` `requires_action`, and its `stop_reason.event_ids` holds this event's id.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent? AgentMcpElicitation { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent? AgentMcpElicitation { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentMcpElicitation))]
#endif
        public bool IsAgentMcpElicitation => AgentMcpElicitation != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentMcpElicitation(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent? value)
        {
            value = AgentMcpElicitation;
            return IsAgentMcpElicitation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent PickAgentMcpElicitation() => AgentMcpElicitation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentMcpElicitation' but the value was {ToString()}.");

        /// <summary>
        /// An answer to an `agent.mcp_elicitation`, as the service returns it. The event list holds only the answer that the service applied. The response to your send-events request holds this event for every answer, even for an answer that the service did not apply.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? UserMcpElicitationResponse { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? UserMcpElicitationResponse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserMcpElicitationResponse))]
#endif
        public bool IsUserMcpElicitationResponse => UserMcpElicitationResponse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserMcpElicitationResponse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? value)
        {
            value = UserMcpElicitationResponse;
            return IsUserMcpElicitationResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent PickUserMcpElicitationResponse() => UserMcpElicitationResponse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserMcpElicitationResponse' but the value was {ToString()}.");

        /// <summary>
        /// Emitted when a model request is initiated by the agent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent? SpanModelRequestStart { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent? SpanModelRequestStart { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpanModelRequestStart))]
#endif
        public bool IsSpanModelRequestStart => SpanModelRequestStart != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpanModelRequestStart(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent? value)
        {
            value = SpanModelRequestStart;
            return IsSpanModelRequestStart;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent PickSpanModelRequestStart() => SpanModelRequestStart is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpanModelRequestStart' but the value was {ToString()}.");

        /// <summary>
        /// Emitted when a model request completes.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent? SpanModelRequestEnd { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent? SpanModelRequestEnd { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpanModelRequestEnd))]
#endif
        public bool IsSpanModelRequestEnd => SpanModelRequestEnd != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpanModelRequestEnd(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent? value)
        {
            value = SpanModelRequestEnd;
            return IsSpanModelRequestEnd;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent PickSpanModelRequestEnd() => SpanModelRequestEnd is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpanModelRequestEnd' but the value was {ToString()}.");

        /// <summary>
        /// Emitted when an outcome evaluation cycle begins.<br/>
        /// Example: {"type":"span.outcome_evaluation_start","id":"sevt_011CZkZTUy4mGhu8peVXnmzr","processed_at":"2026-03-15T10:02:14Z","iteration":0,"outcome_id":"outc_011CZkZRSw2kEfs6ncTVmjxP"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent? SpanOutcomeEvaluationStart { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent? SpanOutcomeEvaluationStart { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpanOutcomeEvaluationStart))]
#endif
        public bool IsSpanOutcomeEvaluationStart => SpanOutcomeEvaluationStart != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpanOutcomeEvaluationStart(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent? value)
        {
            value = SpanOutcomeEvaluationStart;
            return IsSpanOutcomeEvaluationStart;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent PickSpanOutcomeEvaluationStart() => SpanOutcomeEvaluationStart is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpanOutcomeEvaluationStart' but the value was {ToString()}.");

        /// <summary>
        /// Periodic heartbeat emitted while an outcome evaluation cycle is in progress. Distinguishes 'evaluation is actively running' from 'evaluation is stuck' between the corresponding `span.outcome_evaluation_start` and `span.outcome_evaluation_end` events.<br/>
        /// Example: {"type":"span.outcome_evaluation_ongoing","id":"sevt_011CZkZbCG2uPpc6xmDfvTzh","processed_at":"2026-03-15T10:02:14Z","iteration":0,"outcome_id":"outc_011CZkZRSw2kEfs6ncTVmjxP"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent? SpanOutcomeEvaluationOngoing { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent? SpanOutcomeEvaluationOngoing { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpanOutcomeEvaluationOngoing))]
#endif
        public bool IsSpanOutcomeEvaluationOngoing => SpanOutcomeEvaluationOngoing != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpanOutcomeEvaluationOngoing(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent? value)
        {
            value = SpanOutcomeEvaluationOngoing;
            return IsSpanOutcomeEvaluationOngoing;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent PickSpanOutcomeEvaluationOngoing() => SpanOutcomeEvaluationOngoing is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpanOutcomeEvaluationOngoing' but the value was {ToString()}.");

        /// <summary>
        /// Emitted when an outcome evaluation cycle completes. Carries the verdict and aggregate token usage. A verdict of `needs_revision` means another evaluation cycle follows; `satisfied`, `max_iterations_reached`, `failed`, or `interrupted` are terminal — no further evaluation cycles follow.<br/>
        /// Example: {"type":"span.outcome_evaluation_end","id":"sevt_011CZkZUVz5nHiv9qfWYomas","processed_at":"2026-03-15T10:02:31Z","outcome_evaluation_start_id":"sevt_011CZkZTUy4mGhu8peVXnmzr","iteration":0,"result":"satisfied","explanation":"All five sections present with inline citations.","usage":{"input_tokens":1842,"output_tokens":213,"cache_creation_input_tokens":0,"cache_read_input_tokens":1536},"outcome_id":"outc_011CZkZRSw2kEfs6ncTVmjxP"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent? SpanOutcomeEvaluationEnd { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent? SpanOutcomeEvaluationEnd { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpanOutcomeEvaluationEnd))]
#endif
        public bool IsSpanOutcomeEvaluationEnd => SpanOutcomeEvaluationEnd != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpanOutcomeEvaluationEnd(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent? value)
        {
            value = SpanOutcomeEvaluationEnd;
            return IsSpanOutcomeEvaluationEnd;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent PickSpanOutcomeEvaluationEnd() => SpanOutcomeEvaluationEnd is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpanOutcomeEvaluationEnd' but the value was {ToString()}.");

        /// <summary>
        /// Opens a preview of a buffered event. Carries the previewed event's type and id only. Followed by zero or more event_delta events with the same event id, normally concluded by the buffered event carrying that id. If the producing model request ends without that event (an error or interrupt mid-stream), its terminal span.model_request_end closes the preview. Only sent on stream connections that opt in via event_deltas; never appears in event history.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsEventStartEvent? EventStart { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsEventStartEvent? EventStart { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EventStart))]
#endif
        public bool IsEventStart => EventStart != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEventStart(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsEventStartEvent? value)
        {
            value = EventStart;
            return IsEventStart;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsEventStartEvent PickEventStart() => EventStart is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EventStart' but the value was {ToString()}.");

        /// <summary>
        /// An incremental update to an event that is still being streamed. Deltas are best-effort and may stop early; when the buffered event with id == event_id is produced it carries the complete content. A model request that ends early (an error or interrupt) produces no buffered event — its terminal span.model_request_end closes the preview. Only sent on stream connections that opt in via event_deltas; never appears in event history.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsEventDeltaEvent? EventDelta { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsEventDeltaEvent? EventDelta { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EventDelta))]
#endif
        public bool IsEventDelta => EventDelta != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEventDelta(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsEventDeltaEvent? value)
        {
            value = EventDelta;
            return IsEventDelta;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsEventDeltaEvent PickEventDelta() => EventDelta is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EventDelta' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.UserMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? value)
        {
            UserMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromUserMessage(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.UserInterrupt;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? value)
        {
            UserInterrupt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromUserInterrupt(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.UserToolConfirmation;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? value)
        {
            UserToolConfirmation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromUserToolConfirmation(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.UserCustomToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? value)
        {
            UserCustomToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromUserCustomToolResult(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.UserDefineOutcome;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent? value)
        {
            UserDefineOutcome = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromUserDefineOutcome(global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsUserToolResultEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsUserToolResultEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsUserToolResultEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.UserToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsUserToolResultEvent? value)
        {
            UserToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromUserToolResult(global::Anthropic.BetaManagedAgentsUserToolResultEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SystemMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? value)
        {
            SystemMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSystemMessage(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentCustomToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent? value)
        {
            AgentCustomToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentCustomToolUse(global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentMessageEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentMessageEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentMessageEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentMessageEvent? value)
        {
            AgentMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentMessage(global::Anthropic.BetaManagedAgentsAgentMessageEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThinkingEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentThinkingEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentThinkingEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentThinking;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThinkingEvent? value)
        {
            AgentThinking = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentThinking(global::Anthropic.BetaManagedAgentsAgentThinkingEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentMcpToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent? value)
        {
            AgentMcpToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentMcpToolUse(global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentMcpToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent? value)
        {
            AgentMcpToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentMcpToolResult(global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentToolUseEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentToolUseEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentToolUseEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentToolUseEvent? value)
        {
            AgentToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentToolUse(global::Anthropic.BetaManagedAgentsAgentToolUseEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent? value)
        {
            AgentToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentToolResult(global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentThreadMessageReceived;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent? value)
        {
            AgentThreadMessageReceived = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentThreadMessageReceived(global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentThreadMessageSent;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent? value)
        {
            AgentThreadMessageSent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentThreadMessageSent(global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentThreadContextCompacted;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent? value)
        {
            AgentThreadContextCompacted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentThreadContextCompacted(global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionError;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent? value)
        {
            SessionError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionError(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionStatusRescheduled;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent? value)
        {
            SessionStatusRescheduled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionStatusRescheduled(global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionStatusRunning;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent? value)
        {
            SessionStatusRunning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionStatusRunning(global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionStatusIdle;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent? value)
        {
            SessionStatusIdle = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionStatusIdle(global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionStatusTerminated;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent? value)
        {
            SessionStatusTerminated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionStatusTerminated(global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionThreadCreated;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent? value)
        {
            SessionThreadCreated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionThreadCreated(global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionThreadStatusRunning;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent? value)
        {
            SessionThreadStatusRunning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionThreadStatusRunning(global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionThreadStatusIdle;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent? value)
        {
            SessionThreadStatusIdle = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionThreadStatusIdle(global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionThreadStatusTerminated;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent? value)
        {
            SessionThreadStatusTerminated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionThreadStatusTerminated(global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionThreadStatusRescheduled;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent? value)
        {
            SessionThreadStatusRescheduled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionThreadStatusRescheduled(global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionUpdated;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent? value)
        {
            SessionUpdated = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionUpdated(global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionDeletedEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionDeletedEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionDeletedEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionDeleted;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionDeletedEvent? value)
        {
            SessionDeleted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionDeleted(global::Anthropic.BetaManagedAgentsSessionDeletedEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionUsageEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSessionUsageEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionUsageEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SessionUsage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSessionUsageEvent? value)
        {
            SessionUsage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSessionUsage(global::Anthropic.BetaManagedAgentsSessionUsageEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.AgentMcpElicitation;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent? value)
        {
            AgentMcpElicitation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromAgentMcpElicitation(global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.UserMcpElicitationResponse;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? value)
        {
            UserMcpElicitationResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromUserMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SpanModelRequestStart;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent? value)
        {
            SpanModelRequestStart = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSpanModelRequestStart(global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SpanModelRequestEnd;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent? value)
        {
            SpanModelRequestEnd = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSpanModelRequestEnd(global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SpanOutcomeEvaluationStart;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent? value)
        {
            SpanOutcomeEvaluationStart = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSpanOutcomeEvaluationStart(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SpanOutcomeEvaluationOngoing;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent? value)
        {
            SpanOutcomeEvaluationOngoing = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSpanOutcomeEvaluationOngoing(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.SpanOutcomeEvaluationEnd;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent? value)
        {
            SpanOutcomeEvaluationEnd = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromSpanOutcomeEvaluationEnd(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsEventStartEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsEventStartEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsEventStartEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.EventStart;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsEventStartEvent? value)
        {
            EventStart = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromEventStart(global::Anthropic.BetaManagedAgentsEventStartEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsEventDeltaEvent value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse((global::Anthropic.BetaManagedAgentsEventDeltaEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsEventDeltaEvent?(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse @this) => @this.EventDelta;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(global::Anthropic.BetaManagedAgentsEventDeltaEvent? value)
        {
            EventDelta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsStreamBedrockSessionThreadEventsResponse FromEventDelta(global::Anthropic.BetaManagedAgentsEventDeltaEvent? value) => new BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsStreamBedrockSessionThreadEventsResponse(
            global::Anthropic.BetaManagedAgentsStreamBedrockSessionThreadEventsResponseDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? userMessage,
            global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? userInterrupt,
            global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? userToolConfirmation,
            global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? userCustomToolResult,
            global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent? userDefineOutcome,
            global::Anthropic.BetaManagedAgentsUserToolResultEvent? userToolResult,
            global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? systemMessage,
            global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent? agentCustomToolUse,
            global::Anthropic.BetaManagedAgentsAgentMessageEvent? agentMessage,
            global::Anthropic.BetaManagedAgentsAgentThinkingEvent? agentThinking,
            global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent? agentMcpToolUse,
            global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent? agentMcpToolResult,
            global::Anthropic.BetaManagedAgentsAgentToolUseEvent? agentToolUse,
            global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent? agentToolResult,
            global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent? agentThreadMessageReceived,
            global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent? agentThreadMessageSent,
            global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent? agentThreadContextCompacted,
            global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent? sessionError,
            global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent? sessionStatusRescheduled,
            global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent? sessionStatusRunning,
            global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent? sessionStatusIdle,
            global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent? sessionStatusTerminated,
            global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent? sessionThreadCreated,
            global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent? sessionThreadStatusRunning,
            global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent? sessionThreadStatusIdle,
            global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent? sessionThreadStatusTerminated,
            global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent? sessionThreadStatusRescheduled,
            global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent? sessionUpdated,
            global::Anthropic.BetaManagedAgentsSessionDeletedEvent? sessionDeleted,
            global::Anthropic.BetaManagedAgentsSessionUsageEvent? sessionUsage,
            global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent? agentMcpElicitation,
            global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? userMcpElicitationResponse,
            global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent? spanModelRequestStart,
            global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent? spanModelRequestEnd,
            global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent? spanOutcomeEvaluationStart,
            global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent? spanOutcomeEvaluationOngoing,
            global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent? spanOutcomeEvaluationEnd,
            global::Anthropic.BetaManagedAgentsEventStartEvent? eventStart,
            global::Anthropic.BetaManagedAgentsEventDeltaEvent? eventDelta
            )
        {
            Type = type;

            UserMessage = userMessage;
            UserInterrupt = userInterrupt;
            UserToolConfirmation = userToolConfirmation;
            UserCustomToolResult = userCustomToolResult;
            UserDefineOutcome = userDefineOutcome;
            UserToolResult = userToolResult;
            SystemMessage = systemMessage;
            AgentCustomToolUse = agentCustomToolUse;
            AgentMessage = agentMessage;
            AgentThinking = agentThinking;
            AgentMcpToolUse = agentMcpToolUse;
            AgentMcpToolResult = agentMcpToolResult;
            AgentToolUse = agentToolUse;
            AgentToolResult = agentToolResult;
            AgentThreadMessageReceived = agentThreadMessageReceived;
            AgentThreadMessageSent = agentThreadMessageSent;
            AgentThreadContextCompacted = agentThreadContextCompacted;
            SessionError = sessionError;
            SessionStatusRescheduled = sessionStatusRescheduled;
            SessionStatusRunning = sessionStatusRunning;
            SessionStatusIdle = sessionStatusIdle;
            SessionStatusTerminated = sessionStatusTerminated;
            SessionThreadCreated = sessionThreadCreated;
            SessionThreadStatusRunning = sessionThreadStatusRunning;
            SessionThreadStatusIdle = sessionThreadStatusIdle;
            SessionThreadStatusTerminated = sessionThreadStatusTerminated;
            SessionThreadStatusRescheduled = sessionThreadStatusRescheduled;
            SessionUpdated = sessionUpdated;
            SessionDeleted = sessionDeleted;
            SessionUsage = sessionUsage;
            AgentMcpElicitation = agentMcpElicitation;
            UserMcpElicitationResponse = userMcpElicitationResponse;
            SpanModelRequestStart = spanModelRequestStart;
            SpanModelRequestEnd = spanModelRequestEnd;
            SpanOutcomeEvaluationStart = spanOutcomeEvaluationStart;
            SpanOutcomeEvaluationOngoing = spanOutcomeEvaluationOngoing;
            SpanOutcomeEvaluationEnd = spanOutcomeEvaluationEnd;
            EventStart = eventStart;
            EventDelta = eventDelta;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            EventDelta as object ??
            EventStart as object ??
            SpanOutcomeEvaluationEnd as object ??
            SpanOutcomeEvaluationOngoing as object ??
            SpanOutcomeEvaluationStart as object ??
            SpanModelRequestEnd as object ??
            SpanModelRequestStart as object ??
            UserMcpElicitationResponse as object ??
            AgentMcpElicitation as object ??
            SessionUsage as object ??
            SessionDeleted as object ??
            SessionUpdated as object ??
            SessionThreadStatusRescheduled as object ??
            SessionThreadStatusTerminated as object ??
            SessionThreadStatusIdle as object ??
            SessionThreadStatusRunning as object ??
            SessionThreadCreated as object ??
            SessionStatusTerminated as object ??
            SessionStatusIdle as object ??
            SessionStatusRunning as object ??
            SessionStatusRescheduled as object ??
            SessionError as object ??
            AgentThreadContextCompacted as object ??
            AgentThreadMessageSent as object ??
            AgentThreadMessageReceived as object ??
            AgentToolResult as object ??
            AgentToolUse as object ??
            AgentMcpToolResult as object ??
            AgentMcpToolUse as object ??
            AgentThinking as object ??
            AgentMessage as object ??
            AgentCustomToolUse as object ??
            SystemMessage as object ??
            UserToolResult as object ??
            UserDefineOutcome as object ??
            UserCustomToolResult as object ??
            UserToolConfirmation as object ??
            UserInterrupt as object ??
            UserMessage as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UserMessage?.ToString() ??
            UserInterrupt?.ToString() ??
            UserToolConfirmation?.ToString() ??
            UserCustomToolResult?.ToString() ??
            UserDefineOutcome?.ToString() ??
            UserToolResult?.ToString() ??
            SystemMessage?.ToString() ??
            AgentCustomToolUse?.ToString() ??
            AgentMessage?.ToString() ??
            AgentThinking?.ToString() ??
            AgentMcpToolUse?.ToString() ??
            AgentMcpToolResult?.ToString() ??
            AgentToolUse?.ToString() ??
            AgentToolResult?.ToString() ??
            AgentThreadMessageReceived?.ToString() ??
            AgentThreadMessageSent?.ToString() ??
            AgentThreadContextCompacted?.ToString() ??
            SessionError?.ToString() ??
            SessionStatusRescheduled?.ToString() ??
            SessionStatusRunning?.ToString() ??
            SessionStatusIdle?.ToString() ??
            SessionStatusTerminated?.ToString() ??
            SessionThreadCreated?.ToString() ??
            SessionThreadStatusRunning?.ToString() ??
            SessionThreadStatusIdle?.ToString() ??
            SessionThreadStatusTerminated?.ToString() ??
            SessionThreadStatusRescheduled?.ToString() ??
            SessionUpdated?.ToString() ??
            SessionDeleted?.ToString() ??
            SessionUsage?.ToString() ??
            AgentMcpElicitation?.ToString() ??
            UserMcpElicitationResponse?.ToString() ??
            SpanModelRequestStart?.ToString() ??
            SpanModelRequestEnd?.ToString() ??
            SpanOutcomeEvaluationStart?.ToString() ??
            SpanOutcomeEvaluationOngoing?.ToString() ??
            SpanOutcomeEvaluationEnd?.ToString() ??
            EventStart?.ToString() ??
            EventDelta?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && IsSpanOutcomeEvaluationEnd && !IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && IsEventStart && !IsEventDelta || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsUserDefineOutcome && !IsUserToolResult && !IsSystemMessage && !IsAgentCustomToolUse && !IsAgentMessage && !IsAgentThinking && !IsAgentMcpToolUse && !IsAgentMcpToolResult && !IsAgentToolUse && !IsAgentToolResult && !IsAgentThreadMessageReceived && !IsAgentThreadMessageSent && !IsAgentThreadContextCompacted && !IsSessionError && !IsSessionStatusRescheduled && !IsSessionStatusRunning && !IsSessionStatusIdle && !IsSessionStatusTerminated && !IsSessionThreadCreated && !IsSessionThreadStatusRunning && !IsSessionThreadStatusIdle && !IsSessionThreadStatusTerminated && !IsSessionThreadStatusRescheduled && !IsSessionUpdated && !IsSessionDeleted && !IsSessionUsage && !IsAgentMcpElicitation && !IsUserMcpElicitationResponse && !IsSpanModelRequestStart && !IsSpanModelRequestEnd && !IsSpanOutcomeEvaluationStart && !IsSpanOutcomeEvaluationOngoing && !IsSpanOutcomeEvaluationEnd && !IsEventStart && IsEventDelta;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent, TResult>? userMessage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent, TResult>? userInterrupt = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent, TResult>? userToolConfirmation = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent, TResult>? userCustomToolResult = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent, TResult>? userDefineOutcome = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsUserToolResultEvent, TResult>? userToolResult = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent, TResult>? systemMessage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent, TResult>? agentCustomToolUse = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentMessageEvent, TResult>? agentMessage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentThinkingEvent, TResult>? agentThinking = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent, TResult>? agentMcpToolUse = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent, TResult>? agentMcpToolResult = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentToolUseEvent, TResult>? agentToolUse = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent, TResult>? agentToolResult = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent, TResult>? agentThreadMessageReceived = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent, TResult>? agentThreadMessageSent = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent, TResult>? agentThreadContextCompacted = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent, TResult>? sessionError = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent, TResult>? sessionStatusRescheduled = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent, TResult>? sessionStatusRunning = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent, TResult>? sessionStatusIdle = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent, TResult>? sessionStatusTerminated = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent, TResult>? sessionThreadCreated = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent, TResult>? sessionThreadStatusRunning = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent, TResult>? sessionThreadStatusIdle = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent, TResult>? sessionThreadStatusTerminated = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent, TResult>? sessionThreadStatusRescheduled = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent, TResult>? sessionUpdated = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionDeletedEvent, TResult>? sessionDeleted = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionUsageEvent, TResult>? sessionUsage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent, TResult>? agentMcpElicitation = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent, TResult>? userMcpElicitationResponse = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent, TResult>? spanModelRequestStart = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent, TResult>? spanModelRequestEnd = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent, TResult>? spanOutcomeEvaluationStart = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent, TResult>? spanOutcomeEvaluationOngoing = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent, TResult>? spanOutcomeEvaluationEnd = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsEventStartEvent, TResult>? eventStart = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsEventDeltaEvent, TResult>? eventDelta = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserMessage is { } __value0 && userMessage != null)
            {
                return userMessage(__value0);
            }
            else if (UserInterrupt is { } __value1 && userInterrupt != null)
            {
                return userInterrupt(__value1);
            }
            else if (UserToolConfirmation is { } __value2 && userToolConfirmation != null)
            {
                return userToolConfirmation(__value2);
            }
            else if (UserCustomToolResult is { } __value3 && userCustomToolResult != null)
            {
                return userCustomToolResult(__value3);
            }
            else if (UserDefineOutcome is { } __value4 && userDefineOutcome != null)
            {
                return userDefineOutcome(__value4);
            }
            else if (UserToolResult is { } __value5 && userToolResult != null)
            {
                return userToolResult(__value5);
            }
            else if (SystemMessage is { } __value6 && systemMessage != null)
            {
                return systemMessage(__value6);
            }
            else if (AgentCustomToolUse is { } __value7 && agentCustomToolUse != null)
            {
                return agentCustomToolUse(__value7);
            }
            else if (AgentMessage is { } __value8 && agentMessage != null)
            {
                return agentMessage(__value8);
            }
            else if (AgentThinking is { } __value9 && agentThinking != null)
            {
                return agentThinking(__value9);
            }
            else if (AgentMcpToolUse is { } __value10 && agentMcpToolUse != null)
            {
                return agentMcpToolUse(__value10);
            }
            else if (AgentMcpToolResult is { } __value11 && agentMcpToolResult != null)
            {
                return agentMcpToolResult(__value11);
            }
            else if (AgentToolUse is { } __value12 && agentToolUse != null)
            {
                return agentToolUse(__value12);
            }
            else if (AgentToolResult is { } __value13 && agentToolResult != null)
            {
                return agentToolResult(__value13);
            }
            else if (AgentThreadMessageReceived is { } __value14 && agentThreadMessageReceived != null)
            {
                return agentThreadMessageReceived(__value14);
            }
            else if (AgentThreadMessageSent is { } __value15 && agentThreadMessageSent != null)
            {
                return agentThreadMessageSent(__value15);
            }
            else if (AgentThreadContextCompacted is { } __value16 && agentThreadContextCompacted != null)
            {
                return agentThreadContextCompacted(__value16);
            }
            else if (SessionError is { } __value17 && sessionError != null)
            {
                return sessionError(__value17);
            }
            else if (SessionStatusRescheduled is { } __value18 && sessionStatusRescheduled != null)
            {
                return sessionStatusRescheduled(__value18);
            }
            else if (SessionStatusRunning is { } __value19 && sessionStatusRunning != null)
            {
                return sessionStatusRunning(__value19);
            }
            else if (SessionStatusIdle is { } __value20 && sessionStatusIdle != null)
            {
                return sessionStatusIdle(__value20);
            }
            else if (SessionStatusTerminated is { } __value21 && sessionStatusTerminated != null)
            {
                return sessionStatusTerminated(__value21);
            }
            else if (SessionThreadCreated is { } __value22 && sessionThreadCreated != null)
            {
                return sessionThreadCreated(__value22);
            }
            else if (SessionThreadStatusRunning is { } __value23 && sessionThreadStatusRunning != null)
            {
                return sessionThreadStatusRunning(__value23);
            }
            else if (SessionThreadStatusIdle is { } __value24 && sessionThreadStatusIdle != null)
            {
                return sessionThreadStatusIdle(__value24);
            }
            else if (SessionThreadStatusTerminated is { } __value25 && sessionThreadStatusTerminated != null)
            {
                return sessionThreadStatusTerminated(__value25);
            }
            else if (SessionThreadStatusRescheduled is { } __value26 && sessionThreadStatusRescheduled != null)
            {
                return sessionThreadStatusRescheduled(__value26);
            }
            else if (SessionUpdated is { } __value27 && sessionUpdated != null)
            {
                return sessionUpdated(__value27);
            }
            else if (SessionDeleted is { } __value28 && sessionDeleted != null)
            {
                return sessionDeleted(__value28);
            }
            else if (SessionUsage is { } __value29 && sessionUsage != null)
            {
                return sessionUsage(__value29);
            }
            else if (AgentMcpElicitation is { } __value30 && agentMcpElicitation != null)
            {
                return agentMcpElicitation(__value30);
            }
            else if (UserMcpElicitationResponse is { } __value31 && userMcpElicitationResponse != null)
            {
                return userMcpElicitationResponse(__value31);
            }
            else if (SpanModelRequestStart is { } __value32 && spanModelRequestStart != null)
            {
                return spanModelRequestStart(__value32);
            }
            else if (SpanModelRequestEnd is { } __value33 && spanModelRequestEnd != null)
            {
                return spanModelRequestEnd(__value33);
            }
            else if (SpanOutcomeEvaluationStart is { } __value34 && spanOutcomeEvaluationStart != null)
            {
                return spanOutcomeEvaluationStart(__value34);
            }
            else if (SpanOutcomeEvaluationOngoing is { } __value35 && spanOutcomeEvaluationOngoing != null)
            {
                return spanOutcomeEvaluationOngoing(__value35);
            }
            else if (SpanOutcomeEvaluationEnd is { } __value36 && spanOutcomeEvaluationEnd != null)
            {
                return spanOutcomeEvaluationEnd(__value36);
            }
            else if (EventStart is { } __value37 && eventStart != null)
            {
                return eventStart(__value37);
            }
            else if (EventDelta is { } __value38 && eventDelta != null)
            {
                return eventDelta(__value38);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent>? userMessage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent>? userInterrupt = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent>? userToolConfirmation = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent>? userCustomToolResult = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent>? userDefineOutcome = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsUserToolResultEvent>? userToolResult = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent>? systemMessage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent>? agentCustomToolUse = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentMessageEvent>? agentMessage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThinkingEvent>? agentThinking = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent>? agentMcpToolUse = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent>? agentMcpToolResult = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentToolUseEvent>? agentToolUse = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent>? agentToolResult = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent>? agentThreadMessageReceived = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent>? agentThreadMessageSent = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent>? agentThreadContextCompacted = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent>? sessionError = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent>? sessionStatusRescheduled = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent>? sessionStatusRunning = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent>? sessionStatusIdle = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent>? sessionStatusTerminated = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent>? sessionThreadCreated = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent>? sessionThreadStatusRunning = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent>? sessionThreadStatusIdle = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent>? sessionThreadStatusTerminated = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent>? sessionThreadStatusRescheduled = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent>? sessionUpdated = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionDeletedEvent>? sessionDeleted = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionUsageEvent>? sessionUsage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent>? agentMcpElicitation = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>? userMcpElicitationResponse = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent>? spanModelRequestStart = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent>? spanModelRequestEnd = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent>? spanOutcomeEvaluationStart = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent>? spanOutcomeEvaluationOngoing = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent>? spanOutcomeEvaluationEnd = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsEventStartEvent>? eventStart = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsEventDeltaEvent>? eventDelta = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserMessage is { } __value0)
            {
                userMessage?.Invoke(__value0);
            }
            else if (UserInterrupt is { } __value1)
            {
                userInterrupt?.Invoke(__value1);
            }
            else if (UserToolConfirmation is { } __value2)
            {
                userToolConfirmation?.Invoke(__value2);
            }
            else if (UserCustomToolResult is { } __value3)
            {
                userCustomToolResult?.Invoke(__value3);
            }
            else if (UserDefineOutcome is { } __value4)
            {
                userDefineOutcome?.Invoke(__value4);
            }
            else if (UserToolResult is { } __value5)
            {
                userToolResult?.Invoke(__value5);
            }
            else if (SystemMessage is { } __value6)
            {
                systemMessage?.Invoke(__value6);
            }
            else if (AgentCustomToolUse is { } __value7)
            {
                agentCustomToolUse?.Invoke(__value7);
            }
            else if (AgentMessage is { } __value8)
            {
                agentMessage?.Invoke(__value8);
            }
            else if (AgentThinking is { } __value9)
            {
                agentThinking?.Invoke(__value9);
            }
            else if (AgentMcpToolUse is { } __value10)
            {
                agentMcpToolUse?.Invoke(__value10);
            }
            else if (AgentMcpToolResult is { } __value11)
            {
                agentMcpToolResult?.Invoke(__value11);
            }
            else if (AgentToolUse is { } __value12)
            {
                agentToolUse?.Invoke(__value12);
            }
            else if (AgentToolResult is { } __value13)
            {
                agentToolResult?.Invoke(__value13);
            }
            else if (AgentThreadMessageReceived is { } __value14)
            {
                agentThreadMessageReceived?.Invoke(__value14);
            }
            else if (AgentThreadMessageSent is { } __value15)
            {
                agentThreadMessageSent?.Invoke(__value15);
            }
            else if (AgentThreadContextCompacted is { } __value16)
            {
                agentThreadContextCompacted?.Invoke(__value16);
            }
            else if (SessionError is { } __value17)
            {
                sessionError?.Invoke(__value17);
            }
            else if (SessionStatusRescheduled is { } __value18)
            {
                sessionStatusRescheduled?.Invoke(__value18);
            }
            else if (SessionStatusRunning is { } __value19)
            {
                sessionStatusRunning?.Invoke(__value19);
            }
            else if (SessionStatusIdle is { } __value20)
            {
                sessionStatusIdle?.Invoke(__value20);
            }
            else if (SessionStatusTerminated is { } __value21)
            {
                sessionStatusTerminated?.Invoke(__value21);
            }
            else if (SessionThreadCreated is { } __value22)
            {
                sessionThreadCreated?.Invoke(__value22);
            }
            else if (SessionThreadStatusRunning is { } __value23)
            {
                sessionThreadStatusRunning?.Invoke(__value23);
            }
            else if (SessionThreadStatusIdle is { } __value24)
            {
                sessionThreadStatusIdle?.Invoke(__value24);
            }
            else if (SessionThreadStatusTerminated is { } __value25)
            {
                sessionThreadStatusTerminated?.Invoke(__value25);
            }
            else if (SessionThreadStatusRescheduled is { } __value26)
            {
                sessionThreadStatusRescheduled?.Invoke(__value26);
            }
            else if (SessionUpdated is { } __value27)
            {
                sessionUpdated?.Invoke(__value27);
            }
            else if (SessionDeleted is { } __value28)
            {
                sessionDeleted?.Invoke(__value28);
            }
            else if (SessionUsage is { } __value29)
            {
                sessionUsage?.Invoke(__value29);
            }
            else if (AgentMcpElicitation is { } __value30)
            {
                agentMcpElicitation?.Invoke(__value30);
            }
            else if (UserMcpElicitationResponse is { } __value31)
            {
                userMcpElicitationResponse?.Invoke(__value31);
            }
            else if (SpanModelRequestStart is { } __value32)
            {
                spanModelRequestStart?.Invoke(__value32);
            }
            else if (SpanModelRequestEnd is { } __value33)
            {
                spanModelRequestEnd?.Invoke(__value33);
            }
            else if (SpanOutcomeEvaluationStart is { } __value34)
            {
                spanOutcomeEvaluationStart?.Invoke(__value34);
            }
            else if (SpanOutcomeEvaluationOngoing is { } __value35)
            {
                spanOutcomeEvaluationOngoing?.Invoke(__value35);
            }
            else if (SpanOutcomeEvaluationEnd is { } __value36)
            {
                spanOutcomeEvaluationEnd?.Invoke(__value36);
            }
            else if (EventStart is { } __value37)
            {
                eventStart?.Invoke(__value37);
            }
            else if (EventDelta is { } __value38)
            {
                eventDelta?.Invoke(__value38);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent>? userMessage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent>? userInterrupt = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent>? userToolConfirmation = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent>? userCustomToolResult = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent>? userDefineOutcome = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsUserToolResultEvent>? userToolResult = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent>? systemMessage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent>? agentCustomToolUse = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentMessageEvent>? agentMessage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThinkingEvent>? agentThinking = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent>? agentMcpToolUse = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent>? agentMcpToolResult = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentToolUseEvent>? agentToolUse = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent>? agentToolResult = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent>? agentThreadMessageReceived = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent>? agentThreadMessageSent = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent>? agentThreadContextCompacted = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent>? sessionError = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent>? sessionStatusRescheduled = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent>? sessionStatusRunning = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent>? sessionStatusIdle = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent>? sessionStatusTerminated = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent>? sessionThreadCreated = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent>? sessionThreadStatusRunning = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent>? sessionThreadStatusIdle = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent>? sessionThreadStatusTerminated = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent>? sessionThreadStatusRescheduled = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent>? sessionUpdated = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionDeletedEvent>? sessionDeleted = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionUsageEvent>? sessionUsage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent>? agentMcpElicitation = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>? userMcpElicitationResponse = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent>? spanModelRequestStart = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent>? spanModelRequestEnd = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent>? spanOutcomeEvaluationStart = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent>? spanOutcomeEvaluationOngoing = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent>? spanOutcomeEvaluationEnd = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsEventStartEvent>? eventStart = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsEventDeltaEvent>? eventDelta = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserMessage is { } __value0)
            {
                userMessage?.Invoke(__value0);
            }
            else if (UserInterrupt is { } __value1)
            {
                userInterrupt?.Invoke(__value1);
            }
            else if (UserToolConfirmation is { } __value2)
            {
                userToolConfirmation?.Invoke(__value2);
            }
            else if (UserCustomToolResult is { } __value3)
            {
                userCustomToolResult?.Invoke(__value3);
            }
            else if (UserDefineOutcome is { } __value4)
            {
                userDefineOutcome?.Invoke(__value4);
            }
            else if (UserToolResult is { } __value5)
            {
                userToolResult?.Invoke(__value5);
            }
            else if (SystemMessage is { } __value6)
            {
                systemMessage?.Invoke(__value6);
            }
            else if (AgentCustomToolUse is { } __value7)
            {
                agentCustomToolUse?.Invoke(__value7);
            }
            else if (AgentMessage is { } __value8)
            {
                agentMessage?.Invoke(__value8);
            }
            else if (AgentThinking is { } __value9)
            {
                agentThinking?.Invoke(__value9);
            }
            else if (AgentMcpToolUse is { } __value10)
            {
                agentMcpToolUse?.Invoke(__value10);
            }
            else if (AgentMcpToolResult is { } __value11)
            {
                agentMcpToolResult?.Invoke(__value11);
            }
            else if (AgentToolUse is { } __value12)
            {
                agentToolUse?.Invoke(__value12);
            }
            else if (AgentToolResult is { } __value13)
            {
                agentToolResult?.Invoke(__value13);
            }
            else if (AgentThreadMessageReceived is { } __value14)
            {
                agentThreadMessageReceived?.Invoke(__value14);
            }
            else if (AgentThreadMessageSent is { } __value15)
            {
                agentThreadMessageSent?.Invoke(__value15);
            }
            else if (AgentThreadContextCompacted is { } __value16)
            {
                agentThreadContextCompacted?.Invoke(__value16);
            }
            else if (SessionError is { } __value17)
            {
                sessionError?.Invoke(__value17);
            }
            else if (SessionStatusRescheduled is { } __value18)
            {
                sessionStatusRescheduled?.Invoke(__value18);
            }
            else if (SessionStatusRunning is { } __value19)
            {
                sessionStatusRunning?.Invoke(__value19);
            }
            else if (SessionStatusIdle is { } __value20)
            {
                sessionStatusIdle?.Invoke(__value20);
            }
            else if (SessionStatusTerminated is { } __value21)
            {
                sessionStatusTerminated?.Invoke(__value21);
            }
            else if (SessionThreadCreated is { } __value22)
            {
                sessionThreadCreated?.Invoke(__value22);
            }
            else if (SessionThreadStatusRunning is { } __value23)
            {
                sessionThreadStatusRunning?.Invoke(__value23);
            }
            else if (SessionThreadStatusIdle is { } __value24)
            {
                sessionThreadStatusIdle?.Invoke(__value24);
            }
            else if (SessionThreadStatusTerminated is { } __value25)
            {
                sessionThreadStatusTerminated?.Invoke(__value25);
            }
            else if (SessionThreadStatusRescheduled is { } __value26)
            {
                sessionThreadStatusRescheduled?.Invoke(__value26);
            }
            else if (SessionUpdated is { } __value27)
            {
                sessionUpdated?.Invoke(__value27);
            }
            else if (SessionDeleted is { } __value28)
            {
                sessionDeleted?.Invoke(__value28);
            }
            else if (SessionUsage is { } __value29)
            {
                sessionUsage?.Invoke(__value29);
            }
            else if (AgentMcpElicitation is { } __value30)
            {
                agentMcpElicitation?.Invoke(__value30);
            }
            else if (UserMcpElicitationResponse is { } __value31)
            {
                userMcpElicitationResponse?.Invoke(__value31);
            }
            else if (SpanModelRequestStart is { } __value32)
            {
                spanModelRequestStart?.Invoke(__value32);
            }
            else if (SpanModelRequestEnd is { } __value33)
            {
                spanModelRequestEnd?.Invoke(__value33);
            }
            else if (SpanOutcomeEvaluationStart is { } __value34)
            {
                spanOutcomeEvaluationStart?.Invoke(__value34);
            }
            else if (SpanOutcomeEvaluationOngoing is { } __value35)
            {
                spanOutcomeEvaluationOngoing?.Invoke(__value35);
            }
            else if (SpanOutcomeEvaluationEnd is { } __value36)
            {
                spanOutcomeEvaluationEnd?.Invoke(__value36);
            }
            else if (EventStart is { } __value37)
            {
                eventStart?.Invoke(__value37);
            }
            else if (EventDelta is { } __value38)
            {
                eventDelta?.Invoke(__value38);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                UserMessage,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent),
                UserInterrupt,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent),
                UserToolConfirmation,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent),
                UserCustomToolResult,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent),
                UserDefineOutcome,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent),
                UserToolResult,
                typeof(global::Anthropic.BetaManagedAgentsUserToolResultEvent),
                SystemMessage,
                typeof(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent),
                AgentCustomToolUse,
                typeof(global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent),
                AgentMessage,
                typeof(global::Anthropic.BetaManagedAgentsAgentMessageEvent),
                AgentThinking,
                typeof(global::Anthropic.BetaManagedAgentsAgentThinkingEvent),
                AgentMcpToolUse,
                typeof(global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent),
                AgentMcpToolResult,
                typeof(global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent),
                AgentToolUse,
                typeof(global::Anthropic.BetaManagedAgentsAgentToolUseEvent),
                AgentToolResult,
                typeof(global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent),
                AgentThreadMessageReceived,
                typeof(global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent),
                AgentThreadMessageSent,
                typeof(global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent),
                AgentThreadContextCompacted,
                typeof(global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent),
                SessionError,
                typeof(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent),
                SessionStatusRescheduled,
                typeof(global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent),
                SessionStatusRunning,
                typeof(global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent),
                SessionStatusIdle,
                typeof(global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent),
                SessionStatusTerminated,
                typeof(global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent),
                SessionThreadCreated,
                typeof(global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent),
                SessionThreadStatusRunning,
                typeof(global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent),
                SessionThreadStatusIdle,
                typeof(global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent),
                SessionThreadStatusTerminated,
                typeof(global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent),
                SessionThreadStatusRescheduled,
                typeof(global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent),
                SessionUpdated,
                typeof(global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent),
                SessionDeleted,
                typeof(global::Anthropic.BetaManagedAgentsSessionDeletedEvent),
                SessionUsage,
                typeof(global::Anthropic.BetaManagedAgentsSessionUsageEvent),
                AgentMcpElicitation,
                typeof(global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent),
                UserMcpElicitationResponse,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent),
                SpanModelRequestStart,
                typeof(global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent),
                SpanModelRequestEnd,
                typeof(global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent),
                SpanOutcomeEvaluationStart,
                typeof(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent),
                SpanOutcomeEvaluationOngoing,
                typeof(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent),
                SpanOutcomeEvaluationEnd,
                typeof(global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent),
                EventStart,
                typeof(global::Anthropic.BetaManagedAgentsEventStartEvent),
                EventDelta,
                typeof(global::Anthropic.BetaManagedAgentsEventDeltaEvent),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent?>.Default.Equals(UserMessage, other.UserMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent?>.Default.Equals(UserInterrupt, other.UserInterrupt) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent?>.Default.Equals(UserToolConfirmation, other.UserToolConfirmation) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent?>.Default.Equals(UserCustomToolResult, other.UserCustomToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserDefineOutcomeEvent?>.Default.Equals(UserDefineOutcome, other.UserDefineOutcome) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsUserToolResultEvent?>.Default.Equals(UserToolResult, other.UserToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent?>.Default.Equals(SystemMessage, other.SystemMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentCustomToolUseEvent?>.Default.Equals(AgentCustomToolUse, other.AgentCustomToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentMessageEvent?>.Default.Equals(AgentMessage, other.AgentMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentThinkingEvent?>.Default.Equals(AgentThinking, other.AgentThinking) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentMcpToolUseEvent?>.Default.Equals(AgentMcpToolUse, other.AgentMcpToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockAgentMcpToolResultEvent?>.Default.Equals(AgentMcpToolResult, other.AgentMcpToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentToolUseEvent?>.Default.Equals(AgentToolUse, other.AgentToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockAgentToolResultEvent?>.Default.Equals(AgentToolResult, other.AgentToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentThreadMessageReceivedEvent?>.Default.Equals(AgentThreadMessageReceived, other.AgentThreadMessageReceived) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentThreadMessageSentEvent?>.Default.Equals(AgentThreadMessageSent, other.AgentThreadMessageSent) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentThreadContextCompactedEvent?>.Default.Equals(AgentThreadContextCompacted, other.AgentThreadContextCompacted) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockSessionErrorEvent?>.Default.Equals(SessionError, other.SessionError) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionStatusRescheduledEvent?>.Default.Equals(SessionStatusRescheduled, other.SessionStatusRescheduled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionStatusRunningEvent?>.Default.Equals(SessionStatusRunning, other.SessionStatusRunning) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionStatusIdleEvent?>.Default.Equals(SessionStatusIdle, other.SessionStatusIdle) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionStatusTerminatedEvent?>.Default.Equals(SessionStatusTerminated, other.SessionStatusTerminated) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionThreadCreatedEvent?>.Default.Equals(SessionThreadCreated, other.SessionThreadCreated) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionThreadStatusRunningEvent?>.Default.Equals(SessionThreadStatusRunning, other.SessionThreadStatusRunning) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEvent?>.Default.Equals(SessionThreadStatusIdle, other.SessionThreadStatusIdle) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionThreadStatusTerminatedEvent?>.Default.Equals(SessionThreadStatusTerminated, other.SessionThreadStatusTerminated) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionThreadStatusRescheduledEvent?>.Default.Equals(SessionThreadStatusRescheduled, other.SessionThreadStatusRescheduled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockSessionUpdatedEvent?>.Default.Equals(SessionUpdated, other.SessionUpdated) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionDeletedEvent?>.Default.Equals(SessionDeleted, other.SessionDeleted) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionUsageEvent?>.Default.Equals(SessionUsage, other.SessionUsage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockAgentMcpElicitationEvent?>.Default.Equals(AgentMcpElicitation, other.AgentMcpElicitation) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent?>.Default.Equals(UserMcpElicitationResponse, other.UserMcpElicitationResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSpanModelRequestStartEvent?>.Default.Equals(SpanModelRequestStart, other.SpanModelRequestStart) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSpanModelRequestEndEvent?>.Default.Equals(SpanModelRequestEnd, other.SpanModelRequestEnd) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationStartEvent?>.Default.Equals(SpanOutcomeEvaluationStart, other.SpanOutcomeEvaluationStart) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationOngoingEvent?>.Default.Equals(SpanOutcomeEvaluationOngoing, other.SpanOutcomeEvaluationOngoing) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSpanOutcomeEvaluationEndEvent?>.Default.Equals(SpanOutcomeEvaluationEnd, other.SpanOutcomeEvaluationEnd) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsEventStartEvent?>.Default.Equals(EventStart, other.EventStart) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsEventDeltaEvent?>.Default.Equals(EventDelta, other.EventDelta)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse obj1, BetaManagedAgentsStreamBedrockSessionThreadEventsResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsStreamBedrockSessionThreadEventsResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsStreamBedrockSessionThreadEventsResponse obj1, BetaManagedAgentsStreamBedrockSessionThreadEventsResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsStreamBedrockSessionThreadEventsResponse o && Equals(o);
        }
    }
}
