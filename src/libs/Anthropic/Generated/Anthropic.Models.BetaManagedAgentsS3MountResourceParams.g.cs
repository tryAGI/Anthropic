
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An S3 folder to mount into the session's sandbox. It is mounted each time the sandbox starts. S3 folders and files must be turned on for your account (ask your AWS contact), or the create-session request fails with a 400 error. The session's `environment_id` must name an AgentCore Runtime on platform version V2, or an endpoint of one, and that runtime's image must be able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows how to build one). Otherwise the create-session request fails with a 400 error, or every start of the sandbox fails with `s3_mount_error`. The session's agent must have the `read` tool enabled.<br/>
    /// Example: {"type":"s3_mount","s3_uri":"s3://acme-agents/claims/2291/","region":"us-east-1","mount_path":"/mnt/claim","mount_as":"read_only","description":"The documents filed with claim 2291","instructions":"Cite the file and page for every fact you take from these."}
    /// </summary>
    public sealed partial class BetaManagedAgentsS3MountResourceParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"s3_mount"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "s3_mount";

        /// <summary>
        /// The S3 folder, as `s3://bucket/folder/` with one or more folder names. Up to 1024 characters, with any `{session_id}` filled in. The bucket must be a general purpose bucket. Use the bucket's name, not an access point alias. A folder name can be the template variable `{session_id}`. Send those characters as written: the service replaces them with the session's ID when the session is created.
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
        /// Where the folder is mounted in the sandbox: a path under `/mnt/` of letters, digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace` or anything under it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MountPath { get; set; }

        /// <summary>
        /// The mode the folder is mounted in each time the sandbox starts. Required, so no folder starts writable unless you ask for it. In a `read_write` folder a tool can create, replace and delete files, but cannot append to or rename them. A save that appends, renames or changes a file in place fails and can leave the file empty, so a tool should build the file elsewhere and copy it in.<br/>
        /// This is only the starting mode. Code in the sandbox may be able to mount the folder again in the other mode, and can call S3 directly as the execution role of the sandbox that `environment_id` names. That role is not the one in `execution_identity`. To keep a folder read-only, give the sandbox's execution role no write access to it.<br/>
        /// In either mode, the sandbox's execution role must be able to list and read the folder. A folder that it can write but not read can mount while it is empty, and then fail at every start with `s3_access_denied_error` once it holds a file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_as")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsS3MountResourceParamsMountAsJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsS3MountResourceParamsMountAs MountAs { get; set; }

        /// <summary>
        /// Whether the agent writes finished work here. If true, the model is told to put finished work there. Defaults to false, which null also selects. Needs `mount_as` to be `read_write`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_output")]
        public bool? IsOutput { get; set; }

        /// <summary>
        /// What the folder holds. Given to the model as context. Up to 1024 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the agent should use the folder. Given to the model as context. Up to 4096 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountResourceParams" /> class.
        /// </summary>
        /// <param name="s3Uri">
        /// The S3 folder, as `s3://bucket/folder/` with one or more folder names. Up to 1024 characters, with any `{session_id}` filled in. The bucket must be a general purpose bucket. Use the bucket's name, not an access point alias. A folder name can be the template variable `{session_id}`. Send those characters as written: the service replaces them with the session's ID when the session is created.
        /// </param>
        /// <param name="region">
        /// AWS Region of the bucket, such as `us-east-1`.
        /// </param>
        /// <param name="mountPath">
        /// Where the folder is mounted in the sandbox: a path under `/mnt/` of letters, digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace` or anything under it.
        /// </param>
        /// <param name="mountAs">
        /// The mode the folder is mounted in each time the sandbox starts. Required, so no folder starts writable unless you ask for it. In a `read_write` folder a tool can create, replace and delete files, but cannot append to or rename them. A save that appends, renames or changes a file in place fails and can leave the file empty, so a tool should build the file elsewhere and copy it in.<br/>
        /// This is only the starting mode. Code in the sandbox may be able to mount the folder again in the other mode, and can call S3 directly as the execution role of the sandbox that `environment_id` names. That role is not the one in `execution_identity`. To keep a folder read-only, give the sandbox's execution role no write access to it.<br/>
        /// In either mode, the sandbox's execution role must be able to list and read the folder. A folder that it can write but not read can mount while it is empty, and then fail at every start with `s3_access_denied_error` once it holds a file.
        /// </param>
        /// <param name="isOutput">
        /// Whether the agent writes finished work here. If true, the model is told to put finished work there. Defaults to false, which null also selects. Needs `mount_as` to be `read_write`.
        /// </param>
        /// <param name="description">
        /// What the folder holds. Given to the model as context. Up to 1024 characters.
        /// </param>
        /// <param name="instructions">
        /// How the agent should use the folder. Given to the model as context. Up to 4096 characters.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsS3MountResourceParams(
            string s3Uri,
            string region,
            string mountPath,
            global::Anthropic.BetaManagedAgentsS3MountResourceParamsMountAs mountAs,
            bool? isOutput,
            string? description,
            string? instructions,
            string type = "s3_mount")
        {
            this.Type = type;
            this.S3Uri = s3Uri ?? throw new global::System.ArgumentNullException(nameof(s3Uri));
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.MountPath = mountPath ?? throw new global::System.ArgumentNullException(nameof(mountPath));
            this.MountAs = mountAs;
            this.IsOutput = isOutput;
            this.Description = description;
            this.Instructions = instructions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3MountResourceParams" /> class.
        /// </summary>
        public BetaManagedAgentsS3MountResourceParams()
        {
        }

    }
}