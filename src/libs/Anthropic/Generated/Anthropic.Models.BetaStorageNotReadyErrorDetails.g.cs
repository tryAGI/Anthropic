
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// This workspace's storage isn't ready. Try again in a minute. If it still isn't ready after 10 minutes, check its status under Storage destinations in the Claude Console, then contact your Anthropic account team.
    /// </summary>
    public sealed partial class BetaStorageNotReadyErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"storage_not_ready"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "storage_not_ready";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaStorageNotReadyErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaStorageNotReadyErrorDetails(
            string errorCode = "storage_not_ready")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaStorageNotReadyErrorDetails" /> class.
        /// </summary>
        public BetaStorageNotReadyErrorDetails()
        {
        }

    }
}