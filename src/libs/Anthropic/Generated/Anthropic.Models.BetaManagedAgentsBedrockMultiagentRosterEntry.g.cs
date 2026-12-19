#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A resolved multiagent roster entry.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMultiagentRosterEntry : global::System.IEquatable<BetaManagedAgentsBedrockMultiagentRosterEntry>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryDiscriminatorType? Type { get; }

        /// <summary>
        /// A resolved agent reference with a concrete version.<br/>
        /// Example: {"type":"agent","id":"agent_011CZkYqphY8vELVzwCUpqiQ","version":1}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentReference? Agent { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentReference? Agent { get; }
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
            out global::Anthropic.BetaManagedAgentsAgentReference? value)
        {
            value = Agent;
            return IsAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentReference PickAgent() => Agent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Agent' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMultiagentRosterEntry(global::Anthropic.BetaManagedAgentsAgentReference value) => new BetaManagedAgentsBedrockMultiagentRosterEntry((global::Anthropic.BetaManagedAgentsAgentReference?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentReference?(BetaManagedAgentsBedrockMultiagentRosterEntry @this) => @this.Agent;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntry(global::Anthropic.BetaManagedAgentsAgentReference? value)
        {
            Agent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagentRosterEntry FromAgent(global::Anthropic.BetaManagedAgentsAgentReference? value) => new BetaManagedAgentsBedrockMultiagentRosterEntry(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntry(
            global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAgentReference? agent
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
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentReference, TResult>? agent = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentReference>? agent = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentReference>? agent = null,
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
                typeof(global::Anthropic.BetaManagedAgentsAgentReference),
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
        public bool Equals(BetaManagedAgentsBedrockMultiagentRosterEntry other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentReference?>.Default.Equals(Agent, other.Agent)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMultiagentRosterEntry obj1, BetaManagedAgentsBedrockMultiagentRosterEntry obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMultiagentRosterEntry>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMultiagentRosterEntry obj1, BetaManagedAgentsBedrockMultiagentRosterEntry obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMultiagentRosterEntry o && Equals(o);
        }
    }
}
