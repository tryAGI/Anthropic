
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockUserContentBlockDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Document,
        /// <summary>
        ///
        /// </summary>
        Image,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockUserContentBlockDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockUserContentBlockDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockUserContentBlockDiscriminatorType.Document => "document",
                BetaManagedAgentsBedrockUserContentBlockDiscriminatorType.Image => "image",
                BetaManagedAgentsBedrockUserContentBlockDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockUserContentBlockDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "document" => BetaManagedAgentsBedrockUserContentBlockDiscriminatorType.Document,
                "image" => BetaManagedAgentsBedrockUserContentBlockDiscriminatorType.Image,
                "text" => BetaManagedAgentsBedrockUserContentBlockDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}