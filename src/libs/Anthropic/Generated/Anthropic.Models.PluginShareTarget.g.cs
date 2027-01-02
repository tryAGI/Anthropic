#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PluginShareTarget : global::System.IEquatable<PluginShareTarget>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginShareTargetDiscriminatorType? Type { get; }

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
#if NET6_0_OR_GREATER
        public global::Anthropic.PluginTargetOrganizationMember? OrganizationMember { get; init; }
#else
        public global::Anthropic.PluginTargetOrganizationMember? OrganizationMember { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OrganizationMember))]
#endif
        public bool IsOrganizationMember => OrganizationMember != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrganizationMember(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.PluginTargetOrganizationMember? value)
        {
            value = OrganizationMember;
            return IsOrganizationMember;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginTargetOrganizationMember PickOrganizationMember() => OrganizationMember is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OrganizationMember' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PluginShareTarget(global::Anthropic.PluginTargetOrganization value) => new PluginShareTarget((global::Anthropic.PluginTargetOrganization?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.PluginTargetOrganization?(PluginShareTarget @this) => @this.Organization;

        /// <summary>
        ///
        /// </summary>
        public PluginShareTarget(global::Anthropic.PluginTargetOrganization? value)
        {
            Organization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PluginShareTarget FromOrganization(global::Anthropic.PluginTargetOrganization? value) => new PluginShareTarget(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PluginShareTarget(global::Anthropic.PluginTargetRbacGroup value) => new PluginShareTarget((global::Anthropic.PluginTargetRbacGroup?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.PluginTargetRbacGroup?(PluginShareTarget @this) => @this.RbacGroup;

        /// <summary>
        ///
        /// </summary>
        public PluginShareTarget(global::Anthropic.PluginTargetRbacGroup? value)
        {
            RbacGroup = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PluginShareTarget FromRbacGroup(global::Anthropic.PluginTargetRbacGroup? value) => new PluginShareTarget(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PluginShareTarget(global::Anthropic.PluginTargetOrganizationMember value) => new PluginShareTarget((global::Anthropic.PluginTargetOrganizationMember?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.PluginTargetOrganizationMember?(PluginShareTarget @this) => @this.OrganizationMember;

        /// <summary>
        ///
        /// </summary>
        public PluginShareTarget(global::Anthropic.PluginTargetOrganizationMember? value)
        {
            OrganizationMember = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PluginShareTarget FromOrganizationMember(global::Anthropic.PluginTargetOrganizationMember? value) => new PluginShareTarget(value);

        /// <summary>
        ///
        /// </summary>
        public PluginShareTarget(
            global::Anthropic.PluginShareTargetDiscriminatorType? type,
            global::Anthropic.PluginTargetOrganization? organization,
            global::Anthropic.PluginTargetRbacGroup? rbacGroup,
            global::Anthropic.PluginTargetOrganizationMember? organizationMember
            )
        {
            Type = type;

            Organization = organization;
            RbacGroup = rbacGroup;
            OrganizationMember = organizationMember;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OrganizationMember as object ??
            RbacGroup as object ??
            Organization as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Organization?.ToString() ??
            RbacGroup?.ToString() ??
            OrganizationMember?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOrganization && !IsRbacGroup && !IsOrganizationMember || !IsOrganization && IsRbacGroup && !IsOrganizationMember || !IsOrganization && !IsRbacGroup && IsOrganizationMember;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.PluginTargetOrganization, TResult>? organization = null,
            global::System.Func<global::Anthropic.PluginTargetRbacGroup, TResult>? rbacGroup = null,
            global::System.Func<global::Anthropic.PluginTargetOrganizationMember, TResult>? organizationMember = null,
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
            else if (OrganizationMember is { } __value2 && organizationMember != null)
            {
                return organizationMember(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.PluginTargetOrganization>? organization = null,

            global::System.Action<global::Anthropic.PluginTargetRbacGroup>? rbacGroup = null,

            global::System.Action<global::Anthropic.PluginTargetOrganizationMember>? organizationMember = null,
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
            else if (OrganizationMember is { } __value2)
            {
                organizationMember?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.PluginTargetOrganization>? organization = null,
            global::System.Action<global::Anthropic.PluginTargetRbacGroup>? rbacGroup = null,
            global::System.Action<global::Anthropic.PluginTargetOrganizationMember>? organizationMember = null,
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
            else if (OrganizationMember is { } __value2)
            {
                organizationMember?.Invoke(__value2);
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
                OrganizationMember,
                typeof(global::Anthropic.PluginTargetOrganizationMember),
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
        public bool Equals(PluginShareTarget other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.PluginTargetOrganization?>.Default.Equals(Organization, other.Organization) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.PluginTargetRbacGroup?>.Default.Equals(RbacGroup, other.RbacGroup) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.PluginTargetOrganizationMember?>.Default.Equals(OrganizationMember, other.OrganizationMember)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PluginShareTarget obj1, PluginShareTarget obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PluginShareTarget>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PluginShareTarget obj1, PluginShareTarget obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PluginShareTarget o && Equals(o);
        }
    }
}
