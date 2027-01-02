
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Self,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType.Agent => "agent",
                BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType.Self => "self",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent" => BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType.Agent,
                "self" => BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2DiscriminatorType.Self,
                _ => null,
            };
        }
    }
}