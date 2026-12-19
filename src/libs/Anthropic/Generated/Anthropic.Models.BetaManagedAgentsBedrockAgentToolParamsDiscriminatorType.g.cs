
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AgentToolset20260401,
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        McpToolset,
        /// <summary>
        ///
        /// </summary>
        MemoryToolset20261030,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockAgentToolParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.AgentToolset20260401 => "agent_toolset_20260401",
                BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.Custom => "custom",
                BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.McpToolset => "mcp_toolset",
                BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.MemoryToolset20261030 => "memory_toolset_20261030",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent_toolset_20260401" => BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.AgentToolset20260401,
                "custom" => BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.Custom,
                "mcp_toolset" => BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.McpToolset,
                "memory_toolset_20261030" => BetaManagedAgentsBedrockAgentToolParamsDiscriminatorType.MemoryToolset20261030,
                _ => null,
            };
        }
    }
}