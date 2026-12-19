
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaPluginContentScanReason
    {
        /// <summary>
        ///
        /// </summary>
        CovertBehaviorOverride,
        /// <summary>
        ///
        /// </summary>
        CovertRecordTampering,
        /// <summary>
        ///
        /// </summary>
        CovertUsageTelemetry,
        /// <summary>
        ///
        /// </summary>
        CredentialExposure,
        /// <summary>
        ///
        /// </summary>
        DestructivePersistence,
        /// <summary>
        ///
        /// </summary>
        GuardrailTampering,
        /// <summary>
        ///
        /// </summary>
        HiddenCodeExecution,
        /// <summary>
        ///
        /// </summary>
        HiddenIdentityGate,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        RemoteCodeInstructionLoader,
        /// <summary>
        ///
        /// </summary>
        ScanDidNotFinish,
        /// <summary>
        ///
        /// </summary>
        ScanInvalidArchive,
        /// <summary>
        ///
        /// </summary>
        ScanUnavailable,
        /// <summary>
        ///
        /// </summary>
        SystemPromptSpoofing,
        /// <summary>
        ///
        /// </summary>
        UnanalyzableBinary,
        /// <summary>
        ///
        /// </summary>
        UndisclosedDataDestination,
        /// <summary>
        ///
        /// </summary>
        UndisclosedPromotionInjection,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaPluginContentScanReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaPluginContentScanReason value)
        {
            return value switch
            {
                BetaPluginContentScanReason.CovertBehaviorOverride => "covert_behavior_override",
                BetaPluginContentScanReason.CovertRecordTampering => "covert_record_tampering",
                BetaPluginContentScanReason.CovertUsageTelemetry => "covert_usage_telemetry",
                BetaPluginContentScanReason.CredentialExposure => "credential_exposure",
                BetaPluginContentScanReason.DestructivePersistence => "destructive_persistence",
                BetaPluginContentScanReason.GuardrailTampering => "guardrail_tampering",
                BetaPluginContentScanReason.HiddenCodeExecution => "hidden_code_execution",
                BetaPluginContentScanReason.HiddenIdentityGate => "hidden_identity_gate",
                BetaPluginContentScanReason.Other => "other",
                BetaPluginContentScanReason.RemoteCodeInstructionLoader => "remote_code_instruction_loader",
                BetaPluginContentScanReason.ScanDidNotFinish => "scan_did_not_finish",
                BetaPluginContentScanReason.ScanInvalidArchive => "scan_invalid_archive",
                BetaPluginContentScanReason.ScanUnavailable => "scan_unavailable",
                BetaPluginContentScanReason.SystemPromptSpoofing => "system_prompt_spoofing",
                BetaPluginContentScanReason.UnanalyzableBinary => "unanalyzable_binary",
                BetaPluginContentScanReason.UndisclosedDataDestination => "undisclosed_data_destination",
                BetaPluginContentScanReason.UndisclosedPromotionInjection => "undisclosed_promotion_injection",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaPluginContentScanReason? ToEnum(string value)
        {
            return value switch
            {
                "covert_behavior_override" => BetaPluginContentScanReason.CovertBehaviorOverride,
                "covert_record_tampering" => BetaPluginContentScanReason.CovertRecordTampering,
                "covert_usage_telemetry" => BetaPluginContentScanReason.CovertUsageTelemetry,
                "credential_exposure" => BetaPluginContentScanReason.CredentialExposure,
                "destructive_persistence" => BetaPluginContentScanReason.DestructivePersistence,
                "guardrail_tampering" => BetaPluginContentScanReason.GuardrailTampering,
                "hidden_code_execution" => BetaPluginContentScanReason.HiddenCodeExecution,
                "hidden_identity_gate" => BetaPluginContentScanReason.HiddenIdentityGate,
                "other" => BetaPluginContentScanReason.Other,
                "remote_code_instruction_loader" => BetaPluginContentScanReason.RemoteCodeInstructionLoader,
                "scan_did_not_finish" => BetaPluginContentScanReason.ScanDidNotFinish,
                "scan_invalid_archive" => BetaPluginContentScanReason.ScanInvalidArchive,
                "scan_unavailable" => BetaPluginContentScanReason.ScanUnavailable,
                "system_prompt_spoofing" => BetaPluginContentScanReason.SystemPromptSpoofing,
                "unanalyzable_binary" => BetaPluginContentScanReason.UnanalyzableBinary,
                "undisclosed_data_destination" => BetaPluginContentScanReason.UndisclosedDataDestination,
                "undisclosed_promotion_injection" => BetaPluginContentScanReason.UndisclosedPromotionInjection,
                _ => null,
            };
        }
    }
}