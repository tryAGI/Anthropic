#nullable enable

namespace Anthropic
{
    public partial interface IAnthropicClient
    {
        /// <summary>
        /// List Academy Enrollments<br/>
        /// List the Academy Enrollments of the organization's members. Each one shows a member's progress in one Claude Academy course.<br/>
        /// The list includes only current members' enrollments that count toward the organization. An enrollment usually counts toward the organization that the member was signed in to when they enrolled. An enrollment can leave the list without notice, such as when a member leaves the organization or deletes their Claude Academy data.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:academy` scope.<br/>
        /// This endpoint is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="orderBy">
        /// Default Value: created_at
        /// </param>
        /// <param name="order">
        /// Default Value: desc
        /// </param>
        /// <param name="updatedAtGte"></param>
        /// <param name="updatedAtGt"></param>
        /// <param name="updatedAtLte"></param>
        /// <param name="updatedAtLt"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.BetaAcademyEnrollmentListResponse> BetaListAcademyEnrollmentsV1OrganizationsAcademyEnrollmentsGetAsync(
            global::Anthropic.BetaAcademyEnrollmentListOrderBy? orderBy = default,
            global::Anthropic.BetaAcademyEnrollmentListOrder? order = default,
            global::System.DateTime? updatedAtGte = default,
            global::System.DateTime? updatedAtGt = default,
            global::System.DateTime? updatedAtLte = default,
            global::System.DateTime? updatedAtLt = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Academy Enrollments<br/>
        /// List the Academy Enrollments of the organization's members. Each one shows a member's progress in one Claude Academy course.<br/>
        /// The list includes only current members' enrollments that count toward the organization. An enrollment usually counts toward the organization that the member was signed in to when they enrolled. An enrollment can leave the list without notice, such as when a member leaves the organization or deletes their Claude Academy data.<br/>
        /// **Accepted credentials:** an Admin API key with the `read:academy` scope.<br/>
        /// This endpoint is available to Claude Enterprise organizations only. It is not available to Claude Platform (Claude Console) organizations, or to organizations with HIPAA readiness enabled.
        /// </summary>
        /// <param name="orderBy">
        /// Default Value: created_at
        /// </param>
        /// <param name="order">
        /// Default Value: desc
        /// </param>
        /// <param name="updatedAtGte"></param>
        /// <param name="updatedAtGt"></param>
        /// <param name="updatedAtLte"></param>
        /// <param name="updatedAtLt"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="page"></param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Anthropic.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Anthropic.AutoSDKHttpResponse<global::Anthropic.BetaAcademyEnrollmentListResponse>> BetaListAcademyEnrollmentsV1OrganizationsAcademyEnrollmentsGetAsResponseAsync(
            global::Anthropic.BetaAcademyEnrollmentListOrderBy? orderBy = default,
            global::Anthropic.BetaAcademyEnrollmentListOrder? order = default,
            global::System.DateTime? updatedAtGte = default,
            global::System.DateTime? updatedAtGt = default,
            global::System.DateTime? updatedAtLte = default,
            global::System.DateTime? updatedAtLt = default,
            int? limit = default,
            string? page = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            global::Anthropic.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps BetaListAcademyEnrollmentsV1OrganizationsAcademyEnrollmentsGetAsync as an IAsyncEnumerable&lt;global::Anthropic.BetaAcademyEnrollment&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="orderBy">
        /// Default Value: created_at
        /// </param>
        /// <param name="order">
        /// Default Value: desc
        /// </param>
        /// <param name="updatedAtGte"></param>
        /// <param name="updatedAtGt"></param>
        /// <param name="updatedAtLte"></param>
        /// <param name="updatedAtLt"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="anthropicBeta"></param>
        /// <param name="anthropicVersion"></param>
        /// <param name="page">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::Anthropic.BetaAcademyEnrollment> BetaListAcademyEnrollmentsV1OrganizationsAcademyEnrollmentsGetAutoPagingAsync(
              global::Anthropic.BetaAcademyEnrollmentListOrderBy? orderBy = default,
            global::Anthropic.BetaAcademyEnrollmentListOrder? order = default,
            global::System.DateTime? updatedAtGte = default,
            global::System.DateTime? updatedAtGt = default,
            global::System.DateTime? updatedAtLte = default,
            global::System.DateTime? updatedAtLt = default,
            int? limit = default,
            global::System.Collections.Generic.IList<global::Anthropic.AnthropicBeta>? anthropicBeta = default,
            string? anthropicVersion = default,
            string? page = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}