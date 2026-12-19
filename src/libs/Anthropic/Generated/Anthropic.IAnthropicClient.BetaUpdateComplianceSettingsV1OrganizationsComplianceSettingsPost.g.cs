#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// Update Compliance Settings<br/>
        /// Update your organization's Compliance Settings.<br/>
        /// Setting `state` to `enabled` turns on the Compliance API and begins<br/>
        /// capturing organization activity events. Setting it to `disabled` turns<br/>
        /// both off. Access Transparency events are an exception: they are still<br/>
        /// captured while the Compliance API is disabled, and the Compliance API<br/>
        /// activity feed returns them once it is enabled again. `state` reflects<br/>
        /// whether the Compliance API is enabled.<br/>
        /// A request that sets `state` to its current value succeeds and leaves the<br/>
        /// resource unchanged. Automated provisioning never disables compliance<br/>
        /// settings.<br/>
        /// A `disabled` request that would turn the Compliance API off can be refused<br/>
        /// with a 400 error (`error_code` `compliance_api_in_use`) if the organization<br/>
        /// has a feature that requires it. The error message says which feature.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional. Send `efs-2026-10-01` in this header to use this endpoint's beta features: additional parameters, accepted values and response fields.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaComplianceSettings> BetaUpdateComplianceSettingsV1OrganizationsComplianceSettingsPostAsync(

            global::Anthropic.BetaComplianceSettingsUpdateParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Compliance Settings<br/>
        /// Update your organization's Compliance Settings.<br/>
        /// Setting `state` to `enabled` turns on the Compliance API and begins<br/>
        /// capturing organization activity events. Setting it to `disabled` turns<br/>
        /// both off. Access Transparency events are an exception: they are still<br/>
        /// captured while the Compliance API is disabled, and the Compliance API<br/>
        /// activity feed returns them once it is enabled again. `state` reflects<br/>
        /// whether the Compliance API is enabled.<br/>
        /// A request that sets `state` to its current value succeeds and leaves the<br/>
        /// resource unchanged. Automated provisioning never disables compliance<br/>
        /// settings.<br/>
        /// A `disabled` request that would turn the Compliance API off can be refused<br/>
        /// with a 400 error (`error_code` `compliance_api_in_use`) if the organization<br/>
        /// has a feature that requires it. The error message says which feature.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional. Send `efs-2026-10-01` in this header to use this endpoint's beta features: additional parameters, accepted values and response fields.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaComplianceSettings>> BetaUpdateComplianceSettingsV1OrganizationsComplianceSettingsPostAsResponseAsync(

            global::Anthropic.BetaComplianceSettingsUpdateParams request,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Compliance Settings<br/>
        /// Update your organization's Compliance Settings.<br/>
        /// Setting `state` to `enabled` turns on the Compliance API and begins<br/>
        /// capturing organization activity events. Setting it to `disabled` turns<br/>
        /// both off. Access Transparency events are an exception: they are still<br/>
        /// captured while the Compliance API is disabled, and the Compliance API<br/>
        /// activity feed returns them once it is enabled again. `state` reflects<br/>
        /// whether the Compliance API is enabled.<br/>
        /// A request that sets `state` to its current value succeeds and leaves the<br/>
        /// resource unchanged. Automated provisioning never disables compliance<br/>
        /// settings.<br/>
        /// A `disabled` request that would turn the Compliance API off can be refused<br/>
        /// with a 400 error (`error_code` `compliance_api_in_use`) if the organization<br/>
        /// has a feature that requires it. The error message says which feature.
        /// </summary>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional. Send `efs-2026-10-01` in this header to use this endpoint's beta features: additional parameters, accepted values and response fields.
        /// </param>
        /// <param name="state">
        /// Desired state. Accepts the string shorthand "enabled" or "disabled" in place of the object form; the response always returns the canonical object form.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaComplianceSettings> BetaUpdateComplianceSettingsV1OrganizationsComplianceSettingsPostAsync(
            global::Anthropic.BetaComplianceSettingsStateParams state,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}