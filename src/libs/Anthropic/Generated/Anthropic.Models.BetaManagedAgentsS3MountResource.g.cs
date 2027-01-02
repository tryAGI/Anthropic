
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An S3 folder mounted into the session's sandbox.<br/>
    /// Example: {"type":"s3_mount","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1a","s3_uri":"s3://acme-agents/claims/2291/","region":"us-east-1","mount_path":"/mnt/claim","mount_as":"read_only","is_output":false,"description":"The documents filed with claim 2291","instructions":"Cite the file and page for every fact you take from these.","created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
    /// </summary>
    public sealed partial class BetaManagedAgentsS3MountResource
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"s3_mount"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "s3_mount";

        /// <summary>
        /// Unique identifier of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The S3 folder, with `{session_id}` filled in and exactly one trailing `/`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("s3_uri")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string S3Uri { get; set; }

        /// <summary>
        /// AWS Region of the bucket.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// Where the folder is mounted in the sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MountPath { get; set; }

        /// <summary>
        /// The mode the folder is mounted in each time the sandbox starts, as set when the session was created. It does not report the folder's current mode.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_as")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsS3MountResourceMountAsJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsS3MountResourceMountAs MountAs { get; set; }

        /// <summary>
        /// Whether the agent writes finished work here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_output")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsOutput { get; set; }

        /// <summary>
        /// What the folder holds. Null if unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the agent should use the folder. Null if unset.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountResource" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the resource.
        /// </param>
        /// <param name="s3Uri">
        /// The S3 folder, with `{session_id}` filled in and exactly one trailing `/`.
        /// </param>
        /// <param name="region">
        /// AWS Region of the bucket.
        /// </param>
        /// <param name="mountPath">
        /// Where the folder is mounted in the sandbox.
        /// </param>
        /// <param name="mountAs">
        /// The mode the folder is mounted in each time the sandbox starts, as set when the session was created. It does not report the folder's current mode.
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
        /// What the folder holds. Null if unset.
        /// </param>
        /// <param name="instructions">
        /// How the agent should use the folder. Null if unset.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsS3MountResource(
            string id,
            string s3Uri,
            string region,
            string mountPath,
            global::Anthropic.BetaManagedAgentsS3MountResourceMountAs mountAs,
            bool isOutput,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? description,
            string? instructions,
            string type = "s3_mount")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.S3Uri = s3Uri ?? throw new global::System.ArgumentNullException(nameof(s3Uri));
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.MountPath = mountPath ?? throw new global::System.ArgumentNullException(nameof(mountPath));
            this.MountAs = mountAs;
            this.IsOutput = isOutput;
            this.Description = description;
            this.Instructions = instructions;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountResource" /> class.
        /// </summary>
        public BetaManagedAgentsS3MountResource()
        {
        }

    }
}