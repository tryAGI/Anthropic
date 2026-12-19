
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An added entry of `read_only_repositories` names a repository that the Bundle grants write access to, and the request leaves `repositories` out.
    /// </summary>
    public sealed partial class BetaRepositoryWritableErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"repository_writable"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "repository_writable";

        /// <summary>
        /// Each such entry as sent, in the order sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repositories")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Repositories { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRepositoryWritableErrorDetails" /> class.
        /// </summary>
        /// <param name="repositories">
        /// Each such entry as sent, in the order sent.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaRepositoryWritableErrorDetails(
            global::System.Collections.Generic.IList<string> repositories,
            string errorCode = "repository_writable")
        {
            this.ErrorCode = errorCode;
            this.Repositories = repositories ?? throw new global::System.ArgumentNullException(nameof(repositories));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRepositoryWritableErrorDetails" /> class.
        /// </summary>
        public BetaRepositoryWritableErrorDetails()
        {
        }

    }
}