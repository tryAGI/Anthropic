
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaIncompleteContentBlockDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        IncompleteMcpToolUse,
        /// <summary>
        ///
        /// </summary>
        IncompleteServerToolUse,
        /// <summary>
        ///
        /// </summary>
        IncompleteText,
        /// <summary>
        ///
        /// </summary>
        IncompleteThinking,
        /// <summary>
        ///
        /// </summary>
        IncompleteToolUse,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaIncompleteContentBlockDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaIncompleteContentBlockDiscriminatorType value)
        {
            return value switch
            {
                BetaIncompleteContentBlockDiscriminatorType.IncompleteMcpToolUse => "incomplete_mcp_tool_use",
                BetaIncompleteContentBlockDiscriminatorType.IncompleteServerToolUse => "incomplete_server_tool_use",
                BetaIncompleteContentBlockDiscriminatorType.IncompleteText => "incomplete_text",
                BetaIncompleteContentBlockDiscriminatorType.IncompleteThinking => "incomplete_thinking",
                BetaIncompleteContentBlockDiscriminatorType.IncompleteToolUse => "incomplete_tool_use",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaIncompleteContentBlockDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "incomplete_mcp_tool_use" => BetaIncompleteContentBlockDiscriminatorType.IncompleteMcpToolUse,
                "incomplete_server_tool_use" => BetaIncompleteContentBlockDiscriminatorType.IncompleteServerToolUse,
                "incomplete_text" => BetaIncompleteContentBlockDiscriminatorType.IncompleteText,
                "incomplete_thinking" => BetaIncompleteContentBlockDiscriminatorType.IncompleteThinking,
                "incomplete_tool_use" => BetaIncompleteContentBlockDiscriminatorType.IncompleteToolUse,
                _ => null,
            };
        }
    }
}