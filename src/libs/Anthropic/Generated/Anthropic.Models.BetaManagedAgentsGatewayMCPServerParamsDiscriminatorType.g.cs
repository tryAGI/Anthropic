
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsGatewayMCPServerParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AwsAgentcoreGateway,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsGatewayMCPServerParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsGatewayMCPServerParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsGatewayMCPServerParamsDiscriminatorType.AwsAgentcoreGateway => "aws_agentcore_gateway",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsGatewayMCPServerParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "aws_agentcore_gateway" => BetaManagedAgentsGatewayMCPServerParamsDiscriminatorType.AwsAgentcoreGateway,
                _ => null,
            };
        }
    }
}