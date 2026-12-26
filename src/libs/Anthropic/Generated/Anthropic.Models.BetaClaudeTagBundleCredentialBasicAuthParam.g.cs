
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Send a username and password by HTTP Basic authentication.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialBasicAuthParam
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"basic"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "basic";

        /// <summary>
        /// The username, 1 to 512 bytes. Never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("username")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Username { get; set; }

        /// <summary>
        /// The password, up to 8,192 bytes. It can be empty. Never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("password")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Password { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBasicAuthParam" /> class.
        /// </summary>
        /// <param name="username">
        /// The username, 1 to 512 bytes. Never returned.
        /// </param>
        /// <param name="password">
        /// The password, up to 8,192 bytes. It can be empty. Never returned.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialBasicAuthParam(
            string username,
            string password,
            string type = "basic")
        {
            this.Type = type;
            this.Username = username ?? throw new global::System.ArgumentNullException(nameof(username));
            this.Password = password ?? throw new global::System.ArgumentNullException(nameof(password));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialBasicAuthParam" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialBasicAuthParam()
        {
        }

    }
}