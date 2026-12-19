#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An IAM role that a session runs as, as shown in API responses.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockExecutionIdentity : global::System.IEquatable<BetaManagedAgentsBedrockExecutionIdentity>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityDiscriminatorType? Type { get; }

        /// <summary>
        /// An AWS IAM role principal as returned in API responses.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity? AwsRole { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity? AwsRole { get; }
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
            out global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity? value)
        {
            value = AwsRole;
            return IsAwsRole;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity PickAwsRole() => AwsRole is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AwsRole' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockExecutionIdentity(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity value) => new BetaManagedAgentsBedrockExecutionIdentity((global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity?(BetaManagedAgentsBedrockExecutionIdentity @this) => @this.AwsRole;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockExecutionIdentity(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity? value)
        {
            AwsRole = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockExecutionIdentity FromAwsRole(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity? value) => new BetaManagedAgentsBedrockExecutionIdentity(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockExecutionIdentity(
            global::Anthropic.BetaManagedAgentsBedrockExecutionIdentityDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity? awsRole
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
            global::System.Func<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity, TResult>? awsRole = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity>? awsRole = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity>? awsRole = null,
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
                typeof(global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity),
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
        public bool Equals(BetaManagedAgentsBedrockExecutionIdentity other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAwsRoleExecutionIdentity?>.Default.Equals(AwsRole, other.AwsRole)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockExecutionIdentity obj1, BetaManagedAgentsBedrockExecutionIdentity obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockExecutionIdentity>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockExecutionIdentity obj1, BetaManagedAgentsBedrockExecutionIdentity obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockExecutionIdentity o && Equals(o);
        }
    }
}
