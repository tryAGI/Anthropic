#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaPluginInstallationTarget : global::System.IEquatable<BetaPluginInstallationTarget>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaPluginInstallationTargetDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaPluginTargetOrganization? Organization { get; init; }
#else
        public global::Anthropic.BetaPluginTargetOrganization? Organization { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Organization))]
#endif
        public bool IsOrganization => Organization != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganization(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaPluginTargetOrganization? value)
        {
            value = Organization;
            return IsOrganization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaPluginTargetOrganization PickOrganization() => Organization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Organization' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaPluginTargetRbacGroup? RbacGroup { get; init; }
#else
        public global::Anthropic.BetaPluginTargetRbacGroup? RbacGroup { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RbacGroup))]
#endif
        public bool IsRbacGroup => RbacGroup != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRbacGroup(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaPluginTargetRbacGroup? value)
        {
            value = RbacGroup;
            return IsRbacGroup;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaPluginTargetRbacGroup PickRbacGroup() => RbacGroup is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RbacGroup' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaPluginInstallationTarget(global::Anthropic.BetaPluginTargetOrganization value) => new BetaPluginInstallationTarget((global::Anthropic.BetaPluginTargetOrganization?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaPluginTargetOrganization?(BetaPluginInstallationTarget @this) => @this.Organization;

        /// <summary>
        ///
        /// </summary>
        public BetaPluginInstallationTarget(global::Anthropic.BetaPluginTargetOrganization? value)
        {
            Organization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaPluginInstallationTarget FromOrganization(global::Anthropic.BetaPluginTargetOrganization? value) => new BetaPluginInstallationTarget(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaPluginInstallationTarget(global::Anthropic.BetaPluginTargetRbacGroup value) => new BetaPluginInstallationTarget((global::Anthropic.BetaPluginTargetRbacGroup?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaPluginTargetRbacGroup?(BetaPluginInstallationTarget @this) => @this.RbacGroup;

        /// <summary>
        ///
        /// </summary>
        public BetaPluginInstallationTarget(global::Anthropic.BetaPluginTargetRbacGroup? value)
        {
            RbacGroup = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaPluginInstallationTarget FromRbacGroup(global::Anthropic.BetaPluginTargetRbacGroup? value) => new BetaPluginInstallationTarget(value);

        /// <summary>
        ///
        /// </summary>
        public BetaPluginInstallationTarget(
            global::Anthropic.BetaPluginInstallationTargetDiscriminatorType? type,
            global::Anthropic.BetaPluginTargetOrganization? organization,
            global::Anthropic.BetaPluginTargetRbacGroup? rbacGroup
            )
        {
            Type = type;

            Organization = organization;
            RbacGroup = rbacGroup;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            RbacGroup as object ??
            Organization as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Organization?.ToString() ??
            RbacGroup?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOrganization && !IsRbacGroup || !IsOrganization && IsRbacGroup;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaPluginTargetOrganization, TResult>? organization = null,
            global::System.Func<global::Anthropic.BetaPluginTargetRbacGroup, TResult>? rbacGroup = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Organization is { } __value0 && organization != null)
            {
                return organization(__value0);
            }
            else if (RbacGroup is { } __value1 && rbacGroup != null)
            {
                return rbacGroup(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaPluginTargetOrganization>? organization = null,

            global::System.Action<global::Anthropic.BetaPluginTargetRbacGroup>? rbacGroup = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Organization is { } __value0)
            {
                organization?.Invoke(__value0);
            }
            else if (RbacGroup is { } __value1)
            {
                rbacGroup?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaPluginTargetOrganization>? organization = null,
            global::System.Action<global::Anthropic.BetaPluginTargetRbacGroup>? rbacGroup = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Organization is { } __value0)
            {
                organization?.Invoke(__value0);
            }
            else if (RbacGroup is { } __value1)
            {
                rbacGroup?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Organization,
                typeof(global::Anthropic.BetaPluginTargetOrganization),
                RbacGroup,
                typeof(global::Anthropic.BetaPluginTargetRbacGroup),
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
        public bool Equals(BetaPluginInstallationTarget other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaPluginTargetOrganization?>.Default.Equals(Organization, other.Organization) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaPluginTargetRbacGroup?>.Default.Equals(RbacGroup, other.RbacGroup)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaPluginInstallationTarget obj1, BetaPluginInstallationTarget obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaPluginInstallationTarget>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaPluginInstallationTarget obj1, BetaPluginInstallationTarget obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaPluginInstallationTarget o && Equals(o);
        }
    }
}
