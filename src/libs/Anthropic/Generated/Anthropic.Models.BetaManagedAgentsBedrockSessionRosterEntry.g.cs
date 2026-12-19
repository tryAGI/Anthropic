#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A session-resolved multiagent roster entry.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockSessionRosterEntry : global::System.IEquatable<BetaManagedAgentsBedrockSessionRosterEntry>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionRosterEntryDiscriminatorType? Type { get; }

        /// <summary>
        /// Resolved `agent` definition for a single `session_thread` on Amazon Bedrock. Snapshot of the agent at thread creation time. The multiagent roster is not repeated here; read it from the session's `agent`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent? Agent { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent? Agent { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Agent))]
#endif
        public bool IsAgent => Agent != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgent(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent? value)
        {
            value = Agent;
            return IsAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent PickAgent() => Agent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Agent' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionRosterEntry(global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent value) => new BetaManagedAgentsBedrockSessionRosterEntry((global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent?(BetaManagedAgentsBedrockSessionRosterEntry @this) => @this.Agent;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionRosterEntry(global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent? value)
        {
            Agent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionRosterEntry FromAgent(global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent? value) => new BetaManagedAgentsBedrockSessionRosterEntry(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionRosterEntry(
            global::Anthropic.BetaManagedAgentsBedrockSessionRosterEntryDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent? agent
            )
        {
            Type = type;

            Agent = agent;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Agent as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Agent?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent, TResult>? agent = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Agent is { } __value0 && agent != null)
            {
                return agent(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent>? agent = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Agent is { } __value0)
            {
                agent?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent>? agent = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Agent is { } __value0)
            {
                agent?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Agent,
                typeof(global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent),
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
        public bool Equals(BetaManagedAgentsBedrockSessionRosterEntry other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockSessionThreadAgent?>.Default.Equals(Agent, other.Agent)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockSessionRosterEntry obj1, BetaManagedAgentsBedrockSessionRosterEntry obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockSessionRosterEntry>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockSessionRosterEntry obj1, BetaManagedAgentsBedrockSessionRosterEntry obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockSessionRosterEntry o && Equals(o);
        }
    }
}
