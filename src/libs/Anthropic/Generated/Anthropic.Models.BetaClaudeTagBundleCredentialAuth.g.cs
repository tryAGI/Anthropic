#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// How a credential authenticates. A response can have a type that is not listed here.
    /// </summary>
    public readonly partial struct BetaClaudeTagBundleCredentialAuth : global::System.IEquatable<BetaClaudeTagBundleCredentialAuth>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType? Type { get; }

        /// <summary>
        /// The credential sends fixed headers.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth? Bearer { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth? Bearer { get; }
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
            out global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth? value)
        {
            value = Bearer;
            return IsBearer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth PickBearer() => Bearer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Bearer' but the value was {ToString()}.");

        /// <summary>
        /// The credential sends a username and password by HTTP Basic authentication. Neither is returned.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth? Basic { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth? Basic { get; }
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
            out global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth? value)
        {
            value = Basic;
            return IsBasic;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth PickBasic() => Basic is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Basic' but the value was {ToString()}.");

        /// <summary>
        /// A credential of the type `anthropic_oidc`, which is managed in claude.ai.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth? AnthropicOidc { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth? AnthropicOidc { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AnthropicOidc))]
#endif
        public bool IsAnthropicOidc => AnthropicOidc != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAnthropicOidc(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth? value)
        {
            value = AnthropicOidc;
            return IsAnthropicOidc;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth PickAnthropicOidc() => AnthropicOidc is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AnthropicOidc' but the value was {ToString()}.");

        /// <summary>
        /// A credential of the type `aws_sigv4`, which is managed in claude.ai.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth? AwsSigv4 { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth? AwsSigv4 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AwsSigv4))]
#endif
        public bool IsAwsSigv4 => AwsSigv4 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAwsSigv4(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth? value)
        {
            value = AwsSigv4;
            return IsAwsSigv4;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth PickAwsSigv4() => AwsSigv4 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AwsSigv4' but the value was {ToString()}.");

        /// <summary>
        /// A credential of the type `body_param`, which is managed in claude.ai.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth? BodyParam { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth? BodyParam { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BodyParam))]
#endif
        public bool IsBodyParam => BodyParam != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBodyParam(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth? value)
        {
            value = BodyParam;
            return IsBodyParam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth PickBodyParam() => BodyParam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BodyParam' but the value was {ToString()}.");

        /// <summary>
        /// An access token that Claude Tag gets with a Google Cloud service-account key.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? GcpServiceAccountKey { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? GcpServiceAccountKey { get; }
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
            out global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? value)
        {
            value = GcpServiceAccountKey;
            return IsGcpServiceAccountKey;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth PickGcpServiceAccountKey() => GcpServiceAccountKey is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GcpServiceAccountKey' but the value was {ToString()}.");

        /// <summary>
        /// A credential of the type `mcp_oauth`, which is managed in claude.ai.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth? McpOauth { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth? McpOauth { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpOauth))]
#endif
        public bool IsMcpOauth => McpOauth != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpOauth(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth? value)
        {
            value = McpOauth;
            return IsMcpOauth;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth PickMcpOauth() => McpOauth is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpOauth' but the value was {ToString()}.");

        /// <summary>
        /// A credential of the type `oauth2_authorization_code`, which is managed in claude.ai.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth? Oauth2AuthorizationCode { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth? Oauth2AuthorizationCode { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oauth2AuthorizationCode))]
#endif
        public bool IsOauth2AuthorizationCode => Oauth2AuthorizationCode != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauth2AuthorizationCode(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth? value)
        {
            value = Oauth2AuthorizationCode;
            return IsOauth2AuthorizationCode;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth PickOauth2AuthorizationCode() => Oauth2AuthorizationCode is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2AuthorizationCode' but the value was {ToString()}.");

        /// <summary>
        /// A credential of the type `oauth2_client_credentials`, which is managed in claude.ai.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth? Oauth2ClientCredentials { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth? Oauth2ClientCredentials { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Oauth2ClientCredentials))]
#endif
        public bool IsOauth2ClientCredentials => Oauth2ClientCredentials != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOauth2ClientCredentials(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth? value)
        {
            value = Oauth2ClientCredentials;
            return IsOauth2ClientCredentials;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth PickOauth2ClientCredentials() => Oauth2ClientCredentials is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2ClientCredentials' but the value was {ToString()}.");

        /// <summary>
        /// An access token that Claude Tag gets with a signed JWT (RFC 7523).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth? Oauth2JwtBearer { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth? Oauth2JwtBearer { get; }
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
            out global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth? value)
        {
            value = Oauth2JwtBearer;
            return IsOauth2JwtBearer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth PickOauth2JwtBearer() => Oauth2JwtBearer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Oauth2JwtBearer' but the value was {ToString()}.");

        /// <summary>
        /// A credential of the type `gcp_iap`, which is managed in claude.ai.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth? GcpIap { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth? GcpIap { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GcpIap))]
#endif
        public bool IsGcpIap => GcpIap != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGcpIap(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth? value)
        {
            value = GcpIap;
            return IsGcpIap;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth PickGcpIap() => GcpIap is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GcpIap' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.Bearer;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth? value)
        {
            Bearer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromBearer(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.Basic;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth? value)
        {
            Basic = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromBasic(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.AnthropicOidc;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth? value)
        {
            AnthropicOidc = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromAnthropicOidc(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth?(BetaClaudeTagBundleCredentialAuth @this) => @this.AwsSigv4;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth? value)
        {
            AwsSigv4 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromAwsSigv4(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.BodyParam;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth? value)
        {
            BodyParam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromBodyParam(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.GcpServiceAccountKey;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? value)
        {
            GcpServiceAccountKey = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromGcpServiceAccountKey(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.McpOauth;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth? value)
        {
            McpOauth = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromMcpOauth(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.Oauth2AuthorizationCode;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth? value)
        {
            Oauth2AuthorizationCode = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromOauth2AuthorizationCode(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.Oauth2ClientCredentials;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth? value)
        {
            Oauth2ClientCredentials = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromOauth2ClientCredentials(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.Oauth2JwtBearer;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth? value)
        {
            Oauth2JwtBearer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromOauth2JwtBearer(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth value) => new BetaClaudeTagBundleCredentialAuth((global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth?(BetaClaudeTagBundleCredentialAuth @this) => @this.GcpIap;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth? value)
        {
            GcpIap = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuth FromGcpIap(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth? value) => new BetaClaudeTagBundleCredentialAuth(value);

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleCredentialAuth(
            global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType? type,
            global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth? bearer,
            global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth? basic,
            global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth? anthropicOidc,
            global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth? awsSigv4,
            global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth? bodyParam,
            global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? gcpServiceAccountKey,
            global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth? mcpOauth,
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth? oauth2AuthorizationCode,
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth? oauth2ClientCredentials,
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth? oauth2JwtBearer,
            global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth? gcpIap
            )
        {
            Type = type;

            Bearer = bearer;
            Basic = basic;
            AnthropicOidc = anthropicOidc;
            AwsSigv4 = awsSigv4;
            BodyParam = bodyParam;
            GcpServiceAccountKey = gcpServiceAccountKey;
            McpOauth = mcpOauth;
            Oauth2AuthorizationCode = oauth2AuthorizationCode;
            Oauth2ClientCredentials = oauth2ClientCredentials;
            Oauth2JwtBearer = oauth2JwtBearer;
            GcpIap = gcpIap;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            GcpIap as object ??
            Oauth2JwtBearer as object ??
            Oauth2ClientCredentials as object ??
            Oauth2AuthorizationCode as object ??
            McpOauth as object ??
            GcpServiceAccountKey as object ??
            BodyParam as object ??
            AwsSigv4 as object ??
            AnthropicOidc as object ??
            Basic as object ??
            Bearer as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Bearer?.ToString() ??
            Basic?.ToString() ??
            AnthropicOidc?.ToString() ??
            AwsSigv4?.ToString() ??
            BodyParam?.ToString() ??
            GcpServiceAccountKey?.ToString() ??
            McpOauth?.ToString() ??
            Oauth2AuthorizationCode?.ToString() ??
            Oauth2ClientCredentials?.ToString() ??
            Oauth2JwtBearer?.ToString() ??
            GcpIap?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && IsOauth2ClientCredentials && !IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && IsOauth2JwtBearer && !IsGcpIap || !IsBearer && !IsBasic && !IsAnthropicOidc && !IsAwsSigv4 && !IsBodyParam && !IsGcpServiceAccountKey && !IsMcpOauth && !IsOauth2AuthorizationCode && !IsOauth2ClientCredentials && !IsOauth2JwtBearer && IsGcpIap;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth, TResult>? bearer = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth, TResult>? basic = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth, TResult>? anthropicOidc = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth, TResult>? awsSigv4 = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth, TResult>? bodyParam = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth, TResult>? gcpServiceAccountKey = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth, TResult>? mcpOauth = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth, TResult>? oauth2AuthorizationCode = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth, TResult>? oauth2ClientCredentials = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth, TResult>? oauth2JwtBearer = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth, TResult>? gcpIap = null,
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
            else if (AnthropicOidc is { } __value2 && anthropicOidc != null)
            {
                return anthropicOidc(__value2);
            }
            else if (AwsSigv4 is { } __value3 && awsSigv4 != null)
            {
                return awsSigv4(__value3);
            }
            else if (BodyParam is { } __value4 && bodyParam != null)
            {
                return bodyParam(__value4);
            }
            else if (GcpServiceAccountKey is { } __value5 && gcpServiceAccountKey != null)
            {
                return gcpServiceAccountKey(__value5);
            }
            else if (McpOauth is { } __value6 && mcpOauth != null)
            {
                return mcpOauth(__value6);
            }
            else if (Oauth2AuthorizationCode is { } __value7 && oauth2AuthorizationCode != null)
            {
                return oauth2AuthorizationCode(__value7);
            }
            else if (Oauth2ClientCredentials is { } __value8 && oauth2ClientCredentials != null)
            {
                return oauth2ClientCredentials(__value8);
            }
            else if (Oauth2JwtBearer is { } __value9 && oauth2JwtBearer != null)
            {
                return oauth2JwtBearer(__value9);
            }
            else if (GcpIap is { } __value10 && gcpIap != null)
            {
                return gcpIap(__value10);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth>? bearer = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth>? basic = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth>? anthropicOidc = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth>? awsSigv4 = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth>? bodyParam = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth>? gcpServiceAccountKey = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth>? mcpOauth = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth>? oauth2AuthorizationCode = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth>? oauth2ClientCredentials = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth>? oauth2JwtBearer = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth>? gcpIap = null,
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
            else if (AnthropicOidc is { } __value2)
            {
                anthropicOidc?.Invoke(__value2);
            }
            else if (AwsSigv4 is { } __value3)
            {
                awsSigv4?.Invoke(__value3);
            }
            else if (BodyParam is { } __value4)
            {
                bodyParam?.Invoke(__value4);
            }
            else if (GcpServiceAccountKey is { } __value5)
            {
                gcpServiceAccountKey?.Invoke(__value5);
            }
            else if (McpOauth is { } __value6)
            {
                mcpOauth?.Invoke(__value6);
            }
            else if (Oauth2AuthorizationCode is { } __value7)
            {
                oauth2AuthorizationCode?.Invoke(__value7);
            }
            else if (Oauth2ClientCredentials is { } __value8)
            {
                oauth2ClientCredentials?.Invoke(__value8);
            }
            else if (Oauth2JwtBearer is { } __value9)
            {
                oauth2JwtBearer?.Invoke(__value9);
            }
            else if (GcpIap is { } __value10)
            {
                gcpIap?.Invoke(__value10);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth>? bearer = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth>? basic = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth>? anthropicOidc = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth>? awsSigv4 = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth>? bodyParam = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth>? gcpServiceAccountKey = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth>? mcpOauth = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth>? oauth2AuthorizationCode = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth>? oauth2ClientCredentials = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth>? oauth2JwtBearer = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth>? gcpIap = null,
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
            else if (AnthropicOidc is { } __value2)
            {
                anthropicOidc?.Invoke(__value2);
            }
            else if (AwsSigv4 is { } __value3)
            {
                awsSigv4?.Invoke(__value3);
            }
            else if (BodyParam is { } __value4)
            {
                bodyParam?.Invoke(__value4);
            }
            else if (GcpServiceAccountKey is { } __value5)
            {
                gcpServiceAccountKey?.Invoke(__value5);
            }
            else if (McpOauth is { } __value6)
            {
                mcpOauth?.Invoke(__value6);
            }
            else if (Oauth2AuthorizationCode is { } __value7)
            {
                oauth2AuthorizationCode?.Invoke(__value7);
            }
            else if (Oauth2ClientCredentials is { } __value8)
            {
                oauth2ClientCredentials?.Invoke(__value8);
            }
            else if (Oauth2JwtBearer is { } __value9)
            {
                oauth2JwtBearer?.Invoke(__value9);
            }
            else if (GcpIap is { } __value10)
            {
                gcpIap?.Invoke(__value10);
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
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth),
                Basic,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth),
                AnthropicOidc,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth),
                AwsSigv4,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth),
                BodyParam,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth),
                GcpServiceAccountKey,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth),
                McpOauth,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth),
                Oauth2AuthorizationCode,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth),
                Oauth2ClientCredentials,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth),
                Oauth2JwtBearer,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth),
                GcpIap,
                typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth),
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
        public bool Equals(BetaClaudeTagBundleCredentialAuth other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth?>.Default.Equals(Bearer, other.Bearer) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth?>.Default.Equals(Basic, other.Basic) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth?>.Default.Equals(AnthropicOidc, other.AnthropicOidc) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth?>.Default.Equals(AwsSigv4, other.AwsSigv4) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth?>.Default.Equals(BodyParam, other.BodyParam) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth?>.Default.Equals(GcpServiceAccountKey, other.GcpServiceAccountKey) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth?>.Default.Equals(McpOauth, other.McpOauth) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth?>.Default.Equals(Oauth2AuthorizationCode, other.Oauth2AuthorizationCode) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth?>.Default.Equals(Oauth2ClientCredentials, other.Oauth2ClientCredentials) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth?>.Default.Equals(Oauth2JwtBearer, other.Oauth2JwtBearer) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth?>.Default.Equals(GcpIap, other.GcpIap)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaClaudeTagBundleCredentialAuth obj1, BetaClaudeTagBundleCredentialAuth obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaClaudeTagBundleCredentialAuth>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaClaudeTagBundleCredentialAuth obj1, BetaClaudeTagBundleCredentialAuth obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaClaudeTagBundleCredentialAuth o && Equals(o);
        }
    }
}
