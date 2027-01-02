
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Confirmation of resource deletion.<br/>
    /// Example: {"type":"session_resource_deleted","session_resource_id":"sesrsc_011CZkZBJq5dWxk9fVLNcPht","id":"sesrsc_011CZkZBJq5dWxk9fVLNcPht"}
    /// </summary>
    public sealed partial class BetaManagedAgentsDeleteSessionResource
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"session_resource_deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "session_resource_deleted";

        /// <summary>
        /// ID of the deleted session resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_resource_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SessionResourceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsDeleteSessionResource" /> class.
        /// </summary>
        /// <param name="sessionResourceId">
        /// ID of the deleted session resource.
        /// </param>
        /// <param name="id"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsDeleteSessionResource(
            string sessionResourceId,
            string id,
            string type = "session_resource_deleted")
        {
            this.Type = type;
            this.SessionResourceId = sessionResourceId ?? throw new global::System.ArgumentNullException(nameof(sessionResourceId));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsDeleteSessionResource" /> class.
        /// </summary>
        public BetaManagedAgentsDeleteSessionResource()
        {
        }

    }
}