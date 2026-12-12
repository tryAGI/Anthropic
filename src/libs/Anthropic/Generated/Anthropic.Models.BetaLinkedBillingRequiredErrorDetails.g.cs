
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization can only send requests that are billed to a customer through Linked billing. This request doesn't bill a user profile, or it bills one that's linked to the organization itself. Set `billing_policy.bill_to` to `"user_profile"` and name the customer's user profile in the `anthropic-user-profile-id` header.
    /// </summary>
    public sealed partial class BetaLinkedBillingRequiredErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"linked_billing_required"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "linked_billing_required";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaLinkedBillingRequiredErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaLinkedBillingRequiredErrorDetails(
            string errorCode = "linked_billing_required")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaLinkedBillingRequiredErrorDetails" /> class.
        /// </summary>
        public BetaLinkedBillingRequiredErrorDetails()
        {
        }

    }
}