#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 : global::System.IEquatable<BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType? Type { get; }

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
        /// Sentinel roster entry meaning "the agent that owns this configuration". Resolved server-side to a concrete agent reference.<br/>
        /// Example: {"type":"self"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMultiagentSelfParams? Self { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMultiagentSelfParams? Self { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Self))]
#endif
        public bool IsSelf => Self != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSelf(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMultiagentSelfParams? value)
        {
            value = Self;
            return IsSelf;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMultiagentSelfParams PickSelf() => Self is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Self' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(global::Anthropic.BetaManagedAgentsAgentParams value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2((global::Anthropic.BetaManagedAgentsAgentParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentParams?(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 @this) => @this.Agent;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(global::Anthropic.BetaManagedAgentsAgentParams? value)
        {
            Agent = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 FromAgent(global::Anthropic.BetaManagedAgentsAgentParams? value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(global::Anthropic.BetaManagedAgentsMultiagentSelfParams value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2((global::Anthropic.BetaManagedAgentsMultiagentSelfParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMultiagentSelfParams?(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 @this) => @this.Self;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(global::Anthropic.BetaManagedAgentsMultiagentSelfParams? value)
        {
            Self = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 FromSelf(global::Anthropic.BetaManagedAgentsMultiagentSelfParams? value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(
            global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAgentParams? agent,
            global::Anthropic.BetaManagedAgentsMultiagentSelfParams? self
            )
        {
            Type = type;

            Agent = agent;
            Self = self;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Self as object ??
            Agent as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Agent?.ToString() ??
            Self?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAgent && !IsSelf || !IsAgent && IsSelf;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentParams, TResult>? agent = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMultiagentSelfParams, TResult>? self = null,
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
            else if (Self is { } __value1 && self != null)
            {
                return self(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentParams>? agent = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMultiagentSelfParams>? self = null,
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
            else if (Self is { } __value1)
            {
                self?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentParams>? agent = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMultiagentSelfParams>? self = null,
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
            else if (Self is { } __value1)
            {
                self?.Invoke(__value1);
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
                Self,
                typeof(global::Anthropic.BetaManagedAgentsMultiagentSelfParams),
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
        public bool Equals(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentParams?>.Default.Equals(Agent, other.Agent) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMultiagentSelfParams?>.Default.Equals(Self, other.Self)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 obj1, BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 obj1, BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 o && Equals(o);
        }
    }
}
