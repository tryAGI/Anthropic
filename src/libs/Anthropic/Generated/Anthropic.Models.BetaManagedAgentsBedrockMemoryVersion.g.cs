
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One entry in a memory's history on Amazon Bedrock, recording a single change and who made it.<br/>
    /// Every change to a memory adds one version, whether it came through the API or through a memory tool. Retrieving a redacted version succeeds, with `content`, `path`, `content_size_bytes`, and `content_sha256` set to `null`. Check `redacted_at` to find out whether a version was redacted.<br/>
    /// Example: {"type":"memory_version","id":"memver_011CZkZBJq5dWxk9fVLNcPht","memory_store_id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd","memory_id":"mem_011CZkZ9X2dpNyB6YbtxvB6e","path":"/preferences/formatting.md","operation":"created","content":null,"content_size_bytes":28,"content_sha256":"ba7936d94c84d948a2232088f78228f175df6a8353b2d5bc9228eee5794a0024","created_by":{"type":"session_actor","session_id":"sesn_011CZkZAtmR3yMPDzynEDxu7","session_thread_id":"sthr_011CZkZVWa6oJjw1rgXZpnBt","tool_use_id":"sevt_011CZkZHLu7fYzm1hXNPeRjv"},"created_at":"2026-03-15T10:00:00Z","redacted_at":null,"redacted_by":null}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockMemoryVersion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"memory_version"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "memory_version";

        /// <summary>
        /// Unique identifier for this version (a `memver_...` value).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// ID of the memory store this version belongs to (a `memstore_...` value).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory_store_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MemoryStoreId { get; set; }

        /// <summary>
        /// The ID of the memory that this version belongs to (`mem_...`). It stays valid as a filter after the memory is deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MemoryId { get; set; }

        /// <summary>
        /// The memory's path at the time of this write. `null` when redacted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        /// The kind of change this version records: `created`, `modified`, or `deleted`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsMemoryVersionOperationJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsMemoryVersionOperation Operation { get; set; }

        /// <summary>
        /// The memory's UTF-8 text content as of this version. `null` when `view=basic`, when `operation` is `deleted`, or when redacted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// Size of `content` in bytes as of this version. `null` when `operation` is `deleted` or when redacted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_size_bytes")]
        public int? ContentSizeBytes { get; set; }

        /// <summary>
        /// Lowercase hex SHA-256 digest of `content` as of this version (64 characters). `null` when `operation` is `deleted` or when redacted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_sha256")]
        public string? ContentSha256 { get; set; }

        /// <summary>
        /// Who made this change to the memory. Redacting the version doesn't change this field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsBedrockMemoryActorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockMemoryActor CreatedBy { get; set; }

        /// <summary>
        /// When this version was written.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the version was redacted, or `null` if it hasn't been.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redacted_at")]
        public global::System.DateTime? RedactedAt { get; set; }

        /// <summary>
        /// The caller that redacted this version, or `null` if it has not been redacted. Never a session: no memory tool redacts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redacted_by")]
        public global::Anthropic.BetaManagedAgentsCallerIdentity? RedactedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryVersion" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier for this version (a `memver_...` value).
        /// </param>
        /// <param name="memoryStoreId">
        /// ID of the memory store this version belongs to (a `memstore_...` value).
        /// </param>
        /// <param name="memoryId">
        /// The ID of the memory that this version belongs to (`mem_...`). It stays valid as a filter after the memory is deleted.
        /// </param>
        /// <param name="operation">
        /// The kind of change this version records: `created`, `modified`, or `deleted`.
        /// </param>
        /// <param name="createdBy">
        /// Who made this change to the memory. Redacting the version doesn't change this field.
        /// </param>
        /// <param name="createdAt">
        /// When this version was written.
        /// </param>
        /// <param name="path">
        /// The memory's path at the time of this write. `null` when redacted.
        /// </param>
        /// <param name="content">
        /// The memory's UTF-8 text content as of this version. `null` when `view=basic`, when `operation` is `deleted`, or when redacted.
        /// </param>
        /// <param name="contentSizeBytes">
        /// Size of `content` in bytes as of this version. `null` when `operation` is `deleted` or when redacted.
        /// </param>
        /// <param name="contentSha256">
        /// Lowercase hex SHA-256 digest of `content` as of this version (64 characters). `null` when `operation` is `deleted` or when redacted.
        /// </param>
        /// <param name="redactedAt">
        /// When the version was redacted, or `null` if it hasn't been.
        /// </param>
        /// <param name="redactedBy">
        /// The caller that redacted this version, or `null` if it has not been redacted. Never a session: no memory tool redacts.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockMemoryVersion(
            string id,
            string memoryStoreId,
            string memoryId,
            global::Anthropic.BetaManagedAgentsMemoryVersionOperation operation,
            global::Anthropic.BetaManagedAgentsBedrockMemoryActor createdBy,
            global::System.DateTime createdAt,
            string? path,
            string? content,
            int? contentSizeBytes,
            string? contentSha256,
            global::System.DateTime? redactedAt,
            global::Anthropic.BetaManagedAgentsCallerIdentity? redactedBy,
            string type = "memory_version")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.MemoryStoreId = memoryStoreId ?? throw new global::System.ArgumentNullException(nameof(memoryStoreId));
            this.MemoryId = memoryId ?? throw new global::System.ArgumentNullException(nameof(memoryId));
            this.Path = path;
            this.Operation = operation;
            this.Content = content;
            this.ContentSizeBytes = contentSizeBytes;
            this.ContentSha256 = contentSha256;
            this.CreatedBy = createdBy;
            this.CreatedAt = createdAt;
            this.RedactedAt = redactedAt;
            this.RedactedBy = redactedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockMemoryVersion" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockMemoryVersion()
        {
        }

    }
}