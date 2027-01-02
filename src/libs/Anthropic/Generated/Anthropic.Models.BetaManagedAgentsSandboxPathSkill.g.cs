
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A folder in the session's sandbox that contains skills, as returned in API responses.<br/>
    /// Example: {"type":"sandbox_path","path":"/workspace/skills"}
    /// </summary>
    public sealed partial class BetaManagedAgentsSandboxPathSkill
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"sandbox_path"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "sandbox_path";

        /// <summary>
        /// Absolute path of the folder.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathSkill" /> class.
        /// </summary>
        /// <param name="path">
        /// Absolute path of the folder.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSandboxPathSkill(
            string path,
            string type = "sandbox_path")
        {
            this.Type = type;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathSkill" /> class.
        /// </summary>
        public BetaManagedAgentsSandboxPathSkill()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaManagedAgentsSandboxPathSkill"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaManagedAgentsSandboxPathSkill FromPath(string path)
        {
            return new BetaManagedAgentsSandboxPathSkill
            {
                Path = path,
            };
        }

    }
}