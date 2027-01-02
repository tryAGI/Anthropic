#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An IAM role that a session runs as on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockExecutionIdentityParams : global::System.IEquatable<BetaManagedAgentsBedrockExecutionIdentityParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// An AWS IAM role principal.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams? AwsRole { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams? AwsRole { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AwsRole))]
#endif
        public bool IsAwsRole => AwsRole != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAwsRole(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams? value)
        {
            value = AwsRole;
            return IsAwsRole;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams PickAwsRole() => AwsRole is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AwsRole' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockExecutionIdentityParams(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams value) => new BetaManagedAgentsBedrockExecutionIdentityParams((global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams?(BetaManagedAgentsBedrockExecutionIdentityParams @this) => @this.AwsRole;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockExecutionIdentityParams(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams? value)
        {
            AwsRole = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockExecutionIdentityParams FromAwsRole(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams? value) => new BetaManagedAgentsBedrockExecutionIdentityParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockExecutionIdentityParams(
            global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams? awsRole
            )
        {
            Type = type;

            AwsRole = awsRole;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AwsRole as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AwsRole?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAwsRole;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams, TResult>? awsRole = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AwsRole is { } __value0 && awsRole != null)
            {
                return awsRole(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams>? awsRole = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AwsRole is { } __value0)
            {
                awsRole?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams>? awsRole = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AwsRole is { } __value0)
            {
                awsRole?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AwsRole,
                typeof(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams),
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
        public bool Equals(BetaManagedAgentsBedrockExecutionIdentityParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentityParams?>.Default.Equals(AwsRole, other.AwsRole)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockExecutionIdentityParams obj1, BetaManagedAgentsBedrockExecutionIdentityParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockExecutionIdentityParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockExecutionIdentityParams obj1, BetaManagedAgentsBedrockExecutionIdentityParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockExecutionIdentityParams o && Equals(o);
        }
    }
}
