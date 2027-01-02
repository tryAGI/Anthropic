
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaClaudeCodeRbacGroupDefaultManagedSettingsUpdateParams
    {
        /// <summary>
        /// The whole settings document, a JSON object of Claude Code managed settings. It replaces any stored document, or `null` clears the default settings. At most 1 MiB, measured as compact JSON with non-ASCII characters written as Unicode escapes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("settings")]
        public object? Settings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeCodeRbacGroupDefaultManagedSettingsUpdateParams" /> class.
        /// </summary>
        /// <param name="settings">
        /// The whole settings document, a JSON object of Claude Code managed settings. It replaces any stored document, or `null` clears the default settings. At most 1 MiB, measured as compact JSON with non-ASCII characters written as Unicode escapes.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeCodeRbacGroupDefaultManagedSettingsUpdateParams(
            object? settings)
        {
            this.Settings = settings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeCodeRbacGroupDefaultManagedSettingsUpdateParams" /> class.
        /// </summary>
        public BetaClaudeCodeRbacGroupDefaultManagedSettingsUpdateParams()
        {
        }

    }
}