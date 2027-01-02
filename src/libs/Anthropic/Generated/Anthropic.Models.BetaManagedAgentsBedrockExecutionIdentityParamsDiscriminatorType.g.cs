
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AwsRole,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorType.AwsRole => "aws_role",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "aws_role" => BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorType.AwsRole,
                _ => null,
            };
        }
    }
}