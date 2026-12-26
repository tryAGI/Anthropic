#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Whether the agent can keep working and respond to messages while its tool calls run. Open union: clients must tolerate unknown variants.
    /// </summary>
    public readonly partial struct BetaManagedAgentsSessionAsyncTools : global::System.IEquatable<BetaManagedAgentsSessionAsyncTools>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsDiscriminatorType? Type { get; }

        /// <summary>
        /// The agent can keep working while its tool calls run.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled? Enabled { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled? Enabled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Enabled))]
#endif
        public bool IsEnabled => Enabled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnabled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled? value)
        {
            value = Enabled;
            return IsEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled PickEnabled() => Enabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enabled' but the value was {ToString()}.");

        /// <summary>
        /// The agent waits for the results of its tool calls before resuming work.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled? Disabled { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled? Disabled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Disabled))]
#endif
        public bool IsDisabled => Disabled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDisabled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled? value)
        {
            value = Disabled;
            return IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled PickDisabled() => Disabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Disabled' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionAsyncTools(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled value) => new BetaManagedAgentsSessionAsyncTools((global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled?(BetaManagedAgentsSessionAsyncTools @this) => @this.Enabled;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionAsyncTools(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled? value)
        {
            Enabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionAsyncTools FromEnabled(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled? value) => new BetaManagedAgentsSessionAsyncTools(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionAsyncTools(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled value) => new BetaManagedAgentsSessionAsyncTools((global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled?(BetaManagedAgentsSessionAsyncTools @this) => @this.Disabled;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionAsyncTools(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled? value)
        {
            Disabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionAsyncTools FromDisabled(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled? value) => new BetaManagedAgentsSessionAsyncTools(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionAsyncTools(
            global::Anthropic.BetaManagedAgentsSessionAsyncToolsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled? enabled,
            global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled? disabled
            )
        {
            Type = type;

            Enabled = enabled;
            Disabled = disabled;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Disabled as object ??
            Enabled as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Enabled?.ToString() ??
            Disabled?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEnabled && !IsDisabled || !IsEnabled && IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled, TResult>? enabled = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled, TResult>? disabled = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enabled is { } __value0 && enabled != null)
            {
                return enabled(__value0);
            }
            else if (Disabled is { } __value1 && disabled != null)
            {
                return disabled(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled>? enabled = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled>? disabled = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enabled is { } __value0)
            {
                enabled?.Invoke(__value0);
            }
            else if (Disabled is { } __value1)
            {
                disabled?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled>? enabled = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled>? disabled = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enabled is { } __value0)
            {
                enabled?.Invoke(__value0);
            }
            else if (Disabled is { } __value1)
            {
                disabled?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Enabled,
                typeof(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled),
                Disabled,
                typeof(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled),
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
        public bool Equals(BetaManagedAgentsSessionAsyncTools other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabled?>.Default.Equals(Enabled, other.Enabled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabled?>.Default.Equals(Disabled, other.Disabled)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsSessionAsyncTools obj1, BetaManagedAgentsSessionAsyncTools obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsSessionAsyncTools>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsSessionAsyncTools obj1, BetaManagedAgentsSessionAsyncTools obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsSessionAsyncTools o && Equals(o);
        }
    }
}
