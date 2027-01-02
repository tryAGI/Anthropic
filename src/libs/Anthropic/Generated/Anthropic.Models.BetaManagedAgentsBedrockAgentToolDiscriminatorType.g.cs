
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockAgentToolDiscriminatorType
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
    public static class BetaManagedAgentsBedrockAgentToolDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockAgentToolDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockAgentToolDiscriminatorType.AgentToolset20260401 => "agent_toolset_20260401",
                BetaManagedAgentsBedrockAgentToolDiscriminatorType.Custom => "custom",
                BetaManagedAgentsBedrockAgentToolDiscriminatorType.McpToolset => "mcp_toolset",
                BetaManagedAgentsBedrockAgentToolDiscriminatorType.MemoryToolset20261030 => "memory_toolset_20261030",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockAgentToolDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent_toolset_20260401" => BetaManagedAgentsBedrockAgentToolDiscriminatorType.AgentToolset20260401,
                "custom" => BetaManagedAgentsBedrockAgentToolDiscriminatorType.Custom,
                "mcp_toolset" => BetaManagedAgentsBedrockAgentToolDiscriminatorType.McpToolset,
                "memory_toolset_20261030" => BetaManagedAgentsBedrockAgentToolDiscriminatorType.MemoryToolset20261030,
                _ => null,
            };
        }
    }
}