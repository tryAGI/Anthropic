#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Multiagent orchestration configuration for an `agent` on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMultiagentParams : global::System.IEquatable<BetaManagedAgentsBedrockMultiagentParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// A coordinator topology: the session's primary thread orchestrates work by spawning session threads, each running an agent drawn from the `agents` roster.<br/>
        /// Example: {"type":"coordinator","agents":["agent_011CZkYqphY8vELVzwCUpqiQ",{"type":"self"}]}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams? Coordinator { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams? Coordinator { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Coordinator))]
#endif
        public bool IsCoordinator => Coordinator != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCoordinator(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams? value)
        {
            value = Coordinator;
            return IsCoordinator;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams PickCoordinator() => Coordinator is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Coordinator' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMultiagentParams(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams value) => new BetaManagedAgentsBedrockMultiagentParams((global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams?(BetaManagedAgentsBedrockMultiagentParams @this) => @this.Coordinator;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentParams(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams? value)
        {
            Coordinator = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagentParams FromCoordinator(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams? value) => new BetaManagedAgentsBedrockMultiagentParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentParams(
            global::Anthropic.BetaManagedAgentsBedrockMultiagentParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams? coordinator
            )
        {
            Type = type;

            Coordinator = coordinator;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Coordinator as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Coordinator?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCoordinator;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams, TResult>? coordinator = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Coordinator is { } __value0 && coordinator != null)
            {
                return coordinator(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams>? coordinator = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Coordinator is { } __value0)
            {
                coordinator?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams>? coordinator = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Coordinator is { } __value0)
            {
                coordinator?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Coordinator,
                typeof(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams),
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
        public bool Equals(BetaManagedAgentsBedrockMultiagentParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinatorParams?>.Default.Equals(Coordinator, other.Coordinator)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMultiagentParams obj1, BetaManagedAgentsBedrockMultiagentParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMultiagentParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMultiagentParams obj1, BetaManagedAgentsBedrockMultiagentParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMultiagentParams o && Equals(o);
        }
    }
}
