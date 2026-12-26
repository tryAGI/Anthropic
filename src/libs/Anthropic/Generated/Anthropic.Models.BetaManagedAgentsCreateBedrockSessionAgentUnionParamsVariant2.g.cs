#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 : global::System.IEquatable<BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType? Type { get; }

        /// <summary>
        /// Specification for an Agent. Provide a specific `version` or use the short-form `agent="agent_id"` for the most recent version
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentParams? Agent { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentParams? Agent { get; }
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
            out global::Anthropic.BetaManagedAgentsAgentParams? value)
        {
            value = Agent;
            return IsAgent;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentParams PickAgent() => Agent is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Agent' but the value was {ToString()}.");

        /// <summary>
        /// Reference to an `agent` plus optional configuration overrides. Each provided field replaces the agent's value for this session; the agent resource is unchanged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams? AgentWithOverrides { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams? AgentWithOverrides { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentWithOverrides))]
#endif
        public bool IsAgentWithOverrides => AgentWithOverrides != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentWithOverrides(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams? value)
        {
            value = AgentWithOverrides;
            return IsAgentWithOverrides;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams PickAgentWithOverrides() => AgentWithOverrides is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentWithOverrides' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(global::Anthropic.BetaManagedAgentsAgentParams value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2((global::Anthropic.BetaManagedAgentsAgentParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentParams?(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 @this) => @this.Agent;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(global::Anthropic.BetaManagedAgentsAgentParams? value)
        {
            Agent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 FromAgent(global::Anthropic.BetaManagedAgentsAgentParams? value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2((global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams?(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 @this) => @this.AgentWithOverrides;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams? value)
        {
            AgentWithOverrides = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 FromAgentWithOverrides(global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams? value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(
            global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAgentParams? agent,
            global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams? agentWithOverrides
            )
        {
            Type = type;

            Agent = agent;
            AgentWithOverrides = agentWithOverrides;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AgentWithOverrides as object ??
            Agent as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Agent?.ToString() ??
            AgentWithOverrides?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAgent && !IsAgentWithOverrides || !IsAgent && IsAgentWithOverrides;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentParams, TResult>? agent = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams, TResult>? agentWithOverrides = null,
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
            else if (AgentWithOverrides is { } __value1 && agentWithOverrides != null)
            {
                return agentWithOverrides(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentParams>? agent = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams>? agentWithOverrides = null,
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
            else if (AgentWithOverrides is { } __value1)
            {
                agentWithOverrides?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentParams>? agent = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams>? agentWithOverrides = null,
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
            else if (AgentWithOverrides is { } __value1)
            {
                agentWithOverrides?.Invoke(__value1);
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
                typeof(global::Anthropic.BetaManagedAgentsAgentParams),
                AgentWithOverrides,
                typeof(global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams),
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
        public bool Equals(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentParams?>.Default.Equals(Agent, other.Agent) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockAgentWithOverridesParams?>.Default.Equals(AgentWithOverrides, other.AgentWithOverrides)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 obj1, BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 obj1, BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 o && Equals(o);
        }
    }
}
