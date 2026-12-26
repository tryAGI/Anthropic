
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The member has enrolled.
    /// </summary>
    public sealed partial class AcademyEnrollmentEnrolledStatus
    {
        /// <summary>
        /// Default Value: enrolled
        /// </summary>
        /// <default>"enrolled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "enrolled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AcademyEnrollmentEnrolledStatus" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: enrolled
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AcademyEnrollmentEnrolledStatus(
            string type = "enrolled")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AcademyEnrollmentEnrolledStatus" /> class.
        /// </summary>
        public AcademyEnrollmentEnrolledStatus()
        {
        }

    }
}