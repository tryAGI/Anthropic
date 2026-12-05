#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An event sent to the `session` immediately after it is created on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockSessionInitialEventParams : global::System.IEquatable<BetaManagedAgentsBedrockSessionInitialEventParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionInitialEventParamsDiscriminatorType? Type { get; }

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
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionInitialEventParams(global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams value) => new BetaManagedAgentsBedrockSessionInitialEventParams((global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams?(BetaManagedAgentsBedrockSessionInitialEventParams @this) => @this.UserMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionInitialEventParams(global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? value)
        {
            UserMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionInitialEventParams FromUserMessage(global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? value) => new BetaManagedAgentsBedrockSessionInitialEventParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionInitialEventParams(
            global::Anthropic.BetaManagedAgentsBedrockSessionInitialEventParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams? userMessage
            )
        {
            Type = type;

            UserMessage = userMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UserMessage as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UserMessage?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams, TResult>? userMessage = null,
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

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams>? userMessage = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams>? userMessage = null,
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
        public bool Equals(BetaManagedAgentsBedrockSessionInitialEventParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockUserMessageEventParams?>.Default.Equals(UserMessage, other.UserMessage)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockSessionInitialEventParams obj1, BetaManagedAgentsBedrockSessionInitialEventParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockSessionInitialEventParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockSessionInitialEventParams obj1, BetaManagedAgentsBedrockSessionInitialEventParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockSessionInitialEventParams o && Equals(o);
        }
    }
}
