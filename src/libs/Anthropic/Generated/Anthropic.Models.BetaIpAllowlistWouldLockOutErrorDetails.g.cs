
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The list is enforced, and the new list leaves out the address the request came from.
    /// </summary>
    public sealed partial class BetaIpAllowlistWouldLockOutErrorDetails
    {
        /// <summary>
        /// The address the request came from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_ip")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CurrentIp { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_would_lock_out"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_would_lock_out";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistWouldLockOutErrorDetails" /> class.
        /// </summary>
        /// <param name="currentIp">
        /// The address the request came from.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistWouldLockOutErrorDetails(
            string currentIp,
            string errorCode = "ip_allowlist_would_lock_out")
        {
            this.CurrentIp = currentIp ?? throw new global::System.ArgumentNullException(nameof(currentIp));
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistWouldLockOutErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistWouldLockOutErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaIpAllowlistWouldLockOutErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaIpAllowlistWouldLockOutErrorDetails FromCurrentIp(string currentIp)
        {
            return new BetaIpAllowlistWouldLockOutErrorDetails
            {
                CurrentIp = currentIp,
            };
        }

    }
}