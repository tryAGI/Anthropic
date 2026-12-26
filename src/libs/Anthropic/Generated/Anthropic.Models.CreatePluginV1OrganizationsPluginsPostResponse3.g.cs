
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePluginV1OrganizationsPluginsPostResponse3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.CreatePluginV1OrganizationsPluginsPostResponseError3 Error { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Default Value: error
        /// </summary>
        /// <default>"error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "error";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePluginV1OrganizationsPluginsPostResponse3" /> class.
        /// </summary>
        /// <param name="error"></param>
        /// <param name="requestId"></param>
        /// <param name="type">
        /// Default Value: error
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePluginV1OrganizationsPluginsPostResponse3(
            global::Anthropic.CreatePluginV1OrganizationsPluginsPostResponseError3 error,
            string? requestId,
            string type = "error")
        {
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.RequestId = requestId;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePluginV1OrganizationsPluginsPostResponse3" /> class.
        /// </summary>
        public CreatePluginV1OrganizationsPluginsPostResponse3()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreatePluginV1OrganizationsPluginsPostResponse3"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreatePluginV1OrganizationsPluginsPostResponse3 FromError(global::Anthropic.CreatePluginV1OrganizationsPluginsPostResponseError3 error)
        {
            return new CreatePluginV1OrganizationsPluginsPostResponse3
            {
                Error = error,
            };
        }

    }
}