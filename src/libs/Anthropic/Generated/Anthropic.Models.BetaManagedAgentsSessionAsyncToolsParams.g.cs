#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Whether the agent can keep working and respond to messages while its tool calls run.
    /// </summary>
    public readonly partial struct BetaManagedAgentsSessionAsyncToolsParams : global::System.IEquatable<BetaManagedAgentsSessionAsyncToolsParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// The agent can keep working while its tool calls run.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams? Enabled { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams? Enabled { get; }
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
            out global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams? value)
        {
            value = Enabled;
            return IsEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams PickEnabled() => Enabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enabled' but the value was {ToString()}.");

        /// <summary>
        /// The agent waits for the results of its tool calls before resuming work.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams? Disabled { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams? Disabled { get; }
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
            out global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams? value)
        {
            value = Disabled;
            return IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams PickDisabled() => Disabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Disabled' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionAsyncToolsParams(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams value) => new BetaManagedAgentsSessionAsyncToolsParams((global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams?(BetaManagedAgentsSessionAsyncToolsParams @this) => @this.Enabled;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionAsyncToolsParams(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams? value)
        {
            Enabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionAsyncToolsParams FromEnabled(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams? value) => new BetaManagedAgentsSessionAsyncToolsParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionAsyncToolsParams(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams value) => new BetaManagedAgentsSessionAsyncToolsParams((global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams?(BetaManagedAgentsSessionAsyncToolsParams @this) => @this.Disabled;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionAsyncToolsParams(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams? value)
        {
            Disabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionAsyncToolsParams FromDisabled(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams? value) => new BetaManagedAgentsSessionAsyncToolsParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionAsyncToolsParams(
            global::Anthropic.BetaManagedAgentsSessionAsyncToolsParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams? enabled,
            global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams? disabled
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
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams, TResult>? enabled = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams, TResult>? disabled = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams>? enabled = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams>? disabled = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams>? enabled = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams>? disabled = null,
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
                typeof(global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams),
                Disabled,
                typeof(global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams),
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
        public bool Equals(BetaManagedAgentsSessionAsyncToolsParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionAsyncToolsEnabledParams?>.Default.Equals(Enabled, other.Enabled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionAsyncToolsDisabledParams?>.Default.Equals(Disabled, other.Disabled)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsSessionAsyncToolsParams obj1, BetaManagedAgentsSessionAsyncToolsParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsSessionAsyncToolsParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsSessionAsyncToolsParams obj1, BetaManagedAgentsSessionAsyncToolsParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsSessionAsyncToolsParams o && Equals(o);
        }
    }
}
