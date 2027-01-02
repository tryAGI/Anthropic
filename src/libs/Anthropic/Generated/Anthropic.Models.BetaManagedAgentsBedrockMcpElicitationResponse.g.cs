#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An answer to an MCP server's request.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMcpElicitationResponse : global::System.IEquatable<BetaManagedAgentsBedrockMcpElicitationResponse>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType? Type { get; }

        /// <summary>
        /// Send this in any of three cases: your application has completed the consent (see the parameters of `user.mcp_elicitation_response`), the person has already given the same consent at a different link, or the person needs a new link. The service then makes the tool call again with the same input, and writes no second `agent.mcp_tool_use` event. If the tool is by then removed or disabled, or the `mcp_servers` entry of that name has changed, the service does not make the call, and the tool call ends with an error result. If the first call already changed something, that change can happen twice. `accept` does not show that the consent succeeded: only the MCP server knows that, and it can ask again with a new `agent.mcp_elicitation`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept? Accept { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept? Accept { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Accept))]
#endif
        public bool IsAccept => Accept != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAccept(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept? value)
        {
            value = Accept;
            return IsAccept;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept PickAccept() => Accept is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Accept' but the value was {ToString()}.");

        /// <summary>
        /// The person said no. The tool call ends with an error result.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline? Decline { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline? Decline { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Decline))]
#endif
        public bool IsDecline => Decline != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDecline(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline? value)
        {
            value = Decline;
            return IsDecline;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline PickDecline() => Decline is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Decline' but the value was {ToString()}.");

        /// <summary>
        /// The person left without choosing. The tool call ends with an error result.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel? Cancel { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel? Cancel { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Cancel))]
#endif
        public bool IsCancel => Cancel != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCancel(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel? value)
        {
            value = Cancel;
            return IsCancel;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel PickCancel() => Cancel is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Cancel' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept value) => new BetaManagedAgentsBedrockMcpElicitationResponse((global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept?(BetaManagedAgentsBedrockMcpElicitationResponse @this) => @this.Accept;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept? value)
        {
            Accept = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMcpElicitationResponse FromAccept(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept? value) => new BetaManagedAgentsBedrockMcpElicitationResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline value) => new BetaManagedAgentsBedrockMcpElicitationResponse((global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline?(BetaManagedAgentsBedrockMcpElicitationResponse @this) => @this.Decline;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline? value)
        {
            Decline = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMcpElicitationResponse FromDecline(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline? value) => new BetaManagedAgentsBedrockMcpElicitationResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel value) => new BetaManagedAgentsBedrockMcpElicitationResponse((global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel?(BetaManagedAgentsBedrockMcpElicitationResponse @this) => @this.Cancel;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationResponse(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel? value)
        {
            Cancel = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMcpElicitationResponse FromCancel(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel? value) => new BetaManagedAgentsBedrockMcpElicitationResponse(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMcpElicitationResponse(
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationResponseDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept? accept,
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline? decline,
            global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel? cancel
            )
        {
            Type = type;

            Accept = accept;
            Decline = decline;
            Cancel = cancel;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Cancel as object ??
            Decline as object ??
            Accept as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Accept?.ToString() ??
            Decline?.ToString() ??
            Cancel?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAccept && !IsDecline && !IsCancel || !IsAccept && IsDecline && !IsCancel || !IsAccept && !IsDecline && IsCancel;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept, TResult>? accept = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline, TResult>? decline = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel, TResult>? cancel = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Accept is { } __value0 && accept != null)
            {
                return accept(__value0);
            }
            else if (Decline is { } __value1 && decline != null)
            {
                return decline(__value1);
            }
            else if (Cancel is { } __value2 && cancel != null)
            {
                return cancel(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept>? accept = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline>? decline = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel>? cancel = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Accept is { } __value0)
            {
                accept?.Invoke(__value0);
            }
            else if (Decline is { } __value1)
            {
                decline?.Invoke(__value1);
            }
            else if (Cancel is { } __value2)
            {
                cancel?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept>? accept = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline>? decline = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel>? cancel = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Accept is { } __value0)
            {
                accept?.Invoke(__value0);
            }
            else if (Decline is { } __value1)
            {
                decline?.Invoke(__value1);
            }
            else if (Cancel is { } __value2)
            {
                cancel?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Accept,
                typeof(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept),
                Decline,
                typeof(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline),
                Cancel,
                typeof(global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel),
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
        public bool Equals(BetaManagedAgentsBedrockMcpElicitationResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationAccept?>.Default.Equals(Accept, other.Accept) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationDecline?>.Default.Equals(Decline, other.Decline) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMcpElicitationCancel?>.Default.Equals(Cancel, other.Cancel)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMcpElicitationResponse obj1, BetaManagedAgentsBedrockMcpElicitationResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMcpElicitationResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMcpElicitationResponse obj1, BetaManagedAgentsBedrockMcpElicitationResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMcpElicitationResponse o && Equals(o);
        }
    }
}
