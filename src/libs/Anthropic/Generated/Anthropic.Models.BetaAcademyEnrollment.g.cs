
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One member's record in one Claude Academy course.
    /// </summary>
    public sealed partial class BetaAcademyEnrollment
    {
        /// <summary>
        /// The member whose enrollment this is. Check `type` before reading the other fields, because other types can be added.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaAcademyEnrollmentUserActor Actor { get; set; }

        /// <summary>
        /// RFC 3339 timestamp of when the member's badge for the course was issued; null while the member has no badge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("badge_issued_at")]
        public global::System.DateTime? BadgeIssuedAt { get; set; }

        /// <summary>
        /// ID of the course (`acco_` prefix).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("course_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CourseId { get; set; }

        /// <summary>
        /// The course's current title, in English; null when the course is no longer offered to the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("course_title")]
        public string? CourseTitle { get; set; }

        /// <summary>
        /// RFC 3339 timestamp of when the member first enrolled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Tagged ID of the enrollment (`acen_` prefix).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// How far the member got. Treat a `type` that you do not recognize as not completed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaAcademyEnrollmentStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaAcademyEnrollmentStatus Status { get; set; }

        /// <summary>
        /// Default Value: academy_enrollment
        /// </summary>
        /// <default>"academy_enrollment"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "academy_enrollment";

        /// <summary>
        /// RFC 3339 timestamp of the latest of: when Claude Academy recorded the enrollment, the last change to `status` or `badge_issued_at`, and when the member moved the enrollment to this organization.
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
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollment" /> class.
        /// </summary>
        /// <param name="actor">
        /// The member whose enrollment this is. Check `type` before reading the other fields, because other types can be added.
        /// </param>
        /// <param name="courseId">
        /// ID of the course (`acco_` prefix).
        /// </param>
        /// <param name="createdAt">
        /// RFC 3339 timestamp of when the member first enrolled.
        /// </param>
        /// <param name="id">
        /// Tagged ID of the enrollment (`acen_` prefix).
        /// </param>
        /// <param name="status">
        /// How far the member got. Treat a `type` that you do not recognize as not completed.
        /// </param>
        /// <param name="updatedAt">
        /// RFC 3339 timestamp of the latest of: when Claude Academy recorded the enrollment, the last change to `status` or `badge_issued_at`, and when the member moved the enrollment to this organization.
        /// </param>
        /// <param name="badgeIssuedAt">
        /// RFC 3339 timestamp of when the member's badge for the course was issued; null while the member has no badge.
        /// </param>
        /// <param name="courseTitle">
        /// The course's current title, in English; null when the course is no longer offered to the organization.
        /// </param>
        /// <param name="type">
        /// Default Value: academy_enrollment
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAcademyEnrollment(
            global::Anthropic.BetaAcademyEnrollmentUserActor actor,
            string courseId,
            global::System.DateTime createdAt,
            string id,
            global::Anthropic.BetaAcademyEnrollmentStatus status,
            global::System.DateTime updatedAt,
            global::System.DateTime? badgeIssuedAt,
            string? courseTitle,
            string type = "academy_enrollment")
        {
            this.Actor = actor ?? throw new global::System.ArgumentNullException(nameof(actor));
            this.BadgeIssuedAt = badgeIssuedAt;
            this.CourseId = courseId ?? throw new global::System.ArgumentNullException(nameof(courseId));
            this.CourseTitle = courseTitle;
            this.CreatedAt = createdAt;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Status = status;
            this.Type = type;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollment" /> class.
        /// </summary>
        public BetaAcademyEnrollment()
        {
        }

    }
}