#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The caller that made a request: a person or an IAM role.<br/>
    /// Example: {"type":"role_actor","role_id":"AROAEXAMPLEID","arn":"arn:aws:iam::111122223333:role/ExampleRole"}
    /// </summary>
    public readonly partial struct BetaManagedAgentsCallerIdentity : global::System.IEquatable<BetaManagedAgentsCallerIdentity>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsCallerIdentityDiscriminatorType? Type { get; }

        /// <summary>
        /// A person who signed in through an identity provider.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsPersonActor? PersonActor { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsPersonActor? PersonActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PersonActor))]
#endif
        public bool IsPersonActor => PersonActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPersonActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsPersonActor? value)
        {
            value = PersonActor;
            return IsPersonActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsPersonActor PickPersonActor() => PersonActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PersonActor' but the value was {ToString()}.");

        /// <summary>
        /// An IAM role.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRoleActor? RoleActor { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRoleActor? RoleActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RoleActor))]
#endif
        public bool IsRoleActor => RoleActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRoleActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRoleActor? value)
        {
            value = RoleActor;
            return IsRoleActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRoleActor PickRoleActor() => RoleActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RoleActor' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsPersonActor value) => new BetaManagedAgentsCallerIdentity((global::Anthropic.BetaManagedAgentsPersonActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsPersonActor?(BetaManagedAgentsCallerIdentity @this) => @this.PersonActor;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsPersonActor? value)
        {
            PersonActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCallerIdentity FromPersonActor(global::Anthropic.BetaManagedAgentsPersonActor? value) => new BetaManagedAgentsCallerIdentity(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsRoleActor value) => new BetaManagedAgentsCallerIdentity((global::Anthropic.BetaManagedAgentsRoleActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRoleActor?(BetaManagedAgentsCallerIdentity @this) => @this.RoleActor;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsRoleActor? value)
        {
            RoleActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCallerIdentity FromRoleActor(global::Anthropic.BetaManagedAgentsRoleActor? value) => new BetaManagedAgentsCallerIdentity(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCallerIdentity(
            global::Anthropic.BetaManagedAgentsCallerIdentityDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsPersonActor? personActor,
            global::Anthropic.BetaManagedAgentsRoleActor? roleActor
            )
        {
            Type = type;

            PersonActor = personActor;
            RoleActor = roleActor;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            RoleActor as object ??
            PersonActor as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PersonActor?.ToString() ??
            RoleActor?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPersonActor && !IsRoleActor || !IsPersonActor && IsRoleActor;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsPersonActor, TResult>? personActor = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRoleActor, TResult>? roleActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PersonActor is { } __value0 && personActor != null)
            {
                return personActor(__value0);
            }
            else if (RoleActor is { } __value1 && roleActor != null)
            {
                return roleActor(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsPersonActor>? personActor = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRoleActor>? roleActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PersonActor is { } __value0)
            {
                personActor?.Invoke(__value0);
            }
            else if (RoleActor is { } __value1)
            {
                roleActor?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsPersonActor>? personActor = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRoleActor>? roleActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PersonActor is { } __value0)
            {
                personActor?.Invoke(__value0);
            }
            else if (RoleActor is { } __value1)
            {
                roleActor?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                PersonActor,
                typeof(global::Anthropic.BetaManagedAgentsPersonActor),
                RoleActor,
                typeof(global::Anthropic.BetaManagedAgentsRoleActor),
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
        public bool Equals(BetaManagedAgentsCallerIdentity other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsPersonActor?>.Default.Equals(PersonActor, other.PersonActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRoleActor?>.Default.Equals(RoleActor, other.RoleActor)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsCallerIdentity obj1, BetaManagedAgentsCallerIdentity obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsCallerIdentity>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsCallerIdentity obj1, BetaManagedAgentsCallerIdentity obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsCallerIdentity o && Equals(o);
        }
    }
}
