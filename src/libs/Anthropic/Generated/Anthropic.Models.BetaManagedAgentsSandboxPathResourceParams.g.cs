
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A folder or file that the session's sandbox already holds. Nothing is mounted, and the path is not checked to exist. The session's agent must have the `read` tool enabled.<br/>
    /// Example: {"type":"sandbox_path","path":"/opt/reference-data","description":"Rate tables for 2026"}
    /// </summary>
    public sealed partial class BetaManagedAgentsSandboxPathResourceParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"sandbox_path"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "sandbox_path";

        /// <summary>
        /// Absolute path of the folder or file. Up to 1024 printable ASCII characters, with no ".." segment and no template variable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Whether the agent writes finished work here. If true, the model is told to put finished work there. Defaults to false, which null also selects.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_output")]
        public bool? IsOutput { get; set; }

        /// <summary>
        /// What the path holds. Given to the model as context. Up to 1024 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the agent should use the path. Given to the model as context. Up to 4096 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathResourceParams" /> class.
        /// </summary>
        /// <param name="path">
        /// Absolute path of the folder or file. Up to 1024 printable ASCII characters, with no ".." segment and no template variable.
        /// </param>
        /// <param name="isOutput">
        /// Whether the agent writes finished work here. If true, the model is told to put finished work there. Defaults to false, which null also selects.
        /// </param>
        /// <param name="description">
        /// What the path holds. Given to the model as context. Up to 1024 characters.
        /// </param>
        /// <param name="instructions">
        /// How the agent should use the path. Given to the model as context. Up to 4096 characters.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSandboxPathResourceParams(
            string path,
            bool? isOutput,
            string? description,
            string? instructions,
            string type = "sandbox_path")
        {
            this.Type = type;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.IsOutput = isOutput;
            this.Description = description;
            this.Instructions = instructions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathResourceParams" /> class.
        /// </summary>
        public BetaManagedAgentsSandboxPathResourceParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaManagedAgentsSandboxPathResourceParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaManagedAgentsSandboxPathResourceParams FromPath(string path)
        {
            return new BetaManagedAgentsSandboxPathResourceParams
            {
                Path = path,
            };
        }

    }
}