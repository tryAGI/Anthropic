
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A member of the organization, by identity only: their user ID, name and<br/>
    /// email address.
    /// </summary>
    public sealed partial class BetaMemberActorSchema
    {
        /// <summary>
        /// The member's email address; null if the account was deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_address")]
        public string? EmailAddress { get; set; }

        /// <summary>
        /// The member's full name; null if not set or the account was deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Actor type. Always `user_actor`.<br/>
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
        /// Initializes a new instance of the <see cref="BetaMemberActorSchema" /> class.
        /// </summary>
        /// <param name="userId">
        /// Tagged ID of the user (`user_` prefix).
        /// </param>
        /// <param name="emailAddress">
        /// The member's email address; null if the account was deleted.
        /// </param>
        /// <param name="name">
        /// The member's full name; null if not set or the account was deleted.
        /// </param>
        /// <param name="type">
        /// Actor type. Always `user_actor`.<br/>
        /// Default Value: user_actor
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaMemberActorSchema(
            string userId,
            string? emailAddress,
            string? name,
            string type = "user_actor")
        {
            this.EmailAddress = emailAddress;
            this.Name = name;
            this.Type = type;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMemberActorSchema" /> class.
        /// </summary>
        public BetaMemberActorSchema()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaMemberActorSchema"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaMemberActorSchema FromUserId(string userId)
        {
            return new BetaMemberActorSchema
            {
                UserId = userId,
            };
        }

    }
}