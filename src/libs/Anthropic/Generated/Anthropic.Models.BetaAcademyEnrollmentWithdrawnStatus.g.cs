
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The member has withdrawn from the course.
    /// </summary>
    public sealed partial class BetaAcademyEnrollmentWithdrawnStatus
    {
        /// <summary>
        /// Default Value: withdrawn
        /// </summary>
        /// <default>"withdrawn"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "withdrawn";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollmentWithdrawnStatus" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: withdrawn
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAcademyEnrollmentWithdrawnStatus(
            string type = "withdrawn")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollmentWithdrawnStatus" /> class.
        /// </summary>
        public BetaAcademyEnrollmentWithdrawnStatus()
        {
        }

    }
}