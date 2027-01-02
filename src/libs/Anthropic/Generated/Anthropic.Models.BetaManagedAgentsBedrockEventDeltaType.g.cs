
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockEventDeltaType
    {
        /// <summary>
        ///
        /// </summary>
        AgentMessage,
        /// <summary>
        ///
        /// </summary>
        AgentThinking,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockEventDeltaTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockEventDeltaType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockEventDeltaType.AgentMessage => "agent.message",
                BetaManagedAgentsBedrockEventDeltaType.AgentThinking => "agent.thinking",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockEventDeltaType? ToEnum(string value)
        {
            return value switch
            {
                "agent.message" => BetaManagedAgentsBedrockEventDeltaType.AgentMessage,
                "agent.thinking" => BetaManagedAgentsBedrockEventDeltaType.AgentThinking,
                _ => null,
            };
        }
    }
}