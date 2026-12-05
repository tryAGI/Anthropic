
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The API could not confirm that this request came from your organization, so it refused a change to an API key. If you were updating an API key, the key did not change. If you were archiving a service account, it is archived, but some of its API keys are not. If you were removing a user, they are still a member, but they may be signed out and some of their API keys may be turned off. It is safe to send the same request again. If the error continues, contact Anthropic support and give them the `request_id` from this response.
    /// </summary>
    public sealed partial class BetaApiKeyRequesterUnconfirmedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"api_key_requester_unconfirmed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "api_key_requester_unconfirmed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaApiKeyRequesterUnconfirmedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaApiKeyRequesterUnconfirmedErrorDetails(
            string errorCode = "api_key_requester_unconfirmed")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaApiKeyRequesterUnconfirmedErrorDetails" /> class.
        /// </summary>
        public BetaApiKeyRequesterUnconfirmedErrorDetails()
        {
        }

    }
}