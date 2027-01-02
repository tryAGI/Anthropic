
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        MemoryStore,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorType.MemoryStore => "memory_store",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "memory_store" => BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorType.MemoryStore,
                _ => null,
            };
        }
    }
}