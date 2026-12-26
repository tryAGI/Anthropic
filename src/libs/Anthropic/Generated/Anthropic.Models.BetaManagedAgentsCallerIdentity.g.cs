#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The caller that made a request: a person, an IAM role, an IAM user or an AWS account's root user. Treat a `type` you don't know as an unknown caller.<br/>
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
        /// An IAM user.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsIamUserActor? IamUserActor { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsIamUserActor? IamUserActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IamUserActor))]
#endif
        public bool IsIamUserActor => IamUserActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIamUserActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsIamUserActor? value)
        {
            value = IamUserActor;
            return IsIamUserActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsIamUserActor PickIamUserActor() => IamUserActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IamUserActor' but the value was {ToString()}.");

        /// <summary>
        /// The root user of an AWS account.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsRootUserActor? RootUserActor { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsRootUserActor? RootUserActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RootUserActor))]
#endif
        public bool IsRootUserActor => RootUserActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRootUserActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsRootUserActor? value)
        {
            value = RootUserActor;
            return IsRootUserActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsRootUserActor PickRootUserActor() => RootUserActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RootUserActor' but the value was {ToString()}.");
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
        public static implicit operator BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsIamUserActor value) => new BetaManagedAgentsCallerIdentity((global::Anthropic.BetaManagedAgentsIamUserActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsIamUserActor?(BetaManagedAgentsCallerIdentity @this) => @this.IamUserActor;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsIamUserActor? value)
        {
            IamUserActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCallerIdentity FromIamUserActor(global::Anthropic.BetaManagedAgentsIamUserActor? value) => new BetaManagedAgentsCallerIdentity(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsRootUserActor value) => new BetaManagedAgentsCallerIdentity((global::Anthropic.BetaManagedAgentsRootUserActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRootUserActor?(BetaManagedAgentsCallerIdentity @this) => @this.RootUserActor;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCallerIdentity(global::Anthropic.BetaManagedAgentsRootUserActor? value)
        {
            RootUserActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCallerIdentity FromRootUserActor(global::Anthropic.BetaManagedAgentsRootUserActor? value) => new BetaManagedAgentsCallerIdentity(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCallerIdentity(
            global::Anthropic.BetaManagedAgentsCallerIdentityDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsPersonActor? personActor,
            global::Anthropic.BetaManagedAgentsRoleActor? roleActor,
            global::Anthropic.BetaManagedAgentsIamUserActor? iamUserActor,
            global::Anthropic.BetaManagedAgentsRootUserActor? rootUserActor
            )
        {
            Type = type;

            PersonActor = personActor;
            RoleActor = roleActor;
            IamUserActor = iamUserActor;
            RootUserActor = rootUserActor;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            RootUserActor as object ??
            IamUserActor as object ??
            RoleActor as object ??
            PersonActor as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PersonActor?.ToString() ??
            RoleActor?.ToString() ??
            IamUserActor?.ToString() ??
            RootUserActor?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPersonActor && !IsRoleActor && !IsIamUserActor && !IsRootUserActor || !IsPersonActor && IsRoleActor && !IsIamUserActor && !IsRootUserActor || !IsPersonActor && !IsRoleActor && IsIamUserActor && !IsRootUserActor || !IsPersonActor && !IsRoleActor && !IsIamUserActor && IsRootUserActor;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsPersonActor, TResult>? personActor = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRoleActor, TResult>? roleActor = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsIamUserActor, TResult>? iamUserActor = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRootUserActor, TResult>? rootUserActor = null,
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
            else if (IamUserActor is { } __value2 && iamUserActor != null)
            {
                return iamUserActor(__value2);
            }
            else if (RootUserActor is { } __value3 && rootUserActor != null)
            {
                return rootUserActor(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsPersonActor>? personActor = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRoleActor>? roleActor = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsIamUserActor>? iamUserActor = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRootUserActor>? rootUserActor = null,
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
            else if (IamUserActor is { } __value2)
            {
                iamUserActor?.Invoke(__value2);
            }
            else if (RootUserActor is { } __value3)
            {
                rootUserActor?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsPersonActor>? personActor = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRoleActor>? roleActor = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsIamUserActor>? iamUserActor = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRootUserActor>? rootUserActor = null,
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
            else if (IamUserActor is { } __value2)
            {
                iamUserActor?.Invoke(__value2);
            }
            else if (RootUserActor is { } __value3)
            {
                rootUserActor?.Invoke(__value3);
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
                IamUserActor,
                typeof(global::Anthropic.BetaManagedAgentsIamUserActor),
                RootUserActor,
                typeof(global::Anthropic.BetaManagedAgentsRootUserActor),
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
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRoleActor?>.Default.Equals(RoleActor, other.RoleActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsIamUserActor?>.Default.Equals(IamUserActor, other.IamUserActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRootUserActor?>.Default.Equals(RootUserActor, other.RootUserActor)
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
