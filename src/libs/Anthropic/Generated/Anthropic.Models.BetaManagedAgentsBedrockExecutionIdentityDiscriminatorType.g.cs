
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockExecutionIdentityDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AwsRole,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockExecutionIdentityDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockExecutionIdentityDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockExecutionIdentityDiscriminatorType.AwsRole => "aws_role",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockExecutionIdentityDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "aws_role" => BetaManagedAgentsBedrockExecutionIdentityDiscriminatorType.AwsRole,
                _ => null,
            };
        }
    }
}