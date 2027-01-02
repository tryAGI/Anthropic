#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The state to set on a telemetry destination, by `type` alone.<br/>
    /// A caller can't set the `reason` of a disabled state. Only the API sets it.
    /// </summary>
    public readonly partial struct TelemetryDestinationStateParams : global::System.IEquatable<TelemetryDestinationStateParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationStateParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// Start deliveries to the telemetry destination again.<br/>
        /// This doesn't reset `delivery_health`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationStateEnabledParams? Enabled { get; init; }
#else
        public global::Anthropic.TelemetryDestinationStateEnabledParams? Enabled { get; }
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
            out global::Anthropic.TelemetryDestinationStateEnabledParams? value)
        {
            value = Enabled;
            return IsEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationStateEnabledParams PickEnabled() => Enabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enabled' but the value was {ToString()}.");

        /// <summary>
        /// Stop deliveries to the telemetry destination.<br/>
        /// Spans produced while it is disabled aren't delivered later. A destination that is already disabled keeps its `reason`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationStateDisabledParams? Disabled { get; init; }
#else
        public global::Anthropic.TelemetryDestinationStateDisabledParams? Disabled { get; }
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
            out global::Anthropic.TelemetryDestinationStateDisabledParams? value)
        {
            value = Disabled;
            return IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationStateDisabledParams PickDisabled() => Disabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Disabled' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationStateParams(global::Anthropic.TelemetryDestinationStateEnabledParams value) => new TelemetryDestinationStateParams((global::Anthropic.TelemetryDestinationStateEnabledParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationStateEnabledParams?(TelemetryDestinationStateParams @this) => @this.Enabled;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationStateParams(global::Anthropic.TelemetryDestinationStateEnabledParams? value)
        {
            Enabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationStateParams FromEnabled(global::Anthropic.TelemetryDestinationStateEnabledParams? value) => new TelemetryDestinationStateParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationStateParams(global::Anthropic.TelemetryDestinationStateDisabledParams value) => new TelemetryDestinationStateParams((global::Anthropic.TelemetryDestinationStateDisabledParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationStateDisabledParams?(TelemetryDestinationStateParams @this) => @this.Disabled;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationStateParams(global::Anthropic.TelemetryDestinationStateDisabledParams? value)
        {
            Disabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationStateParams FromDisabled(global::Anthropic.TelemetryDestinationStateDisabledParams? value) => new TelemetryDestinationStateParams(value);

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationStateParams(
            global::Anthropic.TelemetryDestinationStateParamsDiscriminatorType? type,
            global::Anthropic.TelemetryDestinationStateEnabledParams? enabled,
            global::Anthropic.TelemetryDestinationStateDisabledParams? disabled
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
            global::System.Func<global::Anthropic.TelemetryDestinationStateEnabledParams, TResult>? enabled = null,
            global::System.Func<global::Anthropic.TelemetryDestinationStateDisabledParams, TResult>? disabled = null,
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
            global::System.Action<global::Anthropic.TelemetryDestinationStateEnabledParams>? enabled = null,

            global::System.Action<global::Anthropic.TelemetryDestinationStateDisabledParams>? disabled = null,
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
            global::System.Action<global::Anthropic.TelemetryDestinationStateEnabledParams>? enabled = null,
            global::System.Action<global::Anthropic.TelemetryDestinationStateDisabledParams>? disabled = null,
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
                typeof(global::Anthropic.TelemetryDestinationStateEnabledParams),
                Disabled,
                typeof(global::Anthropic.TelemetryDestinationStateDisabledParams),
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
        public bool Equals(TelemetryDestinationStateParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationStateEnabledParams?>.Default.Equals(Enabled, other.Enabled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationStateDisabledParams?>.Default.Equals(Disabled, other.Disabled)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TelemetryDestinationStateParams obj1, TelemetryDestinationStateParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TelemetryDestinationStateParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TelemetryDestinationStateParams obj1, TelemetryDestinationStateParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TelemetryDestinationStateParams o && Equals(o);
        }
    }
}
