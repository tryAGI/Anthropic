
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockDocumentSourceDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Base64,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockDocumentSourceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockDocumentSourceDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockDocumentSourceDiscriminatorType.Base64 => "base64",
                BetaManagedAgentsBedrockDocumentSourceDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockDocumentSourceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "base64" => BetaManagedAgentsBedrockDocumentSourceDiscriminatorType.Base64,
                "text" => BetaManagedAgentsBedrockDocumentSourceDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}