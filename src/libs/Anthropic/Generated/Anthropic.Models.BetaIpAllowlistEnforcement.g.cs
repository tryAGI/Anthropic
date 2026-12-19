#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaIpAllowlistEnforcement : global::System.IEquatable<BetaIpAllowlistEnforcement>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIpAllowlistEnforcementDiscriminatorType? Type { get; }

        /// <summary>
        /// The organization's allowlist is enforced.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIpAllowlistEnforcementEnabled? Enabled { get; init; }
#else
        public global::Anthropic.BetaIpAllowlistEnforcementEnabled? Enabled { get; }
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
            out global::Anthropic.BetaIpAllowlistEnforcementEnabled? value)
        {
            value = Enabled;
            return IsEnabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIpAllowlistEnforcementEnabled PickEnabled() => Enabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enabled' but the value was {ToString()}.");

        /// <summary>
        /// The organization's allowlist is not enforced.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIpAllowlistEnforcementDisabled? Disabled { get; init; }
#else
        public global::Anthropic.BetaIpAllowlistEnforcementDisabled? Disabled { get; }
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
            out global::Anthropic.BetaIpAllowlistEnforcementDisabled? value)
        {
            value = Disabled;
            return IsDisabled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIpAllowlistEnforcementDisabled PickDisabled() => Disabled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Disabled' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIpAllowlistEnforcement(global::Anthropic.BetaIpAllowlistEnforcementEnabled value) => new BetaIpAllowlistEnforcement((global::Anthropic.BetaIpAllowlistEnforcementEnabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIpAllowlistEnforcementEnabled?(BetaIpAllowlistEnforcement @this) => @this.Enabled;

        /// <summary>
        ///
        /// </summary>
        public BetaIpAllowlistEnforcement(global::Anthropic.BetaIpAllowlistEnforcementEnabled? value)
        {
            Enabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIpAllowlistEnforcement FromEnabled(global::Anthropic.BetaIpAllowlistEnforcementEnabled? value) => new BetaIpAllowlistEnforcement(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIpAllowlistEnforcement(global::Anthropic.BetaIpAllowlistEnforcementDisabled value) => new BetaIpAllowlistEnforcement((global::Anthropic.BetaIpAllowlistEnforcementDisabled?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIpAllowlistEnforcementDisabled?(BetaIpAllowlistEnforcement @this) => @this.Disabled;

        /// <summary>
        ///
        /// </summary>
        public BetaIpAllowlistEnforcement(global::Anthropic.BetaIpAllowlistEnforcementDisabled? value)
        {
            Disabled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIpAllowlistEnforcement FromDisabled(global::Anthropic.BetaIpAllowlistEnforcementDisabled? value) => new BetaIpAllowlistEnforcement(value);

        /// <summary>
        ///
        /// </summary>
        public BetaIpAllowlistEnforcement(
            global::Anthropic.BetaIpAllowlistEnforcementDiscriminatorType? type,
            global::Anthropic.BetaIpAllowlistEnforcementEnabled? enabled,
            global::Anthropic.BetaIpAllowlistEnforcementDisabled? disabled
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
            global::System.Func<global::Anthropic.BetaIpAllowlistEnforcementEnabled, TResult>? enabled = null,
            global::System.Func<global::Anthropic.BetaIpAllowlistEnforcementDisabled, TResult>? disabled = null,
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
            global::System.Action<global::Anthropic.BetaIpAllowlistEnforcementEnabled>? enabled = null,

            global::System.Action<global::Anthropic.BetaIpAllowlistEnforcementDisabled>? disabled = null,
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
            global::System.Action<global::Anthropic.BetaIpAllowlistEnforcementEnabled>? enabled = null,
            global::System.Action<global::Anthropic.BetaIpAllowlistEnforcementDisabled>? disabled = null,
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
                typeof(global::Anthropic.BetaIpAllowlistEnforcementEnabled),
                Disabled,
                typeof(global::Anthropic.BetaIpAllowlistEnforcementDisabled),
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
        public bool Equals(BetaIpAllowlistEnforcement other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIpAllowlistEnforcementEnabled?>.Default.Equals(Enabled, other.Enabled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIpAllowlistEnforcementDisabled?>.Default.Equals(Disabled, other.Disabled)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaIpAllowlistEnforcement obj1, BetaIpAllowlistEnforcement obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaIpAllowlistEnforcement>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaIpAllowlistEnforcement obj1, BetaIpAllowlistEnforcement obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaIpAllowlistEnforcement o && Equals(o);
        }
    }
}
