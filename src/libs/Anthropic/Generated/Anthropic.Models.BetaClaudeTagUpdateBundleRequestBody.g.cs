
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaClaudeTagUpdateBundleRequestBody
    {
        /// <summary>
        /// Instructions for Claude, up to 10,000 bytes (UTF-8), added to the instructions of every session that can use the Bundle. Null or an empty string clears them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// The Bundle's name: a single line of up to 200 bytes (UTF-8) that is not blank. Another Bundle can have the same name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// What the Bundle is for, up to 2,000 bytes (UTF-8). Leading and trailing white space is removed. Null or blank clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundleRequestBody" /> class.
        /// </summary>
        /// <param name="instructions">
        /// Instructions for Claude, up to 10,000 bytes (UTF-8), added to the instructions of every session that can use the Bundle. Null or an empty string clears them.
        /// </param>
        /// <param name="displayName">
        /// The Bundle's name: a single line of up to 200 bytes (UTF-8) that is not blank. Another Bundle can have the same name.
        /// </param>
        /// <param name="description">
        /// What the Bundle is for, up to 2,000 bytes (UTF-8). Leading and trailing white space is removed. Null or blank clears it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagUpdateBundleRequestBody(
            string? instructions,
            string? displayName,
            string? description)
        {
            this.Instructions = instructions;
            this.DisplayName = displayName;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundleRequestBody" /> class.
        /// </summary>
        public BetaClaudeTagUpdateBundleRequestBody()
        {
        }

    }
}