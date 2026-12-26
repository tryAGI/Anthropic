
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The requests to cover.
    /// </summary>
    public sealed partial class BetaClaudeTagBundleDomainMatchParam
    {
        /// <summary>
        /// The hosts. An entry is a hostname, or `*.` followed by a domain. `*.example.com` does not cover `example.com` itself. To allow every host, send `["*"]`. You cannot use `*` in a block or with other hosts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Hosts { get; set; }

        /// <summary>
        /// The port numbers. Defaults to `[443]` for an allow, and to null, which covers every port, for a block. It cannot be null for an allow.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ports")]
        public global::System.Collections.Generic.IList<int>? Ports { get; set; }

        /// <summary>
        /// The HTTP methods. Null covers every method, including `POST` and `DELETE`. Defaults to `GET`, `HEAD`, and `OPTIONS` for an allow and to every method for a block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("methods")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleDomainMethod>? Methods { get; set; }

        /// <summary>
        /// RE2 regular expressions for the paths. A pattern can match anywhere in the path. Null, the default, covers every path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path_patterns")]
        public global::System.Collections.Generic.IList<string>? PathPatterns { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainMatchParam" /> class.
        /// </summary>
        /// <param name="hosts">
        /// The hosts. An entry is a hostname, or `*.` followed by a domain. `*.example.com` does not cover `example.com` itself. To allow every host, send `["*"]`. You cannot use `*` in a block or with other hosts.
        /// </param>
        /// <param name="ports">
        /// The port numbers. Defaults to `[443]` for an allow, and to null, which covers every port, for a block. It cannot be null for an allow.
        /// </param>
        /// <param name="methods">
        /// The HTTP methods. Null covers every method, including `POST` and `DELETE`. Defaults to `GET`, `HEAD`, and `OPTIONS` for an allow and to every method for a block.
        /// </param>
        /// <param name="pathPatterns">
        /// RE2 regular expressions for the paths. A pattern can match anywhere in the path. Null, the default, covers every path.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleDomainMatchParam(
            global::System.Collections.Generic.IList<string> hosts,
            global::System.Collections.Generic.IList<int>? ports,
            global::System.Collections.Generic.IList<global::Anthropic.BetaClaudeTagBundleDomainMethod>? methods,
            global::System.Collections.Generic.IList<string>? pathPatterns)
        {
            this.Hosts = hosts ?? throw new global::System.ArgumentNullException(nameof(hosts));
            this.Ports = ports;
            this.Methods = methods;
            this.PathPatterns = pathPatterns;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleDomainMatchParam" /> class.
        /// </summary>
        public BetaClaudeTagBundleDomainMatchParam()
        {
        }

    }
}