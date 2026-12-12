
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request sets no `inference_geo`, and its workspace has no default inference geo that the request can use. Set `inference_geo` on the request, or set the workspace's default.
    /// </summary>
    public sealed partial class BetaInferenceGeoRequiredErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"inference_geo_required"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "inference_geo_required";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaInferenceGeoRequiredErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaInferenceGeoRequiredErrorDetails(
            string errorCode = "inference_geo_required")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaInferenceGeoRequiredErrorDetails" /> class.
        /// </summary>
        public BetaInferenceGeoRequiredErrorDetails()
        {
        }

    }
}