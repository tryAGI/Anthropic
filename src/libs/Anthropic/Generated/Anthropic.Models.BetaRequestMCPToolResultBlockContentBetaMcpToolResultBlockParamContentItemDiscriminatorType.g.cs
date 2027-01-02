
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType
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
    public static class BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType value)
        {
            return value switch
            {
                BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType.Image => "image",
                BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType.Image,
                "text" => BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}