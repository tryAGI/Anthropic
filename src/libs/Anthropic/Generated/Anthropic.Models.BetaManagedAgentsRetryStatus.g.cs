#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// What the client should do next in response to this error.
    /// </summary>
    public readonly partial struct BetaManagedAgentsRetryStatus : global::System.IEquatable<BetaManagedAgentsRetryStatus>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRetryStatusDiscriminatorType? Type { get; }

        /// <summary>
        /// The server is retrying automatically. Client should wait; the same error type may fire again as retrying, then once as exhausted when the retry budget runs out.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRetryStatusRetrying? Retrying { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRetryStatusRetrying? Retrying { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Retrying))]
#endif
        public bool IsRetrying => Retrying != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRetrying(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRetryStatusRetrying? value)
        {
            value = Retrying;
            return IsRetrying;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRetryStatusRetrying PickRetrying() => Retrying is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Retrying' but the value was {ToString()}.");

        /// <summary>
        /// This turn is dead and the session returns to idle. Client may send a new prompt. User messages that the agent has not yet read stay queued for a later turn. If the session has `async_tools` enabled, it can stay `running` with no time limit. The client can send a new prompt before it goes idle, which can end open tool calls. It can also go idle with `requires_action` if a tool call still waits on the client.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRetryStatusExhausted? Exhausted { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRetryStatusExhausted? Exhausted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Exhausted))]
#endif
        public bool IsExhausted => Exhausted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExhausted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRetryStatusExhausted? value)
        {
            value = Exhausted;
            return IsExhausted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRetryStatusExhausted PickExhausted() => Exhausted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Exhausted' but the value was {ToString()}.");

        /// <summary>
        /// The session encountered a terminal error and will transition to `terminated` state.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRetryStatusTerminal? Terminal { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRetryStatusTerminal? Terminal { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Terminal))]
#endif
        public bool IsTerminal => Terminal != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTerminal(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRetryStatusTerminal? value)
        {
            value = Terminal;
            return IsTerminal;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRetryStatusTerminal PickTerminal() => Terminal is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Terminal' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsRetryStatus(global::Anthropic.BetaManagedAgentsRetryStatusRetrying value) => new BetaManagedAgentsRetryStatus((global::Anthropic.BetaManagedAgentsRetryStatusRetrying?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRetryStatusRetrying?(BetaManagedAgentsRetryStatus @this) => @this.Retrying;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsRetryStatus(global::Anthropic.BetaManagedAgentsRetryStatusRetrying? value)
        {
            Retrying = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsRetryStatus FromRetrying(global::Anthropic.BetaManagedAgentsRetryStatusRetrying? value) => new BetaManagedAgentsRetryStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsRetryStatus(global::Anthropic.BetaManagedAgentsRetryStatusExhausted value) => new BetaManagedAgentsRetryStatus((global::Anthropic.BetaManagedAgentsRetryStatusExhausted?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRetryStatusExhausted?(BetaManagedAgentsRetryStatus @this) => @this.Exhausted;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsRetryStatus(global::Anthropic.BetaManagedAgentsRetryStatusExhausted? value)
        {
            Exhausted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsRetryStatus FromExhausted(global::Anthropic.BetaManagedAgentsRetryStatusExhausted? value) => new BetaManagedAgentsRetryStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsRetryStatus(global::Anthropic.BetaManagedAgentsRetryStatusTerminal value) => new BetaManagedAgentsRetryStatus((global::Anthropic.BetaManagedAgentsRetryStatusTerminal?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRetryStatusTerminal?(BetaManagedAgentsRetryStatus @this) => @this.Terminal;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsRetryStatus(global::Anthropic.BetaManagedAgentsRetryStatusTerminal? value)
        {
            Terminal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsRetryStatus FromTerminal(global::Anthropic.BetaManagedAgentsRetryStatusTerminal? value) => new BetaManagedAgentsRetryStatus(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsRetryStatus(
            global::Anthropic.BetaManagedAgentsRetryStatusDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsRetryStatusRetrying? retrying,
            global::Anthropic.BetaManagedAgentsRetryStatusExhausted? exhausted,
            global::Anthropic.BetaManagedAgentsRetryStatusTerminal? terminal
            )
        {
            Type = type;

            Retrying = retrying;
            Exhausted = exhausted;
            Terminal = terminal;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Terminal as object ??
            Exhausted as object ??
            Retrying as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Retrying?.ToString() ??
            Exhausted?.ToString() ??
            Terminal?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsRetrying && !IsExhausted && !IsTerminal || !IsRetrying && IsExhausted && !IsTerminal || !IsRetrying && !IsExhausted && IsTerminal;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsRetryStatusRetrying, TResult>? retrying = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRetryStatusExhausted, TResult>? exhausted = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRetryStatusTerminal, TResult>? terminal = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Retrying is { } __value0 && retrying != null)
            {
                return retrying(__value0);
            }
            else if (Exhausted is { } __value1 && exhausted != null)
            {
                return exhausted(__value1);
            }
            else if (Terminal is { } __value2 && terminal != null)
            {
                return terminal(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsRetryStatusRetrying>? retrying = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRetryStatusExhausted>? exhausted = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRetryStatusTerminal>? terminal = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Retrying is { } __value0)
            {
                retrying?.Invoke(__value0);
            }
            else if (Exhausted is { } __value1)
            {
                exhausted?.Invoke(__value1);
            }
            else if (Terminal is { } __value2)
            {
                terminal?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsRetryStatusRetrying>? retrying = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRetryStatusExhausted>? exhausted = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRetryStatusTerminal>? terminal = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Retrying is { } __value0)
            {
                retrying?.Invoke(__value0);
            }
            else if (Exhausted is { } __value1)
            {
                exhausted?.Invoke(__value1);
            }
            else if (Terminal is { } __value2)
            {
                terminal?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Retrying,
                typeof(global::Anthropic.BetaManagedAgentsRetryStatusRetrying),
                Exhausted,
                typeof(global::Anthropic.BetaManagedAgentsRetryStatusExhausted),
                Terminal,
                typeof(global::Anthropic.BetaManagedAgentsRetryStatusTerminal),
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
        public bool Equals(BetaManagedAgentsRetryStatus other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRetryStatusRetrying?>.Default.Equals(Retrying, other.Retrying) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRetryStatusExhausted?>.Default.Equals(Exhausted, other.Exhausted) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRetryStatusTerminal?>.Default.Equals(Terminal, other.Terminal)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsRetryStatus obj1, BetaManagedAgentsRetryStatus obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsRetryStatus>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsRetryStatus obj1, BetaManagedAgentsRetryStatus obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsRetryStatus o && Equals(o);
        }
    }
}
