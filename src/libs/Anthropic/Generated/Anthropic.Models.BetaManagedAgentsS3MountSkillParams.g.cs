
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An S3 folder that contains skills. It is mounted read-only at `mount_path` each time the session's sandbox starts. S3 folders and files must be turned on for your account (ask your AWS contact), or any request that names this entry fails with a 400 error. The session's `environment_id` must name an AgentCore Runtime on platform version V2, or an endpoint of one, and that runtime's image must be able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows how to build one). Otherwise the create-session request fails with a 400 error, or every start of the sandbox fails with `s3_mount_error`. The session's agent must have the `read` tool enabled. The runtime's execution role must be able to list and read the folder. That role is not the one in `execution_identity`.<br/>
    /// Example: {"type":"s3_mount","s3_uri":"s3://acme-agents/skills/claims/","region":"us-east-1","mount_path":"/mnt/team-skills"}
    /// </summary>
    public sealed partial class BetaManagedAgentsS3MountSkillParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"s3_mount"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "s3_mount";

        /// <summary>
        /// The S3 folder, as `s3://bucket/folder/` with one or more folder names. Up to 1024 characters, with any `{session_id}` filled in. The bucket must be a general purpose bucket. Use the bucket's name, not an access point alias. A folder name can be the template variable `{session_id}`. Send those characters as written: the service replaces them with each session's own ID when that session is created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("s3_uri")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string S3Uri { get; set; }

        /// <summary>
        /// AWS Region of the bucket, such as `us-east-1`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// Where the folder is mounted in the sandbox: a path under `/mnt/` of letters, digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace`, `/mnt/memory`, or anything under either.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountSkillParams" /> class.
        /// </summary>
        /// <param name="s3Uri">
        /// The S3 folder, as `s3://bucket/folder/` with one or more folder names. Up to 1024 characters, with any `{session_id}` filled in. The bucket must be a general purpose bucket. Use the bucket's name, not an access point alias. A folder name can be the template variable `{session_id}`. Send those characters as written: the service replaces them with each session's own ID when that session is created.
        /// </param>
        /// <param name="region">
        /// AWS Region of the bucket, such as `us-east-1`.
        /// </param>
        /// <param name="mountPath">
        /// Where the folder is mounted in the sandbox: a path under `/mnt/` of letters, digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace`, `/mnt/memory`, or anything under either.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsS3MountSkillParams(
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountSkillParams" /> class.
        /// </summary>
        public BetaManagedAgentsS3MountSkillParams()
        {
        }

    }
}