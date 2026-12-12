
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization has a Business Associate Agreement (BAA), which does not cover Enterprise Frontier Safeguards, so the request changed nothing. Make the change in the Claude Console and confirm that no protected health information (PHI) will be sent to the Workspace.
    /// </summary>
    public sealed partial class BetaBaaConfirmationRequiredErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"baa_confirmation_required"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "baa_confirmation_required";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaBaaConfirmationRequiredErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaBaaConfirmationRequiredErrorDetails(
            string errorCode = "baa_confirmation_required")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaBaaConfirmationRequiredErrorDetails" /> class.
        /// </summary>
        public BetaBaaConfirmationRequiredErrorDetails()
        {
        }

    }
}