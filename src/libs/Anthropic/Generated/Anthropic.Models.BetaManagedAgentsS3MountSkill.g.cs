
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An S3 folder that contains skills, as returned in API responses.<br/>
    /// Example: {"type":"s3_mount","s3_uri":"s3://acme-agents/skills/claims/","region":"us-east-1","mount_path":"/mnt/team-skills"}
    /// </summary>
    public sealed partial class BetaManagedAgentsS3MountSkill
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"s3_mount"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "s3_mount";

        /// <summary>
        /// The S3 folder, with exactly one trailing `/`. `{session_id}` is returned as written.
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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountSkill" /> class.
        /// </summary>
        /// <param name="s3Uri">
        /// The S3 folder, with exactly one trailing `/`. `{session_id}` is returned as written.
        /// </param>
        /// <param name="region">
        /// AWS Region of the bucket.
        /// </param>
        /// <param name="mountPath">
        /// Where the folder is mounted in the sandbox.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsS3MountSkill(
            string s3Uri,
            string region,
            string mountPath,
            string type = "s3_mount")
        {
            this.Type = type;
            this.S3Uri = s3Uri ?? throw new global::System.ArgumentNullException(nameof(s3Uri));
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.MountPath = mountPath ?? throw new global::System.ArgumentNullException(nameof(mountPath));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountSkill" /> class.
        /// </summary>
        public BetaManagedAgentsS3MountSkill()
        {
        }

    }
}