#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Resolved multiagent orchestration configuration as returned on an `agent` on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMultiagent : global::System.IEquatable<BetaManagedAgentsBedrockMultiagent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentDiscriminatorType? Type { get; }

        /// <summary>
        /// Resolved coordinator topology with a concrete agent roster.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator? Coordinator { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator? Coordinator { get; }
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
            out global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator? value)
        {
            value = Coordinator;
            return IsCoordinator;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator PickCoordinator() => Coordinator is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Coordinator' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMultiagent(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator value) => new BetaManagedAgentsBedrockMultiagent((global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator?(BetaManagedAgentsBedrockMultiagent @this) => @this.Coordinator;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagent(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator? value)
        {
            Coordinator = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagent FromCoordinator(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator? value) => new BetaManagedAgentsBedrockMultiagent(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagent(
            global::Anthropic.BetaManagedAgentsBedrockMultiagentDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator? coordinator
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
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator, TResult>? coordinator = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator>? coordinator = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator>? coordinator = null,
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
                typeof(global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator),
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
        public bool Equals(BetaManagedAgentsBedrockMultiagent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMultiagentCoordinator?>.Default.Equals(Coordinator, other.Coordinator)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMultiagent obj1, BetaManagedAgentsBedrockMultiagent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMultiagent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMultiagent obj1, BetaManagedAgentsBedrockMultiagent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMultiagent o && Equals(o);
        }
    }
}
