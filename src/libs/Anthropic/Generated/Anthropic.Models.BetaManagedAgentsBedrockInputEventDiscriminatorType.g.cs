
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockInputEventDiscriminatorType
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
    public static class BetaManagedAgentsBedrockInputEventDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockInputEventDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockInputEventDiscriminatorType.SystemMessage => "system.message",
                BetaManagedAgentsBedrockInputEventDiscriminatorType.UserCustomToolResult => "user.custom_tool_result",
                BetaManagedAgentsBedrockInputEventDiscriminatorType.UserInterrupt => "user.interrupt",
                BetaManagedAgentsBedrockInputEventDiscriminatorType.UserMcpElicitationResponse => "user.mcp_elicitation_response",
                BetaManagedAgentsBedrockInputEventDiscriminatorType.UserMessage => "user.message",
                BetaManagedAgentsBedrockInputEventDiscriminatorType.UserToolConfirmation => "user.tool_confirmation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockInputEventDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system.message" => BetaManagedAgentsBedrockInputEventDiscriminatorType.SystemMessage,
                "user.custom_tool_result" => BetaManagedAgentsBedrockInputEventDiscriminatorType.UserCustomToolResult,
                "user.interrupt" => BetaManagedAgentsBedrockInputEventDiscriminatorType.UserInterrupt,
                "user.mcp_elicitation_response" => BetaManagedAgentsBedrockInputEventDiscriminatorType.UserMcpElicitationResponse,
                "user.message" => BetaManagedAgentsBedrockInputEventDiscriminatorType.UserMessage,
                "user.tool_confirmation" => BetaManagedAgentsBedrockInputEventDiscriminatorType.UserToolConfirmation,
                _ => null,
            };
        }
    }
}