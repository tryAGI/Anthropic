
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorType.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "url" => BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorType.Url,
                _ => null,
            };
        }
    }
}