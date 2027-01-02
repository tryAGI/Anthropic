#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Union type for events that can be sent to a session on Amazon Bedrock, as the server returns them.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockInputEvent : global::System.IEquatable<BetaManagedAgentsBedrockInputEvent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockInputEventDiscriminatorType? Type { get; }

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
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent value) => new BetaManagedAgentsBedrockInputEvent((global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent?(BetaManagedAgentsBedrockInputEvent @this) => @this.UserMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? value)
        {
            UserMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockInputEvent FromUserMessage(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? value) => new BetaManagedAgentsBedrockInputEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent value) => new BetaManagedAgentsBedrockInputEvent((global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent?(BetaManagedAgentsBedrockInputEvent @this) => @this.UserInterrupt;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? value)
        {
            UserInterrupt = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockInputEvent FromUserInterrupt(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? value) => new BetaManagedAgentsBedrockInputEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent value) => new BetaManagedAgentsBedrockInputEvent((global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent?(BetaManagedAgentsBedrockInputEvent @this) => @this.UserToolConfirmation;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? value)
        {
            UserToolConfirmation = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockInputEvent FromUserToolConfirmation(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? value) => new BetaManagedAgentsBedrockInputEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent value) => new BetaManagedAgentsBedrockInputEvent((global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent?(BetaManagedAgentsBedrockInputEvent @this) => @this.UserCustomToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? value)
        {
            UserCustomToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockInputEvent FromUserCustomToolResult(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? value) => new BetaManagedAgentsBedrockInputEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent value) => new BetaManagedAgentsBedrockInputEvent((global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent?(BetaManagedAgentsBedrockInputEvent @this) => @this.SystemMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? value)
        {
            SystemMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockInputEvent FromSystemMessage(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? value) => new BetaManagedAgentsBedrockInputEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent value) => new BetaManagedAgentsBedrockInputEvent((global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent?(BetaManagedAgentsBedrockInputEvent @this) => @this.UserMcpElicitationResponse;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockInputEvent(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? value)
        {
            UserMcpElicitationResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockInputEvent FromUserMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? value) => new BetaManagedAgentsBedrockInputEvent(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockInputEvent(
            global::Anthropic.BetaManagedAgentsBedrockInputEventDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent? userMessage,
            global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent? userInterrupt,
            global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent? userToolConfirmation,
            global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent? userCustomToolResult,
            global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent? systemMessage,
            global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent? userMcpElicitationResponse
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
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent, TResult>? userMessage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent, TResult>? userInterrupt = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent, TResult>? userToolConfirmation = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent, TResult>? userCustomToolResult = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent, TResult>? systemMessage = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent, TResult>? userMcpElicitationResponse = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent>? userMessage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent>? userInterrupt = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent>? userToolConfirmation = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent>? userCustomToolResult = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent>? systemMessage = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>? userMcpElicitationResponse = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent>? userMessage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent>? userInterrupt = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent>? userToolConfirmation = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent>? userCustomToolResult = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent>? systemMessage = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent>? userMcpElicitationResponse = null,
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
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent),
                UserInterrupt,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent),
                UserToolConfirmation,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent),
                UserCustomToolResult,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent),
                SystemMessage,
                typeof(global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent),
                UserMcpElicitationResponse,
                typeof(global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent),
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
        public bool Equals(BetaManagedAgentsBedrockInputEvent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserMessageEvent?>.Default.Equals(UserMessage, other.UserMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserInterruptEvent?>.Default.Equals(UserInterrupt, other.UserInterrupt) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserToolConfirmationEvent?>.Default.Equals(UserToolConfirmation, other.UserToolConfirmation) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserCustomToolResultEvent?>.Default.Equals(UserCustomToolResult, other.UserCustomToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockSystemMessageEvent?>.Default.Equals(SystemMessage, other.SystemMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserMcpElicitationResponseEvent?>.Default.Equals(UserMcpElicitationResponse, other.UserMcpElicitationResponse)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockInputEvent obj1, BetaManagedAgentsBedrockInputEvent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockInputEvent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockInputEvent obj1, BetaManagedAgentsBedrockInputEvent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockInputEvent o && Equals(o);
        }
    }
}
