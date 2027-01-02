
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType
    {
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
    public static class BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType value)
        {
            return value switch
            {
                BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType.Image => "image",
                BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType.Image,
                "text" => BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}