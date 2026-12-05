#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Union type for event parameters that can be sent to a session on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockEventParams : global::System.IEquatable<BetaManagedAgentsBedrockEventParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockEventParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// Parameters for sending a user message to the session.<br/>
        /// Example: {"type":"user.message","content":[{"type":"text","text":"Where is my order #1234?"}]}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? UserMessage { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? UserMessage { get; }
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
            out global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? value)
        {
            value = UserMessage;
            return IsUserMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams PickUserMessage() => UserMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserMessage' but the value was {ToString()}.");

        /// <summary>
        /// Parameters for sending an interrupt to pause the agent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsUserInterruptEventParams? UserInterrupt { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsUserInterruptEventParams? UserInterrupt { get; }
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
            out global::Anthropic.BetaManagedAgentsUserInterruptEventParams? value)
        {
            value = UserInterrupt;
            return IsUserInterrupt;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsUserInterruptEventParams PickUserInterrupt() => UserInterrupt is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserInterrupt' but the value was {ToString()}.");

        /// <summary>
        /// Parameters for confirming or denying a tool execution request.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams? UserToolConfirmation { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams? UserToolConfirmation { get; }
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
            out global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams? value)
        {
            value = UserToolConfirmation;
            return IsUserToolConfirmation;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams PickUserToolConfirmation() => UserToolConfirmation is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserToolConfirmation' but the value was {ToString()}.");

        /// <summary>
        /// Parameters for providing the result of a custom tool execution.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams? UserCustomToolResult { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams? UserCustomToolResult { get; }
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
            out global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams? value)
        {
            value = UserCustomToolResult;
            return IsUserCustomToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams PickUserCustomToolResult() => UserCustomToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserCustomToolResult' but the value was {ToString()}.");

        /// <summary>
        /// Privileged context for the accompanying turn and all subsequent turns, appended to the session's system context as a `role: "system"` turn rather than replacing the top-level system prompt. At most one per request: it must be the final event and immediately follow the `user.message`, `user.tool_result`, or `user.custom_tool_result` it accompanies. Only supported on models that accept mid-conversation system messages.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSystemMessageEventParams? SystemMessage { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSystemMessageEventParams? SystemMessage { get; }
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
            out global::Anthropic.BetaManagedAgentsSystemMessageEventParams? value)
        {
            value = SystemMessage;
            return IsSystemMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSystemMessageEventParams PickSystemMessage() => SystemMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SystemMessage' but the value was {ToString()}.");

        /// <summary>
        /// Parameters for answering an `agent.mcp_elicitation` event. Your application must send it while signed in as the person who created the session. Signing in at the link does not complete a consent: after it, the browser returns to your application, and your application reports that return on a route that AWS defines, with the credentials of whoever is signed in to your application in that browser.<br/>
        /// Send `accept` after that step, or in the other cases that `accept` lists. Amazon Bedrock can also send `accept` after that step, as the person. A second answer has no effect, so your application can always send its own. Send `decline` if the person says no, and `cancel` if the person leaves without choosing. An answer, an interrupt, an archive or a delete does not disable the link or take back a consent.<br/>
        /// The service applies only the first answer. A 200 response does not show that the service applied your answer. On a session that accepts events, a repeated answer gets a 200 response, and so does an answer after the call has ended. To find the applied answer, look in the session's event list, not a child thread's, for an event with this `mcp_elicitation_id`. If there is none, the elicitation still waits only if its id is in `stop_reason.event_ids` of the latest status event of a thread that is not `terminated`.<br/>
        /// A send-events request that holds this event can also hold other `user.mcp_elicitation_response` events and `user.interrupt` events, and fails with a 400 error if it holds any other type. Events apply in the order sent, so an `accept` followed by a `user.interrupt` that reaches the thread makes no tool call. If the service does not support MCP elicitation, a request that holds this event fails with a 400 error.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams? UserMcpElicitationResponse { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams? UserMcpElicitationResponse { get; }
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
            out global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams? value)
        {
            value = UserMcpElicitationResponse;
            return IsUserMcpElicitationResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams PickUserMcpElicitationResponse() => UserMcpElicitationResponse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserMcpElicitationResponse' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams value) => new BetaManagedAgentsBedrockEventParams((global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams?(BetaManagedAgentsBedrockEventParams @this) => @this.UserMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? value)
        {
            UserMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockEventParams FromUserMessage(global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? value) => new BetaManagedAgentsBedrockEventParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsUserInterruptEventParams value) => new BetaManagedAgentsBedrockEventParams((global::Anthropic.BetaManagedAgentsUserInterruptEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsUserInterruptEventParams?(BetaManagedAgentsBedrockEventParams @this) => @this.UserInterrupt;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsUserInterruptEventParams? value)
        {
            UserInterrupt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockEventParams FromUserInterrupt(global::Anthropic.BetaManagedAgentsUserInterruptEventParams? value) => new BetaManagedAgentsBedrockEventParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams value) => new BetaManagedAgentsBedrockEventParams((global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams?(BetaManagedAgentsBedrockEventParams @this) => @this.UserToolConfirmation;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams? value)
        {
            UserToolConfirmation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockEventParams FromUserToolConfirmation(global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams? value) => new BetaManagedAgentsBedrockEventParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams value) => new BetaManagedAgentsBedrockEventParams((global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams?(BetaManagedAgentsBedrockEventParams @this) => @this.UserCustomToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams? value)
        {
            UserCustomToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockEventParams FromUserCustomToolResult(global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams? value) => new BetaManagedAgentsBedrockEventParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsSystemMessageEventParams value) => new BetaManagedAgentsBedrockEventParams((global::Anthropic.BetaManagedAgentsSystemMessageEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSystemMessageEventParams?(BetaManagedAgentsBedrockEventParams @this) => @this.SystemMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsSystemMessageEventParams? value)
        {
            SystemMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockEventParams FromSystemMessage(global::Anthropic.BetaManagedAgentsSystemMessageEventParams? value) => new BetaManagedAgentsBedrockEventParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams value) => new BetaManagedAgentsBedrockEventParams((global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams?(BetaManagedAgentsBedrockEventParams @this) => @this.UserMcpElicitationResponse;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockEventParams(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams? value)
        {
            UserMcpElicitationResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockEventParams FromUserMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams? value) => new BetaManagedAgentsBedrockEventParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockEventParams(
            global::Anthropic.BetaManagedAgentsBedrockEventParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? userMessage,
            global::Anthropic.BetaManagedAgentsUserInterruptEventParams? userInterrupt,
            global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams? userToolConfirmation,
            global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams? userCustomToolResult,
            global::Anthropic.BetaManagedAgentsSystemMessageEventParams? systemMessage,
            global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams? userMcpElicitationResponse
            )
        {
            Type = type;

            UserMessage = userMessage;
            UserInterrupt = userInterrupt;
            UserToolConfirmation = userToolConfirmation;
            UserCustomToolResult = userCustomToolResult;
            SystemMessage = systemMessage;
            UserMcpElicitationResponse = userMcpElicitationResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UserMcpElicitationResponse as object ??
            SystemMessage as object ??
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
            SystemMessage?.ToString() ??
            UserMcpElicitationResponse?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsSystemMessage && !IsUserMcpElicitationResponse || !IsUserMessage && IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsSystemMessage && !IsUserMcpElicitationResponse || !IsUserMessage && !IsUserInterrupt && IsUserToolConfirmation && !IsUserCustomToolResult && !IsSystemMessage && !IsUserMcpElicitationResponse || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && IsUserCustomToolResult && !IsSystemMessage && !IsUserMcpElicitationResponse || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && IsSystemMessage && !IsUserMcpElicitationResponse || !IsUserMessage && !IsUserInterrupt && !IsUserToolConfirmation && !IsUserCustomToolResult && !IsSystemMessage && IsUserMcpElicitationResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams, TResult>? userMessage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsUserInterruptEventParams, TResult>? userInterrupt = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams, TResult>? userToolConfirmation = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams, TResult>? userCustomToolResult = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSystemMessageEventParams, TResult>? systemMessage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams, TResult>? userMcpElicitationResponse = null,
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
            else if (SystemMessage is { } __value4 && systemMessage != null)
            {
                return systemMessage(__value4);
            }
            else if (UserMcpElicitationResponse is { } __value5 && userMcpElicitationResponse != null)
            {
                return userMcpElicitationResponse(__value5);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams>? userMessage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsUserInterruptEventParams>? userInterrupt = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams>? userToolConfirmation = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams>? userCustomToolResult = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSystemMessageEventParams>? systemMessage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams>? userMcpElicitationResponse = null,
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
            else if (SystemMessage is { } __value4)
            {
                systemMessage?.Invoke(__value4);
            }
            else if (UserMcpElicitationResponse is { } __value5)
            {
                userMcpElicitationResponse?.Invoke(__value5);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams>? userMessage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsUserInterruptEventParams>? userInterrupt = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams>? userToolConfirmation = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams>? userCustomToolResult = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSystemMessageEventParams>? systemMessage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams>? userMcpElicitationResponse = null,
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
            else if (SystemMessage is { } __value4)
            {
                systemMessage?.Invoke(__value4);
            }
            else if (UserMcpElicitationResponse is { } __value5)
            {
                userMcpElicitationResponse?.Invoke(__value5);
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
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams),
                UserInterrupt,
                typeof(global::Anthropic.BetaManagedAgentsUserInterruptEventParams),
                UserToolConfirmation,
                typeof(global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams),
                UserCustomToolResult,
                typeof(global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams),
                SystemMessage,
                typeof(global::Anthropic.BetaManagedAgentsSystemMessageEventParams),
                UserMcpElicitationResponse,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams),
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
        public bool Equals(BetaManagedAgentsBedrockEventParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams?>.Default.Equals(UserMessage, other.UserMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsUserInterruptEventParams?>.Default.Equals(UserInterrupt, other.UserInterrupt) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsUserToolConfirmationEventParams?>.Default.Equals(UserToolConfirmation, other.UserToolConfirmation) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsUserCustomToolResultEventParams?>.Default.Equals(UserCustomToolResult, other.UserCustomToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSystemMessageEventParams?>.Default.Equals(SystemMessage, other.SystemMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEventParams?>.Default.Equals(UserMcpElicitationResponse, other.UserMcpElicitationResponse)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockEventParams obj1, BetaManagedAgentsBedrockEventParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockEventParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockEventParams obj1, BetaManagedAgentsBedrockEventParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockEventParams o && Equals(o);
        }
    }
}
