#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// How the credential authenticates, with its secret.
    /// </summary>
    public readonly partial struct BetaClaudeTagBundleCredentialAuthParam : global::System.IEquatable<BetaClaudeTagBundleCredentialAuthParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminatorType? Type { get; }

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
        /// Send an access token that Claude Tag gets with a Google Cloud service-account key.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? GcpServiceAccountKey { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? GcpServiceAccountKey { get; }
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
            out global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? value)
        {
            value = GcpServiceAccountKey;
            return IsGcpServiceAccountKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam PickGcpServiceAccountKey() => GcpServiceAccountKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GcpServiceAccountKey' but the value was {ToString()}.");

        /// <summary>
        /// Send an access token that Claude Tag gets with a signed JWT (RFC 7523).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam? Oauth2JwtBearer { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam? Oauth2JwtBearer { get; }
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
            out global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam? value)
        {
            value = Oauth2JwtBearer;
            return IsOauth2JwtBearer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam PickOauth2JwtBearer() => Oauth2JwtBearer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2JwtBearer' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam value) => new BetaClaudeTagBundleCredentialAuthParam((global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam?(BetaClaudeTagBundleCredentialAuthParam @this) => @this.Bearer;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? value)
        {
            Bearer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthParam FromBearer(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? value) => new BetaClaudeTagBundleCredentialAuthParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam value) => new BetaClaudeTagBundleCredentialAuthParam((global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam?(BetaClaudeTagBundleCredentialAuthParam @this) => @this.Basic;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? value)
        {
            Basic = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthParam FromBasic(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? value) => new BetaClaudeTagBundleCredentialAuthParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam value) => new BetaClaudeTagBundleCredentialAuthParam((global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam?(BetaClaudeTagBundleCredentialAuthParam @this) => @this.GcpServiceAccountKey;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? value)
        {
            GcpServiceAccountKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthParam FromGcpServiceAccountKey(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? value) => new BetaClaudeTagBundleCredentialAuthParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam value) => new BetaClaudeTagBundleCredentialAuthParam((global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam?(BetaClaudeTagBundleCredentialAuthParam @this) => @this.Oauth2JwtBearer;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthParam(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam? value)
        {
            Oauth2JwtBearer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthParam FromOauth2JwtBearer(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam? value) => new BetaClaudeTagBundleCredentialAuthParam(value);

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuthParam(
            global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminatorType? type,
            global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? bearer,
            global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? basic,
            global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? gcpServiceAccountKey,
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam? oauth2JwtBearer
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
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam, TResult>? gcpServiceAccountKey = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam, TResult>? oauth2JwtBearer = null,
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

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam>? gcpServiceAccountKey = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam>? oauth2JwtBearer = null,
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
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam>? gcpServiceAccountKey = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam>? oauth2JwtBearer = null,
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
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam),
                Oauth2JwtBearer,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam),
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
        public bool Equals(BetaClaudeTagBundleCredentialAuthParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam?>.Default.Equals(Bearer, other.Bearer) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam?>.Default.Equals(Basic, other.Basic) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam?>.Default.Equals(GcpServiceAccountKey, other.GcpServiceAccountKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam?>.Default.Equals(Oauth2JwtBearer, other.Oauth2JwtBearer)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaClaudeTagBundleCredentialAuthParam obj1, BetaClaudeTagBundleCredentialAuthParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaClaudeTagBundleCredentialAuthParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaClaudeTagBundleCredentialAuthParam obj1, BetaClaudeTagBundleCredentialAuthParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaClaudeTagBundleCredentialAuthParam o && Equals(o);
        }
    }
}
