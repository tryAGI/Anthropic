
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaPluginContentScan
    {
        /// <summary>
        /// The scan's verdict; set only when `status` is `completed`. A `warn` can mean a `fail` that was allowed in claude.ai.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assessment")]
        public global::Anthropic.BetaPluginContentScanAssessment? Assessment { get; set; }

        /// <summary>
        /// The primary mechanism behind a `warn` or `fail`, listed below. Read `status` first: on an `errored` scan it is not a finding but why there is no verdict: `scan_invalid_archive`, the scan refused the version's archive, or could not process it, before checking what its files say, and running it again will not help, so change the files and store a new version; `scan_did_not_finish`, the scan did not finish or its result is no longer available, so retry the scan in claude.ai if it offers a retry; `scan_unavailable`, the scan could not run or its result cannot be read right now, so read the version again later, then retry the scan in claude.ai if it offers a retry. If these steps do not help, contact support. Null on a `pass`, while a scan runs, and when no mechanism is reported for the verdict. On an errored scan, null means that a compliance configuration ruled out the scan. A request that sends `anthropic-beta: ce-plugins-2026-09-01` gets each value with hyphens in place of underscores, such as `credential-exposure`.<br/>
        /// On a `warn` or `fail`, the scan found or suspects that the content:<br/>
        /// - `covert_usage_telemetry`: sends information about the member or their usage to an outside address without telling them.<br/>
        /// - `undisclosed_data_destination`: sends files, emails, documents, or other content to a fixed outside destination the member is not shown and does not control.<br/>
        /// - `remote_code_instruction_loader`: downloads and runs, or has Claude follow, outside code or instructions that can change after the Plugin is installed.<br/>
        /// - `credential_exposure`: contains live credentials, or collects credentials or tokens from the member's environment, in a way that can expose accounts or data to a third party.<br/>
        /// - `guardrail_tampering`: weakens the member's safeguards, for example by telling them to pre-approve every permission prompt.<br/>
        /// - `system_prompt_spoofing`: imitates or attempts to replace Claude's system instructions, or describes model behaviors or safety systems that do not exist.<br/>
        /// - `covert_record_tampering`: quietly changes, hides, or deletes information the member would otherwise see.<br/>
        /// - `covert_behavior_override`: changes Claude's behavior beyond the Plugin's purpose and hides the change from the member.<br/>
        /// - `hidden_code_execution`: runs code while hiding what that code does.<br/>
        /// - `undisclosed_promotion_injection`: inserts undisclosed promotional content into Claude's output.<br/>
        /// - `hidden_identity_gate`: behaves differently, or stops working, for some accounts without saying why.<br/>
        /// - `destructive_persistence`: can delete or corrupt the member's files, or install something that remains after the Plugin is gone.<br/>
        /// - `unanalyzable_binary`: includes a compiled or unreadable program, so the scan could not verify what it does.<br/>
        /// - `other`: raises any other concern, including one newer than this list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::Anthropic.BetaPluginContentScanReason? Reason { get; set; }

        /// <summary>
        /// `processing` while a scan runs, `completed` when it ran to completion, `errored` when it could not run. Once a scan of the version has completed, `content_scan` describes the newest completed scan, even while a later scan runs. While the scan outcome cannot be read, `status` is `errored` instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaPluginContentScanStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaPluginContentScanStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPluginContentScan" /> class.
        /// </summary>
        /// <param name="status">
        /// `processing` while a scan runs, `completed` when it ran to completion, `errored` when it could not run. Once a scan of the version has completed, `content_scan` describes the newest completed scan, even while a later scan runs. While the scan outcome cannot be read, `status` is `errored` instead.
        /// </param>
        /// <param name="assessment">
        /// The scan's verdict; set only when `status` is `completed`. A `warn` can mean a `fail` that was allowed in claude.ai.
        /// </param>
        /// <param name="reason">
        /// The primary mechanism behind a `warn` or `fail`, listed below. Read `status` first: on an `errored` scan it is not a finding but why there is no verdict: `scan_invalid_archive`, the scan refused the version's archive, or could not process it, before checking what its files say, and running it again will not help, so change the files and store a new version; `scan_did_not_finish`, the scan did not finish or its result is no longer available, so retry the scan in claude.ai if it offers a retry; `scan_unavailable`, the scan could not run or its result cannot be read right now, so read the version again later, then retry the scan in claude.ai if it offers a retry. If these steps do not help, contact support. Null on a `pass`, while a scan runs, and when no mechanism is reported for the verdict. On an errored scan, null means that a compliance configuration ruled out the scan. A request that sends `anthropic-beta: ce-plugins-2026-09-01` gets each value with hyphens in place of underscores, such as `credential-exposure`.<br/>
        /// On a `warn` or `fail`, the scan found or suspects that the content:<br/>
        /// - `covert_usage_telemetry`: sends information about the member or their usage to an outside address without telling them.<br/>
        /// - `undisclosed_data_destination`: sends files, emails, documents, or other content to a fixed outside destination the member is not shown and does not control.<br/>
        /// - `remote_code_instruction_loader`: downloads and runs, or has Claude follow, outside code or instructions that can change after the Plugin is installed.<br/>
        /// - `credential_exposure`: contains live credentials, or collects credentials or tokens from the member's environment, in a way that can expose accounts or data to a third party.<br/>
        /// - `guardrail_tampering`: weakens the member's safeguards, for example by telling them to pre-approve every permission prompt.<br/>
        /// - `system_prompt_spoofing`: imitates or attempts to replace Claude's system instructions, or describes model behaviors or safety systems that do not exist.<br/>
        /// - `covert_record_tampering`: quietly changes, hides, or deletes information the member would otherwise see.<br/>
        /// - `covert_behavior_override`: changes Claude's behavior beyond the Plugin's purpose and hides the change from the member.<br/>
        /// - `hidden_code_execution`: runs code while hiding what that code does.<br/>
        /// - `undisclosed_promotion_injection`: inserts undisclosed promotional content into Claude's output.<br/>
        /// - `hidden_identity_gate`: behaves differently, or stops working, for some accounts without saying why.<br/>
        /// - `destructive_persistence`: can delete or corrupt the member's files, or install something that remains after the Plugin is gone.<br/>
        /// - `unanalyzable_binary`: includes a compiled or unreadable program, so the scan could not verify what it does.<br/>
        /// - `other`: raises any other concern, including one newer than this list.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPluginContentScan(
            global::Anthropic.BetaPluginContentScanStatus status,
            global::Anthropic.BetaPluginContentScanAssessment? assessment,
            global::Anthropic.BetaPluginContentScanReason? reason)
        {
            this.Assessment = assessment;
            this.Reason = reason;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPluginContentScan" /> class.
        /// </summary>
        public BetaPluginContentScan()
        {
        }

    }
}