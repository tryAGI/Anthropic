#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A folder of skills for the session's sandbox, as returned in API responses.
    /// </summary>
    public readonly partial struct BetaManagedAgentsSandboxSkill : global::System.IEquatable<BetaManagedAgentsSandboxSkill>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSandboxSkillDiscriminatorType? Type { get; }

        /// <summary>
        /// A folder in the session's sandbox that contains skills, as returned in API responses.<br/>
        /// Example: {"type":"sandbox_path","path":"/workspace/skills"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSandboxPathSkill? SandboxPath { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSandboxPathSkill? SandboxPath { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SandboxPath))]
#endif
        public bool IsSandboxPath => SandboxPath != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSandboxPath(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSandboxPathSkill? value)
        {
            value = SandboxPath;
            return IsSandboxPath;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSandboxPathSkill PickSandboxPath() => SandboxPath is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SandboxPath' but the value was {ToString()}.");

        /// <summary>
        /// An S3 folder that contains skills, as returned in API responses.<br/>
        /// Example: {"type":"s3_mount","s3_uri":"s3://acme-agents/skills/claims/","region":"us-east-1","mount_path":"/mnt/team-skills"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3MountSkill? S3Mount { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3MountSkill? S3Mount { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(S3Mount))]
#endif
        public bool IsS3Mount => S3Mount != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickS3Mount(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsS3MountSkill? value)
        {
            value = S3Mount;
            return IsS3Mount;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3MountSkill PickS3Mount() => S3Mount is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3Mount' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSandboxSkill(global::Anthropic.BetaManagedAgentsSandboxPathSkill value) => new BetaManagedAgentsSandboxSkill((global::Anthropic.BetaManagedAgentsSandboxPathSkill?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSandboxPathSkill?(BetaManagedAgentsSandboxSkill @this) => @this.SandboxPath;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSandboxSkill(global::Anthropic.BetaManagedAgentsSandboxPathSkill? value)
        {
            SandboxPath = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSandboxSkill FromSandboxPath(global::Anthropic.BetaManagedAgentsSandboxPathSkill? value) => new BetaManagedAgentsSandboxSkill(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSandboxSkill(global::Anthropic.BetaManagedAgentsS3MountSkill value) => new BetaManagedAgentsSandboxSkill((global::Anthropic.BetaManagedAgentsS3MountSkill?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3MountSkill?(BetaManagedAgentsSandboxSkill @this) => @this.S3Mount;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSandboxSkill(global::Anthropic.BetaManagedAgentsS3MountSkill? value)
        {
            S3Mount = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSandboxSkill FromS3Mount(global::Anthropic.BetaManagedAgentsS3MountSkill? value) => new BetaManagedAgentsSandboxSkill(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSandboxSkill(
            global::Anthropic.BetaManagedAgentsSandboxSkillDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsSandboxPathSkill? sandboxPath,
            global::Anthropic.BetaManagedAgentsS3MountSkill? s3Mount
            )
        {
            Type = type;

            SandboxPath = sandboxPath;
            S3Mount = s3Mount;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            S3Mount as object ??
            SandboxPath as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SandboxPath?.ToString() ??
            S3Mount?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSandboxPath && !IsS3Mount || !IsSandboxPath && IsS3Mount;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsSandboxPathSkill, TResult>? sandboxPath = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3MountSkill, TResult>? s3Mount = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SandboxPath is { } __value0 && sandboxPath != null)
            {
                return sandboxPath(__value0);
            }
            else if (S3Mount is { } __value1 && s3Mount != null)
            {
                return s3Mount(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathSkill>? sandboxPath = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountSkill>? s3Mount = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SandboxPath is { } __value0)
            {
                sandboxPath?.Invoke(__value0);
            }
            else if (S3Mount is { } __value1)
            {
                s3Mount?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathSkill>? sandboxPath = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountSkill>? s3Mount = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SandboxPath is { } __value0)
            {
                sandboxPath?.Invoke(__value0);
            }
            else if (S3Mount is { } __value1)
            {
                s3Mount?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SandboxPath,
                typeof(global::Anthropic.BetaManagedAgentsSandboxPathSkill),
                S3Mount,
                typeof(global::Anthropic.BetaManagedAgentsS3MountSkill),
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
        public bool Equals(BetaManagedAgentsSandboxSkill other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSandboxPathSkill?>.Default.Equals(SandboxPath, other.SandboxPath) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3MountSkill?>.Default.Equals(S3Mount, other.S3Mount)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsSandboxSkill obj1, BetaManagedAgentsSandboxSkill obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsSandboxSkill>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsSandboxSkill obj1, BetaManagedAgentsSandboxSkill obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsSandboxSkill o && Equals(o);
        }
    }
}
