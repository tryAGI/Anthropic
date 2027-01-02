
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The member has completed the course.
    /// </summary>
    public sealed partial class BetaAcademyEnrollmentCompletedStatus
    {
        /// <summary>
        /// RFC 3339 timestamp of when the member completed the course; null when the date is not known.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completed_at")]
        public global::System.DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Default Value: completed
        /// </summary>
        /// <default>"completed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "completed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollmentCompletedStatus" /> class.
        /// </summary>
        /// <param name="completedAt">
        /// RFC 3339 timestamp of when the member completed the course; null when the date is not known.
        /// </param>
        /// <param name="type">
        /// Default Value: completed
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAcademyEnrollmentCompletedStatus(
            global::System.DateTime? completedAt,
            string type = "completed")
        {
            this.CompletedAt = completedAt;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollmentCompletedStatus" /> class.
        /// </summary>
        public BetaAcademyEnrollmentCompletedStatus()
        {
        }

    }
}