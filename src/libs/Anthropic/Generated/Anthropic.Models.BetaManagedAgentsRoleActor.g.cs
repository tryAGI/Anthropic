
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An IAM role.
    /// </summary>
    public sealed partial class BetaManagedAgentsRoleActor
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"role_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "role_actor";

        /// <summary>
        /// The IAM role's unique ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RoleId { get; set; }

        /// <summary>
        /// The IAM role's ARN.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Arn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsRoleActor" /> class.
        /// </summary>
        /// <param name="roleId">
        /// The IAM role's unique ID.
        /// </param>
        /// <param name="arn">
        /// The IAM role's ARN.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsRoleActor(
            string roleId,
            string arn,
            string type = "role_actor")
        {
            this.Type = type;
            this.RoleId = roleId ?? throw new global::System.ArgumentNullException(nameof(roleId));
            this.Arn = arn ?? throw new global::System.ArgumentNullException(nameof(arn));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsRoleActor" /> class.
        /// </summary>
        public BetaManagedAgentsRoleActor()
        {
        }

    }
}