
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Parameters for adding a value to a tag key's list.
    /// </summary>
    public sealed partial class BetaAddProjectTagValueV1OrganizationsAppsProjectTagKeysProjectTagKeyIdValuesPostRequest
    {
        /// <summary>
        /// The value to add, 1 to 256 characters. A value that's already on the list, compared exactly and case-sensitively, is returned unchanged. If it's archived, it stays archived, so check `archived_at` in the response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAddProjectTagValueV1OrganizationsAppsProjectTagKeysProjectTagKeyIdValuesPostRequest" /> class.
        /// </summary>
        /// <param name="value">
        /// The value to add, 1 to 256 characters. A value that's already on the list, compared exactly and case-sensitively, is returned unchanged. If it's archived, it stays archived, so check `archived_at` in the response.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAddProjectTagValueV1OrganizationsAppsProjectTagKeysProjectTagKeyIdValuesPostRequest(
            string value)
        {
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAddProjectTagValueV1OrganizationsAppsProjectTagKeysProjectTagKeyIdValuesPostRequest" /> class.
        /// </summary>
        public BetaAddProjectTagValueV1OrganizationsAppsProjectTagKeysProjectTagKeyIdValuesPostRequest()
        {
        }

    }
}