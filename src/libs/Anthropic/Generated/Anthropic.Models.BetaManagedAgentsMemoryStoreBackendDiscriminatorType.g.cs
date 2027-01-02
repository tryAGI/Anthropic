
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsMemoryStoreBackendDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Managed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsMemoryStoreBackendDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsMemoryStoreBackendDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsMemoryStoreBackendDiscriminatorType.Managed => "managed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsMemoryStoreBackendDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "managed" => BetaManagedAgentsMemoryStoreBackendDiscriminatorType.Managed,
                _ => null,
            };
        }
    }
}