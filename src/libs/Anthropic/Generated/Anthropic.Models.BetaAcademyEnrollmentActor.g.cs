#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaAcademyEnrollmentActor : global::System.IEquatable<BetaAcademyEnrollmentActor>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaAcademyEnrollmentActorDiscriminatorType? Type { get; }

        /// <summary>
        /// The member whose enrollment this is.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaAcademyEnrollmentUserActor? UserActor { get; init; }
#else
        public global::Anthropic.BetaAcademyEnrollmentUserActor? UserActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserActor))]
#endif
        public bool IsUserActor => UserActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaAcademyEnrollmentUserActor? value)
        {
            value = UserActor;
            return IsUserActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaAcademyEnrollmentUserActor PickUserActor() => UserActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserActor' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaAcademyEnrollmentActor(global::Anthropic.BetaAcademyEnrollmentUserActor value) => new BetaAcademyEnrollmentActor((global::Anthropic.BetaAcademyEnrollmentUserActor?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaAcademyEnrollmentUserActor?(BetaAcademyEnrollmentActor @this) => @this.UserActor;

        /// <summary>
        ///
        /// </summary>
        public BetaAcademyEnrollmentActor(global::Anthropic.BetaAcademyEnrollmentUserActor? value)
        {
            UserActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaAcademyEnrollmentActor FromUserActor(global::Anthropic.BetaAcademyEnrollmentUserActor? value) => new BetaAcademyEnrollmentActor(value);

        /// <summary>
        ///
        /// </summary>
        public BetaAcademyEnrollmentActor(
            global::Anthropic.BetaAcademyEnrollmentActorDiscriminatorType? type,
            global::Anthropic.BetaAcademyEnrollmentUserActor? userActor
            )
        {
            Type = type;

            UserActor = userActor;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UserActor as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UserActor?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserActor;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaAcademyEnrollmentUserActor, TResult>? userActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserActor is { } __value0 && userActor != null)
            {
                return userActor(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaAcademyEnrollmentUserActor>? userActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserActor is { } __value0)
            {
                userActor?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaAcademyEnrollmentUserActor>? userActor = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserActor is { } __value0)
            {
                userActor?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                UserActor,
                typeof(global::Anthropic.BetaAcademyEnrollmentUserActor),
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
        public bool Equals(BetaAcademyEnrollmentActor other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaAcademyEnrollmentUserActor?>.Default.Equals(UserActor, other.UserActor)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaAcademyEnrollmentActor obj1, BetaAcademyEnrollmentActor obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaAcademyEnrollmentActor>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaAcademyEnrollmentActor obj1, BetaAcademyEnrollmentActor obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaAcademyEnrollmentActor o && Equals(o);
        }
    }
}
