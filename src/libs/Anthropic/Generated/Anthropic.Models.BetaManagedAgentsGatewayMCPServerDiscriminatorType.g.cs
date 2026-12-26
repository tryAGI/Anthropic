
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsGatewayMCPServerDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AwsAgentcoreGateway,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsGatewayMCPServerDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsGatewayMCPServerDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsGatewayMCPServerDiscriminatorType.AwsAgentcoreGateway => "aws_agentcore_gateway",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsGatewayMCPServerDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "aws_agentcore_gateway" => BetaManagedAgentsGatewayMCPServerDiscriminatorType.AwsAgentcoreGateway,
                _ => null,
            };
        }
    }
}