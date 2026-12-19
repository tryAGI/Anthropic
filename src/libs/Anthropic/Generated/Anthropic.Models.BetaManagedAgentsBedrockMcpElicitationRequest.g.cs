#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A request from an MCP server to the person who created the session.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMcpElicitationRequest : global::System.IEquatable<BetaManagedAgentsBedrockMcpElicitationRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorType? Type { get; }

        /// <summary>
        /// A link that the MCP server asks the person to open. The MCP server writes both the link and the message, and the service checks the form of the link and its host, not the page that it leads to. Every AWS account shares that host, so the host does not show who made the link or where it leads. Treat the link and the message as untrusted content from the MCP server. Show the person the whole link and which MCP server asks (`mcp_server_name` on the `agent.mcp_elicitation` event). Do not fetch or open the link until the person chooses to. Open it in a browser view that neither your application nor a model can read.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest? Url { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest? Url { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Url))]
#endif
        public bool IsUrl => Url != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUrl(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest? value)
        {
            value = Url;
            return IsUrl;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest PickUrl() => Url is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Url' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMcpElicitationRequest(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest value) => new BetaManagedAgentsBedrockMcpElicitationRequest((global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest?(BetaManagedAgentsBedrockMcpElicitationRequest @this) => @this.Url;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationRequest(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest? value)
        {
            Url = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMcpElicitationRequest FromUrl(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest? value) => new BetaManagedAgentsBedrockMcpElicitationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationRequest(
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationRequestDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest? url
            )
        {
            Type = type;

            Url = url;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Url as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Url?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUrl;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest, TResult>? url = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Url is { } __value0 && url != null)
            {
                return url(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest>? url = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Url is { } __value0)
            {
                url?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest>? url = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Url is { } __value0)
            {
                url?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Url,
                typeof(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(BetaManagedAgentsBedrockMcpElicitationRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationUrlRequest?>.Default.Equals(Url, other.Url)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMcpElicitationRequest obj1, BetaManagedAgentsBedrockMcpElicitationRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMcpElicitationRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMcpElicitationRequest obj1, BetaManagedAgentsBedrockMcpElicitationRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMcpElicitationRequest o && Equals(o);
        }
    }
}
