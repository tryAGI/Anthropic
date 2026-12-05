
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A folder in the session's sandbox that contains skills. The session's agent must have the `read` tool enabled.<br/>
    /// Example: {"type":"sandbox_path","path":"/workspace/skills"}
    /// </summary>
    public sealed partial class BetaManagedAgentsSandboxPathSkillParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"sandbox_path"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "sandbox_path";

        /// <summary>
        /// Absolute path of the folder. Up to 1024 printable ASCII characters, with no ".." segment and no template variable. Not `/mnt/memory` or anything under it, because sessions write there.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathSkillParams" /> class.
        /// </summary>
        /// <param name="path">
        /// Absolute path of the folder. Up to 1024 printable ASCII characters, with no ".." segment and no template variable. Not `/mnt/memory` or anything under it, because sessions write there.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSandboxPathSkillParams(
            string path,
            string type = "sandbox_path")
        {
            this.Type = type;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathSkillParams" /> class.
        /// </summary>
        public BetaManagedAgentsSandboxPathSkillParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaManagedAgentsSandboxPathSkillParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaManagedAgentsSandboxPathSkillParams FromPath(string path)
        {
            return new BetaManagedAgentsSandboxPathSkillParams
            {
                Path = path,
            };
        }

    }
}