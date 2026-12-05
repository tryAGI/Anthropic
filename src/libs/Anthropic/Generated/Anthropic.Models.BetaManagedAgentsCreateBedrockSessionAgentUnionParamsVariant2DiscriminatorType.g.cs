
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        AgentWithOverrides,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType.Agent => "agent",
                BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType.AgentWithOverrides => "agent_with_overrides",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent" => BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType.Agent,
                "agent_with_overrides" => BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2DiscriminatorType.AgentWithOverrides,
                _ => null,
            };
        }
    }
}