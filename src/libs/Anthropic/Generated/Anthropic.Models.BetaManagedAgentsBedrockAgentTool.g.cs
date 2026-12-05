#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Union type for tool configurations returned in API responses on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockAgentTool : global::System.IEquatable<BetaManagedAgentsBedrockAgentTool>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockAgentToolDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentToolset20260401? AgentToolset20260401 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentToolset20260401? AgentToolset20260401 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentToolset20260401))]
#endif
        public bool IsAgentToolset20260401 => AgentToolset20260401 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentToolset20260401(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAgentToolset20260401? value)
        {
            value = AgentToolset20260401;
            return IsAgentToolset20260401;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentToolset20260401 PickAgentToolset20260401() => AgentToolset20260401 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentToolset20260401' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMCPToolset? McpToolset { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMCPToolset? McpToolset { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpToolset))]
#endif
        public bool IsMcpToolset => McpToolset != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpToolset(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMCPToolset? value)
        {
            value = McpToolset;
            return IsMcpToolset;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMCPToolset PickMcpToolset() => McpToolset is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolset' but the value was {ToString()}.");

        /// <summary>
        /// A custom tool as returned in API responses.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsCustomTool? Custom { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsCustomTool? Custom { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Custom))]
#endif
        public bool IsCustom => Custom != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustom(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsCustomTool? value)
        {
            value = Custom;
            return IsCustom;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsCustomTool PickCustom() => Custom is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Custom' but the value was {ToString()}.");

        /// <summary>
        /// The memory toolset of an agent, with every default filled in.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMemoryToolset20261030? MemoryToolset20261030 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMemoryToolset20261030? MemoryToolset20261030 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MemoryToolset20261030))]
#endif
        public bool IsMemoryToolset20261030 => MemoryToolset20261030 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMemoryToolset20261030(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMemoryToolset20261030? value)
        {
            value = MemoryToolset20261030;
            return IsMemoryToolset20261030;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMemoryToolset20261030 PickMemoryToolset20261030() => MemoryToolset20261030 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MemoryToolset20261030' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsAgentToolset20260401 value) => new BetaManagedAgentsBedrockAgentTool((global::Anthropic.BetaManagedAgentsAgentToolset20260401?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentToolset20260401?(BetaManagedAgentsBedrockAgentTool @this) => @this.AgentToolset20260401;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsAgentToolset20260401? value)
        {
            AgentToolset20260401 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentTool FromAgentToolset20260401(global::Anthropic.BetaManagedAgentsAgentToolset20260401? value) => new BetaManagedAgentsBedrockAgentTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsMCPToolset value) => new BetaManagedAgentsBedrockAgentTool((global::Anthropic.BetaManagedAgentsMCPToolset?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMCPToolset?(BetaManagedAgentsBedrockAgentTool @this) => @this.McpToolset;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsMCPToolset? value)
        {
            McpToolset = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentTool FromMcpToolset(global::Anthropic.BetaManagedAgentsMCPToolset? value) => new BetaManagedAgentsBedrockAgentTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsCustomTool value) => new BetaManagedAgentsBedrockAgentTool((global::Anthropic.BetaManagedAgentsCustomTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsCustomTool?(BetaManagedAgentsBedrockAgentTool @this) => @this.Custom;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsCustomTool? value)
        {
            Custom = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentTool FromCustom(global::Anthropic.BetaManagedAgentsCustomTool? value) => new BetaManagedAgentsBedrockAgentTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsMemoryToolset20261030 value) => new BetaManagedAgentsBedrockAgentTool((global::Anthropic.BetaManagedAgentsMemoryToolset20261030?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMemoryToolset20261030?(BetaManagedAgentsBedrockAgentTool @this) => @this.MemoryToolset20261030;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentTool(global::Anthropic.BetaManagedAgentsMemoryToolset20261030? value)
        {
            MemoryToolset20261030 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentTool FromMemoryToolset20261030(global::Anthropic.BetaManagedAgentsMemoryToolset20261030? value) => new BetaManagedAgentsBedrockAgentTool(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentTool(
            global::Anthropic.BetaManagedAgentsBedrockAgentToolDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAgentToolset20260401? agentToolset20260401,
            global::Anthropic.BetaManagedAgentsMCPToolset? mcpToolset,
            global::Anthropic.BetaManagedAgentsCustomTool? custom,
            global::Anthropic.BetaManagedAgentsMemoryToolset20261030? memoryToolset20261030
            )
        {
            Type = type;

            AgentToolset20260401 = agentToolset20260401;
            McpToolset = mcpToolset;
            Custom = custom;
            MemoryToolset20261030 = memoryToolset20261030;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            MemoryToolset20261030 as object ??
            Custom as object ??
            McpToolset as object ??
            AgentToolset20260401 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AgentToolset20260401?.ToString() ??
            McpToolset?.ToString() ??
            Custom?.ToString() ??
            MemoryToolset20261030?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAgentToolset20260401 && !IsMcpToolset && !IsCustom && !IsMemoryToolset20261030 || !IsAgentToolset20260401 && IsMcpToolset && !IsCustom && !IsMemoryToolset20261030 || !IsAgentToolset20260401 && !IsMcpToolset && IsCustom && !IsMemoryToolset20261030 || !IsAgentToolset20260401 && !IsMcpToolset && !IsCustom && IsMemoryToolset20261030;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentToolset20260401, TResult>? agentToolset20260401 = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMCPToolset, TResult>? mcpToolset = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsCustomTool, TResult>? custom = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMemoryToolset20261030, TResult>? memoryToolset20261030 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AgentToolset20260401 is { } __value0 && agentToolset20260401 != null)
            {
                return agentToolset20260401(__value0);
            }
            else if (McpToolset is { } __value1 && mcpToolset != null)
            {
                return mcpToolset(__value1);
            }
            else if (Custom is { } __value2 && custom != null)
            {
                return custom(__value2);
            }
            else if (MemoryToolset20261030 is { } __value3 && memoryToolset20261030 != null)
            {
                return memoryToolset20261030(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentToolset20260401>? agentToolset20260401 = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMCPToolset>? mcpToolset = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsCustomTool>? custom = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMemoryToolset20261030>? memoryToolset20261030 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AgentToolset20260401 is { } __value0)
            {
                agentToolset20260401?.Invoke(__value0);
            }
            else if (McpToolset is { } __value1)
            {
                mcpToolset?.Invoke(__value1);
            }
            else if (Custom is { } __value2)
            {
                custom?.Invoke(__value2);
            }
            else if (MemoryToolset20261030 is { } __value3)
            {
                memoryToolset20261030?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentToolset20260401>? agentToolset20260401 = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMCPToolset>? mcpToolset = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsCustomTool>? custom = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMemoryToolset20261030>? memoryToolset20261030 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AgentToolset20260401 is { } __value0)
            {
                agentToolset20260401?.Invoke(__value0);
            }
            else if (McpToolset is { } __value1)
            {
                mcpToolset?.Invoke(__value1);
            }
            else if (Custom is { } __value2)
            {
                custom?.Invoke(__value2);
            }
            else if (MemoryToolset20261030 is { } __value3)
            {
                memoryToolset20261030?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AgentToolset20260401,
                typeof(global::Anthropic.BetaManagedAgentsAgentToolset20260401),
                McpToolset,
                typeof(global::Anthropic.BetaManagedAgentsMCPToolset),
                Custom,
                typeof(global::Anthropic.BetaManagedAgentsCustomTool),
                MemoryToolset20261030,
                typeof(global::Anthropic.BetaManagedAgentsMemoryToolset20261030),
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
        public bool Equals(BetaManagedAgentsBedrockAgentTool other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentToolset20260401?>.Default.Equals(AgentToolset20260401, other.AgentToolset20260401) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMCPToolset?>.Default.Equals(McpToolset, other.McpToolset) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsCustomTool?>.Default.Equals(Custom, other.Custom) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMemoryToolset20261030?>.Default.Equals(MemoryToolset20261030, other.MemoryToolset20261030)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockAgentTool obj1, BetaManagedAgentsBedrockAgentTool obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockAgentTool>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockAgentTool obj1, BetaManagedAgentsBedrockAgentTool obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockAgentTool o && Equals(o);
        }
    }
}
