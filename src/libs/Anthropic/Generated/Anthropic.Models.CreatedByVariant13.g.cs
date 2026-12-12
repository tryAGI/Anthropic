#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreatedByVariant13 : global::System.IEquatable<CreatedByVariant13>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaConnectorSchemaCreatedByVariant1DiscriminatorType? Type { get; }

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
        /// An automated Anthropic process, acting without a member or an API key.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaSystemActorSchema? SystemActor { get; init; }
#else
        public global::Anthropic.BetaSystemActorSchema? SystemActor { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SystemActor))]
#endif
        public bool IsSystemActor => SystemActor != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSystemActor(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaSystemActorSchema? value)
        {
            value = SystemActor;
            return IsSystemActor;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSystemActorSchema PickSystemActor() => SystemActor is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SystemActor' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreatedByVariant13(global::Anthropic.BetaMemberActorSchema value) => new CreatedByVariant13((global::Anthropic.BetaMemberActorSchema?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaMemberActorSchema?(CreatedByVariant13 @this) => @this.UserActor;

        /// <summary>
        ///
        /// </summary>
        public CreatedByVariant13(global::Anthropic.BetaMemberActorSchema? value)
        {
            UserActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreatedByVariant13 FromUserActor(global::Anthropic.BetaMemberActorSchema? value) => new CreatedByVariant13(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreatedByVariant13(global::Anthropic.BetaApiActorSchema value) => new CreatedByVariant13((global::Anthropic.BetaApiActorSchema?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaApiActorSchema?(CreatedByVariant13 @this) => @this.ApiActor;

        /// <summary>
        ///
        /// </summary>
        public CreatedByVariant13(global::Anthropic.BetaApiActorSchema? value)
        {
            ApiActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreatedByVariant13 FromApiActor(global::Anthropic.BetaApiActorSchema? value) => new CreatedByVariant13(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreatedByVariant13(global::Anthropic.BetaSystemActorSchema value) => new CreatedByVariant13((global::Anthropic.BetaSystemActorSchema?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaSystemActorSchema?(CreatedByVariant13 @this) => @this.SystemActor;

        /// <summary>
        ///
        /// </summary>
        public CreatedByVariant13(global::Anthropic.BetaSystemActorSchema? value)
        {
            SystemActor = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreatedByVariant13 FromSystemActor(global::Anthropic.BetaSystemActorSchema? value) => new CreatedByVariant13(value);

        /// <summary>
        ///
        /// </summary>
        public CreatedByVariant13(
            global::Anthropic.BetaConnectorSchemaCreatedByVariant1DiscriminatorType? type,
            global::Anthropic.BetaMemberActorSchema? userActor,
            global::Anthropic.BetaApiActorSchema? apiActor,
            global::Anthropic.BetaSystemActorSchema? systemActor
            )
        {
            Type = type;

            UserActor = userActor;
            ApiActor = apiActor;
            SystemActor = systemActor;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SystemActor as object ??
            ApiActor as object ??
            UserActor as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UserActor?.ToString() ??
            ApiActor?.ToString() ??
            SystemActor?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserActor && !IsApiActor && !IsSystemActor || !IsUserActor && IsApiActor && !IsSystemActor || !IsUserActor && !IsApiActor && IsSystemActor;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaMemberActorSchema, TResult>? userActor = null,
            global::System.Func<global::Anthropic.BetaApiActorSchema, TResult>? apiActor = null,
            global::System.Func<global::Anthropic.BetaSystemActorSchema, TResult>? systemActor = null,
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
            else if (SystemActor is { } __value2 && systemActor != null)
            {
                return systemActor(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaMemberActorSchema>? userActor = null,

            global::System.Action<global::Anthropic.BetaApiActorSchema>? apiActor = null,

            global::System.Action<global::Anthropic.BetaSystemActorSchema>? systemActor = null,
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
            else if (SystemActor is { } __value2)
            {
                systemActor?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaMemberActorSchema>? userActor = null,
            global::System.Action<global::Anthropic.BetaApiActorSchema>? apiActor = null,
            global::System.Action<global::Anthropic.BetaSystemActorSchema>? systemActor = null,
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
            else if (SystemActor is { } __value2)
            {
                systemActor?.Invoke(__value2);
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
                SystemActor,
                typeof(global::Anthropic.BetaSystemActorSchema),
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
        public bool Equals(CreatedByVariant13 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaMemberActorSchema?>.Default.Equals(UserActor, other.UserActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaApiActorSchema?>.Default.Equals(ApiActor, other.ApiActor) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaSystemActorSchema?>.Default.Equals(SystemActor, other.SystemActor)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreatedByVariant13 obj1, CreatedByVariant13 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreatedByVariant13>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreatedByVariant13 obj1, CreatedByVariant13 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreatedByVariant13 o && Equals(o);
        }
    }
}
