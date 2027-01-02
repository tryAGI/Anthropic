
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockEventParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        SystemMessage,
        /// <summary>
        ///
        /// </summary>
        UserCustomToolResult,
        /// <summary>
        ///
        /// </summary>
        UserInterrupt,
        /// <summary>
        ///
        /// </summary>
        UserMcpElicitationResponse,
        /// <summary>
        ///
        /// </summary>
        UserMessage,
        /// <summary>
        ///
        /// </summary>
        UserToolConfirmation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockEventParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockEventParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockEventParamsDiscriminatorType.SystemMessage => "system.message",
                BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserCustomToolResult => "user.custom_tool_result",
                BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserMcpElicitationResponse => "user.mcp_elicitation_response",
                BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserMessage => "user.message",
                BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserToolConfirmation => "user.tool_confirmation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockEventParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system.message" => BetaManagedAgentsBedrockEventParamsDiscriminatorType.SystemMessage,
                "user.custom_tool_result" => BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserCustomToolResult,
                "user.interrupt" => BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserInterrupt,
                "user.mcp_elicitation_response" => BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserMcpElicitationResponse,
                "user.message" => BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserMessage,
                "user.tool_confirmation" => BetaManagedAgentsBedrockEventParamsDiscriminatorType.UserToolConfirmation,
                _ => null,
            };
        }
    }
}