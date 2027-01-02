
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The root user of an AWS account.
    /// </summary>
    public sealed partial class BetaManagedAgentsRootUserActor
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"root_user_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "root_user_actor";

        /// <summary>
        /// The root user's ARN.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsRootUserActor" /> class.
        /// </summary>
        /// <param name="arn">
        /// The root user's ARN.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsRootUserActor(
            string arn,
            string type = "root_user_actor")
        {
            this.Type = type;
            this.Arn = arn ?? throw new global::System.ArgumentNullException(nameof(arn));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsRootUserActor" /> class.
        /// </summary>
        public BetaManagedAgentsRootUserActor()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaManagedAgentsRootUserActor"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaManagedAgentsRootUserActor FromArn(string arn)
        {
            return new BetaManagedAgentsRootUserActor
            {
                Arn = arn,
            };
        }

    }
}