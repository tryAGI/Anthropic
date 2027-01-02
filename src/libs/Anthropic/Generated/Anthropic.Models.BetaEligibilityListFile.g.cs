
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The length and hash of a version's file: of the file itself, not of a compressed transfer.
    /// </summary>
    public sealed partial class BetaEligibilityListFile
    {
        /// <summary>
        /// The file's length in bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SizeBytes { get; set; }

        /// <summary>
        /// The SHA-256 of the file's bytes, as 64 lowercase hexadecimal characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha256")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Sha256 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEligibilityListFile" /> class.
        /// </summary>
        /// <param name="sizeBytes">
        /// The file's length in bytes.
        /// </param>
        /// <param name="sha256">
        /// The SHA-256 of the file's bytes, as 64 lowercase hexadecimal characters.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaEligibilityListFile(
            int sizeBytes,
            string sha256)
        {
            this.SizeBytes = sizeBytes;
            this.Sha256 = sha256 ?? throw new global::System.ArgumentNullException(nameof(sha256));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEligibilityListFile" /> class.
        /// </summary>
        public BetaEligibilityListFile()
        {
        }

    }
}