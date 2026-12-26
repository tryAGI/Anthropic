#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct UpdatedByVariant1 : global::System.IEquatable<UpdatedByVariant1>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaConnectorSchemaUpdatedByVariant1DiscriminatorType? Type { get; }

        /// <summary>
        /// A member of the organization, by identity only: their user ID, name and<br/>
        /// email address.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaMemberActorSchema? UserActor { get; init; }
#else
        public global::Anthropic.BetaMemberActorSchema? UserActor { get; }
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
            out global::Anthropic.BetaMemberActorSchema? value)
        {
            value = UserActor;
            return IsUserActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaMemberActorSchema PickUserActor() => UserActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserActor' but the value was {ToString()}.");

        /// <summary>
        /// The Admin API key that acted, identified by its ID.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaApiActorSchema? ApiActor { get; init; }
#else
        public global::Anthropic.BetaApiActorSchema? ApiActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApiActor))]
#endif
        public bool IsApiActor => ApiActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApiActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaApiActorSchema? value)
        {
            value = ApiActor;
            return IsApiActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaApiActorSchema PickApiActor() => ApiActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApiActor' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatedByVariant1(global::Anthropic.BetaMemberActorSchema value) => new UpdatedByVariant1((global::Anthropic.BetaMemberActorSchema?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaMemberActorSchema?(UpdatedByVariant1 @this) => @this.UserActor;

        /// <summary>
        ///
        /// </summary>
        public UpdatedByVariant1(global::Anthropic.BetaMemberActorSchema? value)
        {
            UserActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatedByVariant1 FromUserActor(global::Anthropic.BetaMemberActorSchema? value) => new UpdatedByVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdatedByVariant1(global::Anthropic.BetaApiActorSchema value) => new UpdatedByVariant1((global::Anthropic.BetaApiActorSchema?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaApiActorSchema?(UpdatedByVariant1 @this) => @this.ApiActor;

        /// <summary>
        ///
        /// </summary>
        public UpdatedByVariant1(global::Anthropic.BetaApiActorSchema? value)
        {
            ApiActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdatedByVariant1 FromApiActor(global::Anthropic.BetaApiActorSchema? value) => new UpdatedByVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public UpdatedByVariant1(
            global::Anthropic.BetaConnectorSchemaUpdatedByVariant1DiscriminatorType? type,
            global::Anthropic.BetaMemberActorSchema? userActor,
            global::Anthropic.BetaApiActorSchema? apiActor
            )
        {
            Type = type;

            UserActor = userActor;
            ApiActor = apiActor;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ApiActor as object ??
            UserActor as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UserActor?.ToString() ??
            ApiActor?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserActor && !IsApiActor || !IsUserActor && IsApiActor;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaMemberActorSchema, TResult>? userActor = null,
            global::System.Func<global::Anthropic.BetaApiActorSchema, TResult>? apiActor = null,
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
            else if (ApiActor is { } __value1 && apiActor != null)
            {
                return apiActor(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaMemberActorSchema>? userActor = null,

            global::System.Action<global::Anthropic.BetaApiActorSchema>? apiActor = null,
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
            else if (ApiActor is { } __value1)
            {
                apiActor?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaMemberActorSchema>? userActor = null,
            global::System.Action<global::Anthropic.BetaApiActorSchema>? apiActor = null,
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
            else if (ApiActor is { } __value1)
            {
                apiActor?.Invoke(__value1);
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
                typeof(global::Anthropic.BetaMemberActorSchema),
                ApiActor,
                typeof(global::Anthropic.BetaApiActorSchema),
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
        public bool Equals(UpdatedByVariant1 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaMemberActorSchema?>.Default.Equals(UserActor, other.UserActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaApiActorSchema?>.Default.Equals(ApiActor, other.ApiActor)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UpdatedByVariant1 obj1, UpdatedByVariant1 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UpdatedByVariant1>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UpdatedByVariant1 obj1, UpdatedByVariant1 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UpdatedByVariant1 o && Equals(o);
        }
    }
}
