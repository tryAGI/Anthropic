
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Another Bundle Domain of the Bundle has the same `match` and `action`.
    /// </summary>
    public sealed partial class BetaDomainAlreadyExistsErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"domain_already_exists"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "domain_already_exists";

        /// <summary>
        /// That Bundle Domain's identifier, starting with `apr_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DomainId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDomainAlreadyExistsErrorDetails" /> class.
        /// </summary>
        /// <param name="domainId">
        /// That Bundle Domain's identifier, starting with `apr_`.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaDomainAlreadyExistsErrorDetails(
            string domainId,
            string errorCode = "domain_already_exists")
        {
            this.ErrorCode = errorCode;
            this.DomainId = domainId ?? throw new global::System.ArgumentNullException(nameof(domainId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDomainAlreadyExistsErrorDetails" /> class.
        /// </summary>
        public BetaDomainAlreadyExistsErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaDomainAlreadyExistsErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaDomainAlreadyExistsErrorDetails FromDomainId(string domainId)
        {
            return new BetaDomainAlreadyExistsErrorDetails
            {
                DomainId = domainId,
            };
        }

    }
}