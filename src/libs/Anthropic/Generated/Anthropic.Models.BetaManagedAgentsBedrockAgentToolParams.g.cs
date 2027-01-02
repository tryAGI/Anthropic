#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Union type for tool configurations in the tools array of an agent on Amazon Bedrock.<br/>
    /// Amazon Bedrock does not support the `web_fetch` and `web_search` tools, so `agent_toolset_20260401` holds only `bash`, `read`, `write`, `edit`, `glob` and `grep`. A request fails with a 400 error if a `configs` entry of an `agent_toolset_20260401` tool names `web_fetch` or `web_search`, even with `enabled: false`.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockAgentToolParams : global::System.IEquatable<BetaManagedAgentsBedrockAgentToolParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// Configuration for built-in agent tools. Use this to enable or disable groups of tools available to the agent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAgentToolset20260401Params? AgentToolset20260401 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAgentToolset20260401Params? AgentToolset20260401 { get; }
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
            out global::Anthropic.BetaManagedAgentsAgentToolset20260401Params? value)
        {
            value = AgentToolset20260401;
            return IsAgentToolset20260401;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAgentToolset20260401Params PickAgentToolset20260401() => AgentToolset20260401 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentToolset20260401' but the value was {ToString()}.");

        /// <summary>
        /// Configuration for tools from an MCP server defined in `mcp_servers`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMCPToolsetParams? McpToolset { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMCPToolsetParams? McpToolset { get; }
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
            out global::Anthropic.BetaManagedAgentsMCPToolsetParams? value)
        {
            value = McpToolset;
            return IsMcpToolset;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMCPToolsetParams PickMcpToolset() => McpToolset is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolset' but the value was {ToString()}.");

        /// <summary>
        /// A custom tool that the API client runs rather than the agent. Calls reach the client as `agent.custom_tool_use` events, and each event says what the client does next. The tool's `permission_policy` sets how the server decides each call: it allows the call (`always_allow`), asks for a `user.tool_confirmation` first (`always_ask`), or judges each call and can allow it, ask or refuse it (`auto`).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsCustomToolParams? Custom { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsCustomToolParams? Custom { get; }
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
            out global::Anthropic.BetaManagedAgentsCustomToolParams? value)
        {
            value = Custom;
            return IsCustom;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsCustomToolParams PickCustom() => Custom is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Custom' but the value was {ToString()}.");

        /// <summary>
        /// Gives an agent the memory tools, through which it reads and writes the memory stores attached to its session. An entry with `type` alone enables every memory tool with `always_allow`.<br/>
        /// A thread is offered a memory tool only if its own agent's entry enables it and the session has a `memory_store` resource. A writing tool also needs a store attached `read_write`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params? MemoryToolset20261030 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params? MemoryToolset20261030 { get; }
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
            out global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params? value)
        {
            value = MemoryToolset20261030;
            return IsMemoryToolset20261030;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params PickMemoryToolset20261030() => MemoryToolset20261030 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MemoryToolset20261030' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsAgentToolset20260401Params value) => new BetaManagedAgentsBedrockAgentToolParams((global::Anthropic.BetaManagedAgentsAgentToolset20260401Params?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAgentToolset20260401Params?(BetaManagedAgentsBedrockAgentToolParams @this) => @this.AgentToolset20260401;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsAgentToolset20260401Params? value)
        {
            AgentToolset20260401 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentToolParams FromAgentToolset20260401(global::Anthropic.BetaManagedAgentsAgentToolset20260401Params? value) => new BetaManagedAgentsBedrockAgentToolParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsMCPToolsetParams value) => new BetaManagedAgentsBedrockAgentToolParams((global::Anthropic.BetaManagedAgentsMCPToolsetParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMCPToolsetParams?(BetaManagedAgentsBedrockAgentToolParams @this) => @this.McpToolset;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsMCPToolsetParams? value)
        {
            McpToolset = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentToolParams FromMcpToolset(global::Anthropic.BetaManagedAgentsMCPToolsetParams? value) => new BetaManagedAgentsBedrockAgentToolParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsCustomToolParams value) => new BetaManagedAgentsBedrockAgentToolParams((global::Anthropic.BetaManagedAgentsCustomToolParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsCustomToolParams?(BetaManagedAgentsBedrockAgentToolParams @this) => @this.Custom;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsCustomToolParams? value)
        {
            Custom = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentToolParams FromCustom(global::Anthropic.BetaManagedAgentsCustomToolParams? value) => new BetaManagedAgentsBedrockAgentToolParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params value) => new BetaManagedAgentsBedrockAgentToolParams((global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params?(BetaManagedAgentsBedrockAgentToolParams @this) => @this.MemoryToolset20261030;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentToolParams(global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params? value)
        {
            MemoryToolset20261030 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockAgentToolParams FromMemoryToolset20261030(global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params? value) => new BetaManagedAgentsBedrockAgentToolParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockAgentToolParams(
            global::Anthropic.BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAgentToolset20260401Params? agentToolset20260401,
            global::Anthropic.BetaManagedAgentsMCPToolsetParams? mcpToolset,
            global::Anthropic.BetaManagedAgentsCustomToolParams? custom,
            global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params? memoryToolset20261030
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
            global::System.Func<global::Anthropic.BetaManagedAgentsAgentToolset20260401Params, TResult>? agentToolset20260401 = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMCPToolsetParams, TResult>? mcpToolset = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsCustomToolParams, TResult>? custom = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params, TResult>? memoryToolset20261030 = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentToolset20260401Params>? agentToolset20260401 = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMCPToolsetParams>? mcpToolset = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsCustomToolParams>? custom = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params>? memoryToolset20261030 = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsAgentToolset20260401Params>? agentToolset20260401 = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMCPToolsetParams>? mcpToolset = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsCustomToolParams>? custom = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params>? memoryToolset20261030 = null,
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
                typeof(global::Anthropic.BetaManagedAgentsAgentToolset20260401Params),
                McpToolset,
                typeof(global::Anthropic.BetaManagedAgentsMCPToolsetParams),
                Custom,
                typeof(global::Anthropic.BetaManagedAgentsCustomToolParams),
                MemoryToolset20261030,
                typeof(global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params),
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
        public bool Equals(BetaManagedAgentsBedrockAgentToolParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAgentToolset20260401Params?>.Default.Equals(AgentToolset20260401, other.AgentToolset20260401) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMCPToolsetParams?>.Default.Equals(McpToolset, other.McpToolset) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsCustomToolParams?>.Default.Equals(Custom, other.Custom) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMemoryToolset20261030Params?>.Default.Equals(MemoryToolset20261030, other.MemoryToolset20261030)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockAgentToolParams obj1, BetaManagedAgentsBedrockAgentToolParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockAgentToolParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockAgentToolParams obj1, BetaManagedAgentsBedrockAgentToolParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockAgentToolParams o && Equals(o);
        }
    }
}
