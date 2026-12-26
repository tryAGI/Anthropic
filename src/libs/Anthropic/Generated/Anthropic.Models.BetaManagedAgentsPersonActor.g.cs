
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A person who signed in through an identity provider.
    /// </summary>
    public sealed partial class BetaManagedAgentsPersonActor
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"person_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "person_actor";

        /// <summary>
        /// The person's identity provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Issuer { get; set; }

        /// <summary>
        /// The person's subject at that identity provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Subject { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsPersonActor" /> class.
        /// </summary>
        /// <param name="issuer">
        /// The person's identity provider.
        /// </param>
        /// <param name="subject">
        /// The person's subject at that identity provider.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsPersonActor(
            string issuer,
            string subject,
            string type = "person_actor")
        {
            this.Type = type;
            this.Issuer = issuer ?? throw new global::System.ArgumentNullException(nameof(issuer));
            this.Subject = subject ?? throw new global::System.ArgumentNullException(nameof(subject));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsPersonActor" /> class.
        /// </summary>
        public BetaManagedAgentsPersonActor()
        {
        }

    }
}