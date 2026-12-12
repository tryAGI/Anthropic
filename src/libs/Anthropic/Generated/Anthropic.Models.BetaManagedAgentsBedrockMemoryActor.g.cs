#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Who wrote a memory version. A write through a memory tool is a `session_actor`. A write through the API is the caller, with the fields `created_by` has on a memory store. Treat a `type` you don't know as an unknown writer.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMemoryActor : global::System.IEquatable<BetaManagedAgentsBedrockMemoryActor>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMemoryActorDiscriminatorType? Type { get; }

        /// <summary>
        /// A write that an agent made through a memory tool.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockSessionActor? SessionActor { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockSessionActor? SessionActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionActor))]
#endif
        public bool IsSessionActor => SessionActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockSessionActor? value)
        {
            value = SessionActor;
            return IsSessionActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionActor PickSessionActor() => SessionActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionActor' but the value was {ToString()}.");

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
        public static implicit operator BetaManagedAgentsBedrockMemoryActor(global::Anthropic.BetaManagedAgentsBedrockSessionActor value) => new BetaManagedAgentsBedrockMemoryActor((global::Anthropic.BetaManagedAgentsBedrockSessionActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockSessionActor?(BetaManagedAgentsBedrockMemoryActor @this) => @this.SessionActor;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMemoryActor(global::Anthropic.BetaManagedAgentsBedrockSessionActor? value)
        {
            SessionActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMemoryActor FromSessionActor(global::Anthropic.BetaManagedAgentsBedrockSessionActor? value) => new BetaManagedAgentsBedrockMemoryActor(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMemoryActor(global::Anthropic.BetaManagedAgentsPersonActor value) => new BetaManagedAgentsBedrockMemoryActor((global::Anthropic.BetaManagedAgentsPersonActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsPersonActor?(BetaManagedAgentsBedrockMemoryActor @this) => @this.PersonActor;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMemoryActor(global::Anthropic.BetaManagedAgentsPersonActor? value)
        {
            PersonActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMemoryActor FromPersonActor(global::Anthropic.BetaManagedAgentsPersonActor? value) => new BetaManagedAgentsBedrockMemoryActor(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMemoryActor(global::Anthropic.BetaManagedAgentsRoleActor value) => new BetaManagedAgentsBedrockMemoryActor((global::Anthropic.BetaManagedAgentsRoleActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsRoleActor?(BetaManagedAgentsBedrockMemoryActor @this) => @this.RoleActor;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMemoryActor(global::Anthropic.BetaManagedAgentsRoleActor? value)
        {
            RoleActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMemoryActor FromRoleActor(global::Anthropic.BetaManagedAgentsRoleActor? value) => new BetaManagedAgentsBedrockMemoryActor(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMemoryActor(
            global::Anthropic.BetaManagedAgentsBedrockMemoryActorDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockSessionActor? sessionActor,
            global::Anthropic.BetaManagedAgentsPersonActor? personActor,
            global::Anthropic.BetaManagedAgentsRoleActor? roleActor
            )
        {
            Type = type;

            SessionActor = sessionActor;
            PersonActor = personActor;
            RoleActor = roleActor;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            RoleActor as object ??
            PersonActor as object ??
            SessionActor as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SessionActor?.ToString() ??
            PersonActor?.ToString() ??
            RoleActor?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSessionActor && !IsPersonActor && !IsRoleActor || !IsSessionActor && IsPersonActor && !IsRoleActor || !IsSessionActor && !IsPersonActor && IsRoleActor;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockSessionActor, TResult>? sessionActor = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsPersonActor, TResult>? personActor = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsRoleActor, TResult>? roleActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SessionActor is { } __value0 && sessionActor != null)
            {
                return sessionActor(__value0);
            }
            else if (PersonActor is { } __value1 && personActor != null)
            {
                return personActor(__value1);
            }
            else if (RoleActor is { } __value2 && roleActor != null)
            {
                return roleActor(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionActor>? sessionActor = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsPersonActor>? personActor = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsRoleActor>? roleActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SessionActor is { } __value0)
            {
                sessionActor?.Invoke(__value0);
            }
            else if (PersonActor is { } __value1)
            {
                personActor?.Invoke(__value1);
            }
            else if (RoleActor is { } __value2)
            {
                roleActor?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionActor>? sessionActor = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsPersonActor>? personActor = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsRoleActor>? roleActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SessionActor is { } __value0)
            {
                sessionActor?.Invoke(__value0);
            }
            else if (PersonActor is { } __value1)
            {
                personActor?.Invoke(__value1);
            }
            else if (RoleActor is { } __value2)
            {
                roleActor?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SessionActor,
                typeof(global::Anthropic.BetaManagedAgentsBedrockSessionActor),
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
        public bool Equals(BetaManagedAgentsBedrockMemoryActor other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockSessionActor?>.Default.Equals(SessionActor, other.SessionActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsPersonActor?>.Default.Equals(PersonActor, other.PersonActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsRoleActor?>.Default.Equals(RoleActor, other.RoleActor)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMemoryActor obj1, BetaManagedAgentsBedrockMemoryActor obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMemoryActor>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMemoryActor obj1, BetaManagedAgentsBedrockMemoryActor obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMemoryActor o && Equals(o);
        }
    }
}
