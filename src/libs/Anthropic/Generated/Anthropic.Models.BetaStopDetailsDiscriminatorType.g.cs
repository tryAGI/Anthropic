
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaStopDetailsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Compaction,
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
        ServerTimeout,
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
    public static class BetaStopDetailsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaStopDetailsDiscriminatorType value)
        {
            return value switch
            {
                BetaStopDetailsDiscriminatorType.Compaction => "compaction",
                BetaStopDetailsDiscriminatorType.EndTurn => "end_turn",
                BetaStopDetailsDiscriminatorType.MaxTokens => "max_tokens",
                BetaStopDetailsDiscriminatorType.ModelContextWindowExceeded => "model_context_window_exceeded",
                BetaStopDetailsDiscriminatorType.PauseTurn => "pause_turn",
                BetaStopDetailsDiscriminatorType.Refusal => "refusal",
                BetaStopDetailsDiscriminatorType.SchemaEnforcementFailed => "schema_enforcement_failed",
                BetaStopDetailsDiscriminatorType.ServerTimeout => "server_timeout",
                BetaStopDetailsDiscriminatorType.StopSequence => "stop_sequence",
                BetaStopDetailsDiscriminatorType.ToolUse => "tool_use",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaStopDetailsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "compaction" => BetaStopDetailsDiscriminatorType.Compaction,
                "end_turn" => BetaStopDetailsDiscriminatorType.EndTurn,
                "max_tokens" => BetaStopDetailsDiscriminatorType.MaxTokens,
                "model_context_window_exceeded" => BetaStopDetailsDiscriminatorType.ModelContextWindowExceeded,
                "pause_turn" => BetaStopDetailsDiscriminatorType.PauseTurn,
                "refusal" => BetaStopDetailsDiscriminatorType.Refusal,
                "schema_enforcement_failed" => BetaStopDetailsDiscriminatorType.SchemaEnforcementFailed,
                "server_timeout" => BetaStopDetailsDiscriminatorType.ServerTimeout,
                "stop_sequence" => BetaStopDetailsDiscriminatorType.StopSequence,
                "tool_use" => BetaStopDetailsDiscriminatorType.ToolUse,
                _ => null,
            };
        }
    }
}