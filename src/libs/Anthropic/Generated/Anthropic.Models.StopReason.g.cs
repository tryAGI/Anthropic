
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum StopReason
    {
        /// <summary>
        ///
        /// </summary>
        EndTurn,
        /// <summary>
        ///
        /// </summary>
        MaxTokens,
        /// <summary>
        ///
        /// </summary>
        ModelContextWindowExceeded,
        /// <summary>
        ///
        /// </summary>
        PauseTurn,
        /// <summary>
        ///
        /// </summary>
        Refusal,
        /// <summary>
        ///
        /// </summary>
        SchemaEnforcementFailed,
        /// <summary>
        ///
        /// </summary>
        StopSequence,
        /// <summary>
        ///
        /// </summary>
        ToolUse,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StopReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StopReason value)
        {
            return value switch
            {
                StopReason.EndTurn => "end_turn",
                StopReason.MaxTokens => "max_tokens",
                StopReason.ModelContextWindowExceeded => "model_context_window_exceeded",
                StopReason.PauseTurn => "pause_turn",
                StopReason.Refusal => "refusal",
                StopReason.SchemaEnforcementFailed => "schema_enforcement_failed",
                StopReason.StopSequence => "stop_sequence",
                StopReason.ToolUse => "tool_use",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StopReason? ToEnum(string value)
        {
            return value switch
            {
                "end_turn" => StopReason.EndTurn,
                "max_tokens" => StopReason.MaxTokens,
                "model_context_window_exceeded" => StopReason.ModelContextWindowExceeded,
                "pause_turn" => StopReason.PauseTurn,
                "refusal" => StopReason.Refusal,
                "schema_enforcement_failed" => StopReason.SchemaEnforcementFailed,
                "stop_sequence" => StopReason.StopSequence,
                "tool_use" => StopReason.ToolUse,
                _ => null,
            };
        }
    }
}