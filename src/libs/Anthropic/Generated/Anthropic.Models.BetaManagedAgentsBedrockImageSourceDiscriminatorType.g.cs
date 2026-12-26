
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockImageSourceDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Base64,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockImageSourceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockImageSourceDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockImageSourceDiscriminatorType.Base64 => "base64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockImageSourceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "base64" => BetaManagedAgentsBedrockImageSourceDiscriminatorType.Base64,
                _ => null,
            };
        }
    }
}