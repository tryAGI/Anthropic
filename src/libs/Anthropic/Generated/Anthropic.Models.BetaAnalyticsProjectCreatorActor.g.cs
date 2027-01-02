
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The user who created the project, identified by user ID and email<br/>
    /// address.
    /// </summary>
    public sealed partial class BetaAnalyticsProjectCreatorActor
    {
        /// <summary>
        /// Email address of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_address")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EmailAddress { get; set; }

        /// <summary>
        /// Actor type. Always `user_actor`.<br/>
        /// Default Value: user_actor
        /// </summary>
        /// <default>"user_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user_actor";

        /// <summary>
        /// Tagged user identifier (e.g. `user_...`)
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
        /// Initializes a new instance of the <see cref="BetaAnalyticsProjectCreatorActor" /> class.
        /// </summary>
        /// <param name="emailAddress">
        /// Email address of the user
        /// </param>
        /// <param name="userId">
        /// Tagged user identifier (e.g. `user_...`)
        /// </param>
        /// <param name="type">
        /// Actor type. Always `user_actor`.<br/>
        /// Default Value: user_actor
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAnalyticsProjectCreatorActor(
            string emailAddress,
            string userId,
            string type = "user_actor")
        {
            this.EmailAddress = emailAddress ?? throw new global::System.ArgumentNullException(nameof(emailAddress));
            this.Type = type;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAnalyticsProjectCreatorActor" /> class.
        /// </summary>
        public BetaAnalyticsProjectCreatorActor()
        {
        }

    }
}