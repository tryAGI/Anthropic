#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PluginOwner : global::System.IEquatable<PluginOwner>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginOwnerDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.PluginOwnerOrganization? Organization { get; init; }
#else
        public global::Anthropic.PluginOwnerOrganization? Organization { get; }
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
            out global::Anthropic.PluginOwnerOrganization? value)
        {
            value = Organization;
            return IsOrganization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginOwnerOrganization PickOrganization() => Organization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Organization' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.PluginOwnerUser? User { get; init; }
#else
        public global::Anthropic.PluginOwnerUser? User { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(User))]
#endif
        public bool IsUser => User != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUser(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.PluginOwnerUser? value)
        {
            value = User;
            return IsUser;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.PluginOwnerUser PickUser() => User is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'User' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PluginOwner(global::Anthropic.PluginOwnerOrganization value) => new PluginOwner((global::Anthropic.PluginOwnerOrganization?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.PluginOwnerOrganization?(PluginOwner @this) => @this.Organization;

        /// <summary>
        ///
        /// </summary>
        public PluginOwner(global::Anthropic.PluginOwnerOrganization? value)
        {
            Organization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PluginOwner FromOrganization(global::Anthropic.PluginOwnerOrganization? value) => new PluginOwner(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PluginOwner(global::Anthropic.PluginOwnerUser value) => new PluginOwner((global::Anthropic.PluginOwnerUser?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.PluginOwnerUser?(PluginOwner @this) => @this.User;

        /// <summary>
        ///
        /// </summary>
        public PluginOwner(global::Anthropic.PluginOwnerUser? value)
        {
            User = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PluginOwner FromUser(global::Anthropic.PluginOwnerUser? value) => new PluginOwner(value);

        /// <summary>
        ///
        /// </summary>
        public PluginOwner(
            global::Anthropic.PluginOwnerDiscriminatorType? type,
            global::Anthropic.PluginOwnerOrganization? organization,
            global::Anthropic.PluginOwnerUser? user
            )
        {
            Type = type;

            Organization = organization;
            User = user;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            User as object ??
            Organization as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Organization?.ToString() ??
            User?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOrganization && !IsUser || !IsOrganization && IsUser;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.PluginOwnerOrganization, TResult>? organization = null,
            global::System.Func<global::Anthropic.PluginOwnerUser, TResult>? user = null,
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
            else if (User is { } __value1 && user != null)
            {
                return user(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.PluginOwnerOrganization>? organization = null,

            global::System.Action<global::Anthropic.PluginOwnerUser>? user = null,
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
            else if (User is { } __value1)
            {
                user?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.PluginOwnerOrganization>? organization = null,
            global::System.Action<global::Anthropic.PluginOwnerUser>? user = null,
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
            else if (User is { } __value1)
            {
                user?.Invoke(__value1);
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
                typeof(global::Anthropic.PluginOwnerOrganization),
                User,
                typeof(global::Anthropic.PluginOwnerUser),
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
        public bool Equals(PluginOwner other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.PluginOwnerOrganization?>.Default.Equals(Organization, other.Organization) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.PluginOwnerUser?>.Default.Equals(User, other.User)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PluginOwner obj1, PluginOwner obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PluginOwner>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PluginOwner obj1, PluginOwner obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PluginOwner o && Equals(o);
        }
    }
}
