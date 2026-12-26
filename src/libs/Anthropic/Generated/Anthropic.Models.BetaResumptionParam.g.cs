#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaResumptionParam : global::System.IEquatable<BetaResumptionParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResumptionParamDiscriminatorType? Type { get; }

        /// <summary>
        /// Pause the turn at a limit.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResumptionEnabled? Enabled { get; init; }
#else
        public global::Anthropic.BetaResumptionEnabled? Enabled { get; }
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
            out global::Anthropic.BetaResumptionEnabled? value)
        {
            value = Enabled;
            return IsEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResumptionEnabled PickEnabled() => Enabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enabled' but the value was {ToString()}.");

        /// <summary>
        /// End the response at a limit.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResumptionDisabled? Disabled { get; init; }
#else
        public global::Anthropic.BetaResumptionDisabled? Disabled { get; }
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
            out global::Anthropic.BetaResumptionDisabled? value)
        {
            value = Disabled;
            return IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResumptionDisabled PickDisabled() => Disabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Disabled' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResumptionParam(global::Anthropic.BetaResumptionEnabled value) => new BetaResumptionParam((global::Anthropic.BetaResumptionEnabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResumptionEnabled?(BetaResumptionParam @this) => @this.Enabled;

        /// <summary>
        ///
        /// </summary>
        public BetaResumptionParam(global::Anthropic.BetaResumptionEnabled? value)
        {
            Enabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResumptionParam FromEnabled(global::Anthropic.BetaResumptionEnabled? value) => new BetaResumptionParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResumptionParam(global::Anthropic.BetaResumptionDisabled value) => new BetaResumptionParam((global::Anthropic.BetaResumptionDisabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResumptionDisabled?(BetaResumptionParam @this) => @this.Disabled;

        /// <summary>
        ///
        /// </summary>
        public BetaResumptionParam(global::Anthropic.BetaResumptionDisabled? value)
        {
            Disabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResumptionParam FromDisabled(global::Anthropic.BetaResumptionDisabled? value) => new BetaResumptionParam(value);

        /// <summary>
        ///
        /// </summary>
        public BetaResumptionParam(
            global::Anthropic.BetaResumptionParamDiscriminatorType? type,
            global::Anthropic.BetaResumptionEnabled? enabled,
            global::Anthropic.BetaResumptionDisabled? disabled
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
            global::System.Func<global::Anthropic.BetaResumptionEnabled, TResult>? enabled = null,
            global::System.Func<global::Anthropic.BetaResumptionDisabled, TResult>? disabled = null,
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
            global::System.Action<global::Anthropic.BetaResumptionEnabled>? enabled = null,

            global::System.Action<global::Anthropic.BetaResumptionDisabled>? disabled = null,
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
            global::System.Action<global::Anthropic.BetaResumptionEnabled>? enabled = null,
            global::System.Action<global::Anthropic.BetaResumptionDisabled>? disabled = null,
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
                typeof(global::Anthropic.BetaResumptionEnabled),
                Disabled,
                typeof(global::Anthropic.BetaResumptionDisabled),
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
        public bool Equals(BetaResumptionParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResumptionEnabled?>.Default.Equals(Enabled, other.Enabled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResumptionDisabled?>.Default.Equals(Disabled, other.Disabled)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaResumptionParam obj1, BetaResumptionParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaResumptionParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaResumptionParam obj1, BetaResumptionParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaResumptionParam o && Equals(o);
        }
    }
}
