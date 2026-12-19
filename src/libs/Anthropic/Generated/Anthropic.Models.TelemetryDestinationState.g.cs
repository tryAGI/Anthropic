#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Whether a telemetry destination receives deliveries.<br/>
    /// A caller can set either state. The API also disables an enabled destination on its own in some cases. The `reason` of the disabled state says whether a caller or the API disabled the destination and, when the API did, why.<br/>
    /// See the [OpenTelemetry export guide](https://platform.claude.com/docs/en/manage-claude/opentelemetry/api#delivery-and-health) to learn when the API disables a destination.
    /// </summary>
    public readonly partial struct TelemetryDestinationState : global::System.IEquatable<TelemetryDestinationState>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationStateDiscriminatorType? Type { get; }

        /// <summary>
        /// The telemetry destination receives the spans of the workspaces that it covers.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationStateEnabled? Enabled { get; init; }
#else
        public global::Anthropic.TelemetryDestinationStateEnabled? Enabled { get; }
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
            out global::Anthropic.TelemetryDestinationStateEnabled? value)
        {
            value = Enabled;
            return IsEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationStateEnabled PickEnabled() => Enabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enabled' but the value was {ToString()}.");

        /// <summary>
        /// The API doesn't deliver anything to the telemetry destination.<br/>
        /// Spans produced while it is disabled aren't delivered later.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationStateDisabled? Disabled { get; init; }
#else
        public global::Anthropic.TelemetryDestinationStateDisabled? Disabled { get; }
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
            out global::Anthropic.TelemetryDestinationStateDisabled? value)
        {
            value = Disabled;
            return IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationStateDisabled PickDisabled() => Disabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Disabled' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationState(global::Anthropic.TelemetryDestinationStateEnabled value) => new TelemetryDestinationState((global::Anthropic.TelemetryDestinationStateEnabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationStateEnabled?(TelemetryDestinationState @this) => @this.Enabled;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationState(global::Anthropic.TelemetryDestinationStateEnabled? value)
        {
            Enabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationState FromEnabled(global::Anthropic.TelemetryDestinationStateEnabled? value) => new TelemetryDestinationState(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationState(global::Anthropic.TelemetryDestinationStateDisabled value) => new TelemetryDestinationState((global::Anthropic.TelemetryDestinationStateDisabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationStateDisabled?(TelemetryDestinationState @this) => @this.Disabled;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationState(global::Anthropic.TelemetryDestinationStateDisabled? value)
        {
            Disabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationState FromDisabled(global::Anthropic.TelemetryDestinationStateDisabled? value) => new TelemetryDestinationState(value);

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationState(
            global::Anthropic.TelemetryDestinationStateDiscriminatorType? type,
            global::Anthropic.TelemetryDestinationStateEnabled? enabled,
            global::Anthropic.TelemetryDestinationStateDisabled? disabled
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
            global::System.Func<global::Anthropic.TelemetryDestinationStateEnabled, TResult>? enabled = null,
            global::System.Func<global::Anthropic.TelemetryDestinationStateDisabled, TResult>? disabled = null,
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
            global::System.Action<global::Anthropic.TelemetryDestinationStateEnabled>? enabled = null,

            global::System.Action<global::Anthropic.TelemetryDestinationStateDisabled>? disabled = null,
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
            global::System.Action<global::Anthropic.TelemetryDestinationStateEnabled>? enabled = null,
            global::System.Action<global::Anthropic.TelemetryDestinationStateDisabled>? disabled = null,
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
                typeof(global::Anthropic.TelemetryDestinationStateEnabled),
                Disabled,
                typeof(global::Anthropic.TelemetryDestinationStateDisabled),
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
        public bool Equals(TelemetryDestinationState other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationStateEnabled?>.Default.Equals(Enabled, other.Enabled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationStateDisabled?>.Default.Equals(Disabled, other.Disabled)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TelemetryDestinationState obj1, TelemetryDestinationState obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TelemetryDestinationState>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TelemetryDestinationState obj1, TelemetryDestinationState obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TelemetryDestinationState o && Equals(o);
        }
    }
}
