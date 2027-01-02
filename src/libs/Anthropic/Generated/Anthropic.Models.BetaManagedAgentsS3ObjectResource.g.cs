
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One S3 object copied into the session's sandbox.<br/>
    /// Example: {"type":"s3_object","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1c","s3_uri":"s3://acme-agents/templates/report.xlsx","region":"us-east-1","mount_path":"/mnt/workspace/report.xlsx","description":null,"instructions":null,"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
    /// </summary>
    public sealed partial class BetaManagedAgentsS3ObjectResource
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"s3_object"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "s3_object";

        /// <summary>
        /// Unique identifier of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The S3 object, with `{session_id}` filled in.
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
        /// Full path of the copied file in the sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MountPath { get; set; }

        /// <summary>
        /// What the file holds. Null if unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the agent should use the file. Null if unset.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3ObjectResource" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the resource.
        /// </param>
        /// <param name="s3Uri">
        /// The S3 object, with `{session_id}` filled in.
        /// </param>
        /// <param name="region">
        /// AWS Region of the bucket.
        /// </param>
        /// <param name="mountPath">
        /// Full path of the copied file in the sandbox.
        /// </param>
        /// <param name="createdAt">
        /// When the resource was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the resource was last updated.
        /// </param>
        /// <param name="description">
        /// What the file holds. Null if unset.
        /// </param>
        /// <param name="instructions">
        /// How the agent should use the file. Null if unset.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsS3ObjectResource(
            string id,
            string s3Uri,
            string region,
            string mountPath,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? description,
            string? instructions,
            string type = "s3_object")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.S3Uri = s3Uri ?? throw new global::System.ArgumentNullException(nameof(s3Uri));
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.MountPath = mountPath ?? throw new global::System.ArgumentNullException(nameof(mountPath));
            this.Description = description;
            this.Instructions = instructions;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3ObjectResource" /> class.
        /// </summary>
        public BetaManagedAgentsS3ObjectResource()
        {
        }

    }
}