#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// How the credential authenticates.
    /// </summary>
    public readonly partial struct BetaClaudeTagBundleCredentialAuthUpdate : global::System.IEquatable<BetaClaudeTagBundleCredentialAuthUpdate>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType? Type { get; }

        /// <summary>
        /// Send fixed headers. Each replaces a header of the same name that the session sent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? Bearer { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? Bearer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Bearer))]
#endif
        public bool IsBearer => Bearer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBearer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? value)
        {
            value = Bearer;
            return IsBearer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam PickBearer() => Bearer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Bearer' but the value was {ToString()}.");

        /// <summary>
        /// Send a username and password by HTTP Basic authentication.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? Basic { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? Basic { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Basic))]
#endif
        public bool IsBasic => Basic != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBasic(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? value)
        {
            value = Basic;
            return IsBasic;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam PickBasic() => Basic is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Basic' but the value was {ToString()}.");

        /// <summary>
        /// Send an access token that Claude Tag gets with a Google Cloud service-account key. A field left out is unchanged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? GcpServiceAccountKey { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? GcpServiceAccountKey { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GcpServiceAccountKey))]
#endif
        public bool IsGcpServiceAccountKey => GcpServiceAccountKey != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGcpServiceAccountKey(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? value)
        {
            value = GcpServiceAccountKey;
            return IsGcpServiceAccountKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate PickGcpServiceAccountKey() => GcpServiceAccountKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GcpServiceAccountKey' but the value was {ToString()}.");

        /// <summary>
        /// Send an access token that Claude Tag gets with a signed JWT (RFC 7523). A field left out is unchanged.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate? Oauth2JwtBearer { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate? Oauth2JwtBearer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oauth2JwtBearer))]
#endif
        public bool IsOauth2JwtBearer => Oauth2JwtBearer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauth2JwtBearer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate? value)
        {
            value = Oauth2JwtBearer;
            return IsOauth2JwtBearer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate PickOauth2JwtBearer() => Oauth2JwtBearer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2JwtBearer' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam value) => new BetaClaudeTagBundleCredentialAuthUpdate((global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam?(BetaClaudeTagBundleCredentialAuthUpdate @this) => @this.Bearer;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? value)
        {
            Bearer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthUpdate FromBearer(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? value) => new BetaClaudeTagBundleCredentialAuthUpdate(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam value) => new BetaClaudeTagBundleCredentialAuthUpdate((global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam?(BetaClaudeTagBundleCredentialAuthUpdate @this) => @this.Basic;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? value)
        {
            Basic = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthUpdate FromBasic(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? value) => new BetaClaudeTagBundleCredentialAuthUpdate(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate value) => new BetaClaudeTagBundleCredentialAuthUpdate((global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate?(BetaClaudeTagBundleCredentialAuthUpdate @this) => @this.GcpServiceAccountKey;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? value)
        {
            GcpServiceAccountKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthUpdate FromGcpServiceAccountKey(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? value) => new BetaClaudeTagBundleCredentialAuthUpdate(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate value) => new BetaClaudeTagBundleCredentialAuthUpdate((global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate?(BetaClaudeTagBundleCredentialAuthUpdate @this) => @this.Oauth2JwtBearer;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthUpdate(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate? value)
        {
            Oauth2JwtBearer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthUpdate FromOauth2JwtBearer(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate? value) => new BetaClaudeTagBundleCredentialAuthUpdate(value);

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthUpdate(
            global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType? type,
            global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? bearer,
            global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? basic,
            global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? gcpServiceAccountKey,
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate? oauth2JwtBearer
            )
        {
            Type = type;

            Bearer = bearer;
            Basic = basic;
            GcpServiceAccountKey = gcpServiceAccountKey;
            Oauth2JwtBearer = oauth2JwtBearer;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Oauth2JwtBearer as object ??
            GcpServiceAccountKey as object ??
            Basic as object ??
            Bearer as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Bearer?.ToString() ??
            Basic?.ToString() ??
            GcpServiceAccountKey?.ToString() ??
            Oauth2JwtBearer?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBearer && !IsBasic && !IsGcpServiceAccountKey && !IsOauth2JwtBearer || !IsBearer && IsBasic && !IsGcpServiceAccountKey && !IsOauth2JwtBearer || !IsBearer && !IsBasic && IsGcpServiceAccountKey && !IsOauth2JwtBearer || !IsBearer && !IsBasic && !IsGcpServiceAccountKey && IsOauth2JwtBearer;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam, TResult>? bearer = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam, TResult>? basic = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate, TResult>? gcpServiceAccountKey = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate, TResult>? oauth2JwtBearer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Bearer is { } __value0 && bearer != null)
            {
                return bearer(__value0);
            }
            else if (Basic is { } __value1 && basic != null)
            {
                return basic(__value1);
            }
            else if (GcpServiceAccountKey is { } __value2 && gcpServiceAccountKey != null)
            {
                return gcpServiceAccountKey(__value2);
            }
            else if (Oauth2JwtBearer is { } __value3 && oauth2JwtBearer != null)
            {
                return oauth2JwtBearer(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam>? bearer = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam>? basic = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate>? gcpServiceAccountKey = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate>? oauth2JwtBearer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Bearer is { } __value0)
            {
                bearer?.Invoke(__value0);
            }
            else if (Basic is { } __value1)
            {
                basic?.Invoke(__value1);
            }
            else if (GcpServiceAccountKey is { } __value2)
            {
                gcpServiceAccountKey?.Invoke(__value2);
            }
            else if (Oauth2JwtBearer is { } __value3)
            {
                oauth2JwtBearer?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam>? bearer = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam>? basic = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate>? gcpServiceAccountKey = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate>? oauth2JwtBearer = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Bearer is { } __value0)
            {
                bearer?.Invoke(__value0);
            }
            else if (Basic is { } __value1)
            {
                basic?.Invoke(__value1);
            }
            else if (GcpServiceAccountKey is { } __value2)
            {
                gcpServiceAccountKey?.Invoke(__value2);
            }
            else if (Oauth2JwtBearer is { } __value3)
            {
                oauth2JwtBearer?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Bearer,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam),
                Basic,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam),
                GcpServiceAccountKey,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate),
                Oauth2JwtBearer,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate),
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
        public bool Equals(BetaClaudeTagBundleCredentialAuthUpdate other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam?>.Default.Equals(Bearer, other.Bearer) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam?>.Default.Equals(Basic, other.Basic) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate?>.Default.Equals(GcpServiceAccountKey, other.GcpServiceAccountKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate?>.Default.Equals(Oauth2JwtBearer, other.Oauth2JwtBearer)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaClaudeTagBundleCredentialAuthUpdate obj1, BetaClaudeTagBundleCredentialAuthUpdate obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaClaudeTagBundleCredentialAuthUpdate>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaClaudeTagBundleCredentialAuthUpdate obj1, BetaClaudeTagBundleCredentialAuthUpdate obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaClaudeTagBundleCredentialAuthUpdate o && Equals(o);
        }
    }
}
