
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An added entry is a former name of a repository that is available to the organization.
    /// </summary>
    public sealed partial class BetaRepositoryRenamedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"repository_renamed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "repository_renamed";

        /// <summary>
        /// Each such entry as sent, mapped to the repository's current entry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_names")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> CurrentNames { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRepositoryRenamedErrorDetails" /> class.
        /// </summary>
        /// <param name="currentNames">
        /// Each such entry as sent, mapped to the repository's current entry.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaRepositoryRenamedErrorDetails(
            global::System.Collections.Generic.Dictionary<string, string> currentNames,
            string errorCode = "repository_renamed")
        {
            this.ErrorCode = errorCode;
            this.CurrentNames = currentNames ?? throw new global::System.ArgumentNullException(nameof(currentNames));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRepositoryRenamedErrorDetails" /> class.
        /// </summary>
        public BetaRepositoryRenamedErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaRepositoryRenamedErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaRepositoryRenamedErrorDetails FromCurrentNames(global::System.Collections.Generic.Dictionary<string, string> currentNames)
        {
            return new BetaRepositoryRenamedErrorDetails
            {
                CurrentNames = currentNames,
            };
        }

    }
}