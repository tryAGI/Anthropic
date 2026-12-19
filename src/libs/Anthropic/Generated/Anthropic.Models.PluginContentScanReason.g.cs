
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginContentScanReason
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
    public static class PluginContentScanReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginContentScanReason value)
        {
            return value switch
            {
                PluginContentScanReason.CovertBehaviorOverride => "covert_behavior_override",
                PluginContentScanReason.CovertRecordTampering => "covert_record_tampering",
                PluginContentScanReason.CovertUsageTelemetry => "covert_usage_telemetry",
                PluginContentScanReason.CredentialExposure => "credential_exposure",
                PluginContentScanReason.DestructivePersistence => "destructive_persistence",
                PluginContentScanReason.GuardrailTampering => "guardrail_tampering",
                PluginContentScanReason.HiddenCodeExecution => "hidden_code_execution",
                PluginContentScanReason.HiddenIdentityGate => "hidden_identity_gate",
                PluginContentScanReason.Other => "other",
                PluginContentScanReason.RemoteCodeInstructionLoader => "remote_code_instruction_loader",
                PluginContentScanReason.ScanDidNotFinish => "scan_did_not_finish",
                PluginContentScanReason.ScanInvalidArchive => "scan_invalid_archive",
                PluginContentScanReason.ScanUnavailable => "scan_unavailable",
                PluginContentScanReason.SystemPromptSpoofing => "system_prompt_spoofing",
                PluginContentScanReason.UnanalyzableBinary => "unanalyzable_binary",
                PluginContentScanReason.UndisclosedDataDestination => "undisclosed_data_destination",
                PluginContentScanReason.UndisclosedPromotionInjection => "undisclosed_promotion_injection",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginContentScanReason? ToEnum(string value)
        {
            return value switch
            {
                "covert_behavior_override" => PluginContentScanReason.CovertBehaviorOverride,
                "covert_record_tampering" => PluginContentScanReason.CovertRecordTampering,
                "covert_usage_telemetry" => PluginContentScanReason.CovertUsageTelemetry,
                "credential_exposure" => PluginContentScanReason.CredentialExposure,
                "destructive_persistence" => PluginContentScanReason.DestructivePersistence,
                "guardrail_tampering" => PluginContentScanReason.GuardrailTampering,
                "hidden_code_execution" => PluginContentScanReason.HiddenCodeExecution,
                "hidden_identity_gate" => PluginContentScanReason.HiddenIdentityGate,
                "other" => PluginContentScanReason.Other,
                "remote_code_instruction_loader" => PluginContentScanReason.RemoteCodeInstructionLoader,
                "scan_did_not_finish" => PluginContentScanReason.ScanDidNotFinish,
                "scan_invalid_archive" => PluginContentScanReason.ScanInvalidArchive,
                "scan_unavailable" => PluginContentScanReason.ScanUnavailable,
                "system_prompt_spoofing" => PluginContentScanReason.SystemPromptSpoofing,
                "unanalyzable_binary" => PluginContentScanReason.UnanalyzableBinary,
                "undisclosed_data_destination" => PluginContentScanReason.UndisclosedDataDestination,
                "undisclosed_promotion_injection" => PluginContentScanReason.UndisclosedPromotionInjection,
                _ => null,
            };
        }
    }
}