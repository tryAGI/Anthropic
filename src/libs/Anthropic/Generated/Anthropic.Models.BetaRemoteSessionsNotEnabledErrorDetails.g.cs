
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Remote sessions are not enabled for the organization.
    /// </summary>
    public sealed partial class BetaRemoteSessionsNotEnabledErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"remote_sessions_not_enabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "remote_sessions_not_enabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRemoteSessionsNotEnabledErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaRemoteSessionsNotEnabledErrorDetails(
            string errorCode = "remote_sessions_not_enabled")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRemoteSessionsNotEnabledErrorDetails" /> class.
        /// </summary>
        public BetaRemoteSessionsNotEnabledErrorDetails()
        {
        }

    }
}