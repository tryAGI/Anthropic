
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A folder or file that the session's sandbox already holds.<br/>
    /// Example: {"type":"sandbox_path","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1d","path":"/opt/reference-data","is_output":false,"description":"Rate tables for 2026","instructions":null,"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
    /// </summary>
    public sealed partial class BetaManagedAgentsSandboxPathResource
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"sandbox_path"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "sandbox_path";

        /// <summary>
        /// Unique identifier of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Absolute path of the folder or file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Whether the agent writes finished work here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_output")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsOutput { get; set; }

        /// <summary>
        /// What the path holds. Null if unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the agent should use the path. Null if unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// When the resource was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the resource was last updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathResource" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the resource.
        /// </param>
        /// <param name="path">
        /// Absolute path of the folder or file.
        /// </param>
        /// <param name="isOutput">
        /// Whether the agent writes finished work here.
        /// </param>
        /// <param name="createdAt">
        /// When the resource was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the resource was last updated.
        /// </param>
        /// <param name="description">
        /// What the path holds. Null if unset.
        /// </param>
        /// <param name="instructions">
        /// How the agent should use the path. Null if unset.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSandboxPathResource(
            string id,
            string path,
            bool isOutput,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? description,
            string? instructions,
            string type = "sandbox_path")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.IsOutput = isOutput;
            this.Description = description;
            this.Instructions = instructions;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSandboxPathResource" /> class.
        /// </summary>
        public BetaManagedAgentsSandboxPathResource()
        {
        }

    }
}