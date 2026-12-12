
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One S3 object to copy into the session's sandbox. It is copied when the sandbox first starts, and again at a later start only if the copy is gone. To keep a changed file, have the agent save it in an `s3_mount` folder mounted `read_write`. An object can be up to 100 MB, and the objects of one session up to 250 MB in all, where 1 MB is 1,000,000 bytes. S3 folders and files must be turned on for your account (ask your AWS contact), or the create-session request fails with a 400 error. The session's `environment_id` must name an AgentCore Runtime on platform version V2, or an endpoint of one, and that runtime's image must be able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows how to build one). Otherwise the create-session request fails with a 400 error, or every start of the sandbox fails with `s3_copy_error`. The session's agent must have the `read` tool enabled. The runtime's execution role must be able to read the object. That role is not the one in `execution_identity`.<br/>
    /// Example: {"type":"s3_object","s3_uri":"s3://acme-agents/templates/report.xlsx","region":"us-east-1","mount_path":"/mnt/workspace/report.xlsx"}
    /// </summary>
    public sealed partial class BetaManagedAgentsS3ObjectResourceParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"s3_object"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "s3_object";

        /// <summary>
        /// The S3 object, as `s3://bucket/name` or `s3://bucket/folder/name`, with no trailing `/`. Up to 1024 bytes in total, with any `{session_id}` filled in, and up to 255 bytes in each name after the bucket. The bucket must be a general purpose bucket. Use the bucket's name, not an access point alias.<br/>
        /// Each folder name must begin with an ASCII letter or digit and hold only ASCII letters, digits, `.`, `_` and `-`.<br/>
        /// The object's own name can hold spaces and letters of any script, as in `Q3 report.xlsx`. It cannot hold a control character, a double quote, a backtick, a backslash, braces, square or angle brackets, or any of `#`, `$`, `%`, `*`, `?`, `^`, `|` and `~`. It cannot begin with `-`, begin or end with a space, or be `.` or `..`. Some invisible or unassigned characters also fail with a 400 error. Write the name as S3 stores it: a space stays a space, not `%20`.<br/>
        /// If the service does not support spaces or other such characters in the object's name, the request fails with a 400 error, and a retry does not help. Copy the object to a name that begins with an ASCII letter or digit and holds only ASCII letters, digits, `.`, `_` and `-`, and send that name.<br/>
        /// Any name after the bucket can be exactly the template variable `{session_id}`, with no other text in that name. Send those characters as written: the service replaces them with the session's ID when the session is created.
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
        /// Full path of the copied file, its name included: a path under `/mnt/` of letters, digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace` itself; a path under it is accepted. The copy fails with `s3_copy_error` if the session's tools cannot write there, so use a path they can write to, such as one under `/mnt/workspace`. It fails with `mount_path_conflict_error` if the path is on storage shared between sessions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MountPath { get; set; }

        /// <summary>
        /// What the file holds. Given to the model as context. Up to 1024 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the agent should use the file. Given to the model as context. Up to 4096 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3ObjectResourceParams" /> class.
        /// </summary>
        /// <param name="s3Uri">
        /// The S3 object, as `s3://bucket/name` or `s3://bucket/folder/name`, with no trailing `/`. Up to 1024 bytes in total, with any `{session_id}` filled in, and up to 255 bytes in each name after the bucket. The bucket must be a general purpose bucket. Use the bucket's name, not an access point alias.<br/>
        /// Each folder name must begin with an ASCII letter or digit and hold only ASCII letters, digits, `.`, `_` and `-`.<br/>
        /// The object's own name can hold spaces and letters of any script, as in `Q3 report.xlsx`. It cannot hold a control character, a double quote, a backtick, a backslash, braces, square or angle brackets, or any of `#`, `$`, `%`, `*`, `?`, `^`, `|` and `~`. It cannot begin with `-`, begin or end with a space, or be `.` or `..`. Some invisible or unassigned characters also fail with a 400 error. Write the name as S3 stores it: a space stays a space, not `%20`.<br/>
        /// If the service does not support spaces or other such characters in the object's name, the request fails with a 400 error, and a retry does not help. Copy the object to a name that begins with an ASCII letter or digit and holds only ASCII letters, digits, `.`, `_` and `-`, and send that name.<br/>
        /// Any name after the bucket can be exactly the template variable `{session_id}`, with no other text in that name. Send those characters as written: the service replaces them with the session's ID when the session is created.
        /// </param>
        /// <param name="region">
        /// AWS Region of the bucket, such as `us-east-1`.
        /// </param>
        /// <param name="mountPath">
        /// Full path of the copied file, its name included: a path under `/mnt/` of letters, digits, `.`, `_`, `-` and `/`, with no empty, "." or ".." segment and no trailing `/`. Up to 1024 characters, and up to 255 characters in each segment. A segment is the text between two `/`, or the text after the last `/`. Not `/mnt/workspace` itself; a path under it is accepted. The copy fails with `s3_copy_error` if the session's tools cannot write there, so use a path they can write to, such as one under `/mnt/workspace`. It fails with `mount_path_conflict_error` if the path is on storage shared between sessions.
        /// </param>
        /// <param name="description">
        /// What the file holds. Given to the model as context. Up to 1024 characters.
        /// </param>
        /// <param name="instructions">
        /// How the agent should use the file. Given to the model as context. Up to 4096 characters.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsS3ObjectResourceParams(
            string s3Uri,
            string region,
            string mountPath,
            string? description,
            string? instructions,
            string type = "s3_object")
        {
            this.Type = type;
            this.S3Uri = s3Uri ?? throw new global::System.ArgumentNullException(nameof(s3Uri));
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.MountPath = mountPath ?? throw new global::System.ArgumentNullException(nameof(mountPath));
            this.Description = description;
            this.Instructions = instructions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsS3ObjectResourceParams" /> class.
        /// </summary>
        public BetaManagedAgentsS3ObjectResourceParams()
        {
        }

    }
}