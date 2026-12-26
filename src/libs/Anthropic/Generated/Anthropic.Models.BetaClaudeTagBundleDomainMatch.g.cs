
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The requests that a Bundle Domain covers: those that fit every field.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleDomainMatch
    {
        /// <summary>
        /// The hosts. An entry is a hostname, or `*.` followed by a domain, which covers the hosts under that domain and not the domain itself. `["*"]` covers every host. Never empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Hosts { get; set; }

        /// <summary>
        /// The ports. Null for every port.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ports")]
        public global::System.Collections.Generic.IList<int>? Ports { get; set; }

        /// <summary>
        /// The HTTP methods. Null for every method.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("methods")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleDomainMethod>? Methods { get; set; }

        /// <summary>
        /// RE2 regular expressions for the paths. Null for every path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path_patterns")]
        public global::System.Collections.Generic.IList<string>? PathPatterns { get; set; }

        /// <summary>
        /// A CEL expression that the requests also fit. Null when there is none. This API cannot set it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("condition")]
        public string? Condition { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainMatch" /> class.
        /// </summary>
        /// <param name="hosts">
        /// The hosts. An entry is a hostname, or `*.` followed by a domain, which covers the hosts under that domain and not the domain itself. `["*"]` covers every host. Never empty.
        /// </param>
        /// <param name="ports">
        /// The ports. Null for every port.
        /// </param>
        /// <param name="methods">
        /// The HTTP methods. Null for every method.
        /// </param>
        /// <param name="pathPatterns">
        /// RE2 regular expressions for the paths. Null for every path.
        /// </param>
        /// <param name="condition">
        /// A CEL expression that the requests also fit. Null when there is none. This API cannot set it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleDomainMatch(
            global::System.Collections.Generic.IList<string> hosts,
            global::System.Collections.Generic.IList<int>? ports,
            global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleDomainMethod>? methods,
            global::System.Collections.Generic.IList<string>? pathPatterns,
            string? condition)
        {
            this.Hosts = hosts ?? throw new global::System.ArgumentNullException(nameof(hosts));
            this.Ports = ports;
            this.Methods = methods;
            this.PathPatterns = pathPatterns;
            this.Condition = condition;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainMatch" /> class.
        /// </summary>
        public BetaClaudeTagBundleDomainMatch()
        {
        }

    }
}