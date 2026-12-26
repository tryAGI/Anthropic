#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PluginInstallationTarget : global::System.IEquatable<PluginInstallationTarget>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginInstallationTargetDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.PluginTargetOrganization? Organization { get; init; }
#else
        public global::Anthropic.PluginTargetOrganization? Organization { get; }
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
            out global::Anthropic.PluginTargetOrganization? value)
        {
            value = Organization;
            return IsOrganization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginTargetOrganization PickOrganization() => Organization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Organization' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.PluginTargetRbacGroup? RbacGroup { get; init; }
#else
        public global::Anthropic.PluginTargetRbacGroup? RbacGroup { get; }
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
            out global::Anthropic.PluginTargetRbacGroup? value)
        {
            value = RbacGroup;
            return IsRbacGroup;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginTargetRbacGroup PickRbacGroup() => RbacGroup is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RbacGroup' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PluginInstallationTarget(global::Anthropic.PluginTargetOrganization value) => new PluginInstallationTarget((global::Anthropic.PluginTargetOrganization?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.PluginTargetOrganization?(PluginInstallationTarget @this) => @this.Organization;

        /// <summary>
        ///
        /// </summary>
        public PluginInstallationTarget(global::Anthropic.PluginTargetOrganization? value)
        {
            Organization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PluginInstallationTarget FromOrganization(global::Anthropic.PluginTargetOrganization? value) => new PluginInstallationTarget(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PluginInstallationTarget(global::Anthropic.PluginTargetRbacGroup value) => new PluginInstallationTarget((global::Anthropic.PluginTargetRbacGroup?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.PluginTargetRbacGroup?(PluginInstallationTarget @this) => @this.RbacGroup;

        /// <summary>
        ///
        /// </summary>
        public PluginInstallationTarget(global::Anthropic.PluginTargetRbacGroup? value)
        {
            RbacGroup = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PluginInstallationTarget FromRbacGroup(global::Anthropic.PluginTargetRbacGroup? value) => new PluginInstallationTarget(value);

        /// <summary>
        ///
        /// </summary>
        public PluginInstallationTarget(
            global::Anthropic.PluginInstallationTargetDiscriminatorType? type,
            global::Anthropic.PluginTargetOrganization? organization,
            global::Anthropic.PluginTargetRbacGroup? rbacGroup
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
            global::System.Func<global::Anthropic.PluginTargetOrganization, TResult>? organization = null,
            global::System.Func<global::Anthropic.PluginTargetRbacGroup, TResult>? rbacGroup = null,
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
            global::System.Action<global::Anthropic.PluginTargetOrganization>? organization = null,

            global::System.Action<global::Anthropic.PluginTargetRbacGroup>? rbacGroup = null,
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
            global::System.Action<global::Anthropic.PluginTargetOrganization>? organization = null,
            global::System.Action<global::Anthropic.PluginTargetRbacGroup>? rbacGroup = null,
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
                typeof(global::Anthropic.PluginTargetOrganization),
                RbacGroup,
                typeof(global::Anthropic.PluginTargetRbacGroup),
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
        public bool Equals(PluginInstallationTarget other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.PluginTargetOrganization?>.Default.Equals(Organization, other.Organization) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.PluginTargetRbacGroup?>.Default.Equals(RbacGroup, other.RbacGroup)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PluginInstallationTarget obj1, PluginInstallationTarget obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PluginInstallationTarget>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PluginInstallationTarget obj1, PluginInstallationTarget obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PluginInstallationTarget o && Equals(o);
        }
    }
}
