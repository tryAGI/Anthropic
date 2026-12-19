
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An IAM user.
    /// </summary>
    public sealed partial class BetaManagedAgentsIamUserActor
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"iam_user_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "iam_user_actor";

        /// <summary>
        /// The IAM user's unique ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("iam_user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IamUserId { get; set; }

        /// <summary>
        /// The IAM user's ARN at the time of the request. Renaming the user changes its ARN and not its ID.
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
        /// Initializes a new instance of the <see cref="BetaManagedAgentsIamUserActor" /> class.
        /// </summary>
        /// <param name="iamUserId">
        /// The IAM user's unique ID.
        /// </param>
        /// <param name="arn">
        /// The IAM user's ARN at the time of the request. Renaming the user changes its ARN and not its ID.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsIamUserActor(
            string iamUserId,
            string arn,
            string type = "iam_user_actor")
        {
            this.Type = type;
            this.IamUserId = iamUserId ?? throw new global::System.ArgumentNullException(nameof(iamUserId));
            this.Arn = arn ?? throw new global::System.ArgumentNullException(nameof(arn));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsIamUserActor" /> class.
        /// </summary>
        public BetaManagedAgentsIamUserActor()
        {
        }

    }
}