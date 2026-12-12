#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Workspaces
        /// </summary>
        /// <param name="includeArchived">
        /// Whether to include Workspaces that have been archived in the response<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeDefault">
        /// Whether to include the organization's default Workspace in the response<br/>
        /// Default Value: false
        /// </param>
        /// <param name="userProfileIds">
        /// Only the Workspaces with one of these user profiles (`uprof_...`) attached. At most 10 IDs. `before_id` isn't accepted with this filter; page forward with `after_id`.
        /// </param>
        /// <param name="ids">
        /// Only the Workspaces with these IDs, at most 100. `include_archived` and `include_default` still apply, and IDs of Workspaces the caller can't list are left out.
        /// </param>
        /// <param name="beforeId">
        /// ID of the object to use as a cursor for pagination. When provided, returns the page of results immediately before this object.
        /// </param>
        /// <param name="afterId">
        /// ID of the object to use as a cursor for pagination. When provided, returns the page of results immediately after this object.
        /// </param>
        /// <param name="limit">
        /// Number of items to return per page.<br/>
        /// Defaults to `20`. Ranges from `1` to `1000`.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional. Send `efs-2026-10-01` in this header to use this endpoint's beta features: additional parameters, accepted values and response fields.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaListResponseWorkspace> BetaListWorkspacesV1OrganizationsWorkspacesGetAsync(
            bool? includeArchived = default,
            bool? includeDefault = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Workspaces
        /// </summary>
        /// <param name="includeArchived">
        /// Whether to include Workspaces that have been archived in the response<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeDefault">
        /// Whether to include the organization's default Workspace in the response<br/>
        /// Default Value: false
        /// </param>
        /// <param name="userProfileIds">
        /// Only the Workspaces with one of these user profiles (`uprof_...`) attached. At most 10 IDs. `before_id` isn't accepted with this filter; page forward with `after_id`.
        /// </param>
        /// <param name="ids">
        /// Only the Workspaces with these IDs, at most 100. `include_archived` and `include_default` still apply, and IDs of Workspaces the caller can't list are left out.
        /// </param>
        /// <param name="beforeId">
        /// ID of the object to use as a cursor for pagination. When provided, returns the page of results immediately before this object.
        /// </param>
        /// <param name="afterId">
        /// ID of the object to use as a cursor for pagination. When provided, returns the page of results immediately after this object.
        /// </param>
        /// <param name="limit">
        /// Number of items to return per page.<br/>
        /// Defaults to `20`. Ranges from `1` to `1000`.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional. Send `efs-2026-10-01` in this header to use this endpoint's beta features: additional parameters, accepted values and response fields.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaListResponseWorkspace>> BetaListWorkspacesV1OrganizationsWorkspacesGetAsResponseAsync(
            bool? includeArchived = default,
            bool? includeDefault = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? beforeId = default,
            string? afterId = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListWorkspacesV1OrganizationsWorkspacesGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaWorkspace&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="includeArchived">
        /// Whether to include Workspaces that have been archived in the response<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeDefault">
        /// Whether to include the organization's default Workspace in the response<br/>
        /// Default Value: false
        /// </param>
        /// <param name="userProfileIds">
        /// Only the Workspaces with one of these user profiles (`uprof_...`) attached. At most 10 IDs. `before_id` isn't accepted with this filter; page forward with `after_id`.
        /// </param>
        /// <param name="ids">
        /// Only the Workspaces with these IDs, at most 100. `include_archived` and `include_default` still apply, and IDs of Workspaces the caller can't list are left out.
        /// </param>
        /// <param name="beforeId">
        /// ID of the object to use as a cursor for pagination. When provided, returns the page of results immediately before this object.
        /// </param>
        /// <param name="limit">
        /// Number of items to return per page.<br/>
        /// Defaults to `20`. Ranges from `1` to `1000`.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicVersion">
        /// The version of the Claude API you want to use.<br/>
        /// Read more about versioning and our version history [here](https://platform.claude.com/docs/en/api/versioning).
        /// </param>
        /// <param name="anthropicBeta">
        /// Optional. Send `efs-2026-10-01` in this header to use this endpoint's beta features: additional parameters, accepted values and response fields.
        /// </param>
        /// <param name="afterId">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaWorkspace> BetaListWorkspacesV1OrganizationsWorkspacesGetAutoPagingAsync(
              bool? includeArchived = default,
            bool? includeDefault = default,
            global::System.Collections.Generic.IList<string>? userProfileIds = default,
            global::System.Collections.Generic.IList<string>? ids = default,
            string? beforeId = default,
            int? limit = default,
            string? anthropicVersion = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? afterId = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}