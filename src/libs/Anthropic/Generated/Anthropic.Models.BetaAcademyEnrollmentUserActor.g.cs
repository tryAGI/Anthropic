
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The member whose enrollment this is.
    /// </summary>
    public sealed partial class BetaAcademyEnrollmentUserActor
    {
        /// <summary>
        /// The member's email address; null if they have no verified one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_address")]
        public string? EmailAddress { get; set; }

        /// <summary>
        /// Default Value: user_actor
        /// </summary>
        /// <default>"user_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user_actor";

        /// <summary>
        /// Tagged ID of the user (`user_` prefix).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollmentUserActor" /> class.
        /// </summary>
        /// <param name="userId">
        /// Tagged ID of the user (`user_` prefix).
        /// </param>
        /// <param name="emailAddress">
        /// The member's email address; null if they have no verified one.
        /// </param>
        /// <param name="type">
        /// Default Value: user_actor
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAcademyEnrollmentUserActor(
            string userId,
            string? emailAddress,
            string type = "user_actor")
        {
            this.EmailAddress = emailAddress;
            this.Type = type;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAcademyEnrollmentUserActor" /> class.
        /// </summary>
        public BetaAcademyEnrollmentUserActor()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaAcademyEnrollmentUserActor"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaAcademyEnrollmentUserActor FromUserId(string userId)
        {
            return new BetaAcademyEnrollmentUserActor
            {
                UserId = userId,
            };
        }

    }
}