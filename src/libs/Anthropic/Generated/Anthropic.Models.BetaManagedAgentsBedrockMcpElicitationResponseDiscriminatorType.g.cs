
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Accept,
        /// <summary>
        ///
        /// </summary>
        Cancel,
        /// <summary>
        ///
        /// </summary>
        Decline,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType.Accept => "accept",
                BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType.Cancel => "cancel",
                BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType.Decline => "decline",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "accept" => BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType.Accept,
                "cancel" => BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType.Cancel,
                "decline" => BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType.Decline,
                _ => null,
            };
        }
    }
}