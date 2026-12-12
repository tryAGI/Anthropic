#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A folder of skills for the session's sandbox. If the folder holds a `SKILL.md` file, it is one skill. Otherwise, each direct subfolder that holds a `SKILL.md` file is a skill. The model gets a list of the skills only if the session's agent has the `bash` tool enabled. The service runs a fixed command in the sandbox to make the list, and it never asks the client to confirm that command. If the `bash` tool's permission policy is `auto`, the list can be missing. Only the settings on the session's agent count, and they apply to every agent in that agent's `multiagent` roster. The list can also be missing when the sandbox is slow to start, or when those settings change to allow it only after the session's first model request. Without the list of skills, the model gets only the folder's path, and it must find the skills itself.
    /// </summary>
    public readonly partial struct BetaManagedAgentsSandboxSkillParams : global::System.IEquatable<BetaManagedAgentsSandboxSkillParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSandboxSkillParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// A folder in the session's sandbox that contains skills. The session's agent must have the `read` tool enabled.<br/>
        /// Example: {"type":"sandbox_path","path":"/workspace/skills"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSandboxPathSkillParams? SandboxPath { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSandboxPathSkillParams? SandboxPath { get; }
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
            out global::Anthropic.BetaManagedAgentsSandboxPathSkillParams? value)
        {
            value = SandboxPath;
            return IsSandboxPath;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSandboxPathSkillParams PickSandboxPath() => SandboxPath is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SandboxPath' but the value was {ToString()}.");

        /// <summary>
        /// An S3 folder that contains skills. It is mounted read-only at `mount_path` each time the session's sandbox starts. S3 folders and files must be turned on for your account (ask your AWS contact), or any request that names this entry fails with a 400 error. The session's `environment_id` must name an AgentCore Runtime on platform version V2, or an endpoint of one, and that runtime's image must be able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows how to build one). Otherwise the create-session request fails with a 400 error, or every start of the sandbox fails with `s3_mount_error`. The session's agent must have the `read` tool enabled. The runtime's execution role must be able to list and read the folder. That role is not the one in `execution_identity`.<br/>
        /// Example: {"type":"s3_mount","s3_uri":"s3://acme-agents/skills/claims/","region":"us-east-1","mount_path":"/mnt/team-skills"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3MountSkillParams? S3Mount { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3MountSkillParams? S3Mount { get; }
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
            out global::Anthropic.BetaManagedAgentsS3MountSkillParams? value)
        {
            value = S3Mount;
            return IsS3Mount;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3MountSkillParams PickS3Mount() => S3Mount is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3Mount' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSandboxSkillParams(global::Anthropic.BetaManagedAgentsSandboxPathSkillParams value) => new BetaManagedAgentsSandboxSkillParams((global::Anthropic.BetaManagedAgentsSandboxPathSkillParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSandboxPathSkillParams?(BetaManagedAgentsSandboxSkillParams @this) => @this.SandboxPath;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSandboxSkillParams(global::Anthropic.BetaManagedAgentsSandboxPathSkillParams? value)
        {
            SandboxPath = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSandboxSkillParams FromSandboxPath(global::Anthropic.BetaManagedAgentsSandboxPathSkillParams? value) => new BetaManagedAgentsSandboxSkillParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSandboxSkillParams(global::Anthropic.BetaManagedAgentsS3MountSkillParams value) => new BetaManagedAgentsSandboxSkillParams((global::Anthropic.BetaManagedAgentsS3MountSkillParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3MountSkillParams?(BetaManagedAgentsSandboxSkillParams @this) => @this.S3Mount;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSandboxSkillParams(global::Anthropic.BetaManagedAgentsS3MountSkillParams? value)
        {
            S3Mount = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSandboxSkillParams FromS3Mount(global::Anthropic.BetaManagedAgentsS3MountSkillParams? value) => new BetaManagedAgentsSandboxSkillParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSandboxSkillParams(
            global::Anthropic.BetaManagedAgentsSandboxSkillParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsSandboxPathSkillParams? sandboxPath,
            global::Anthropic.BetaManagedAgentsS3MountSkillParams? s3Mount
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
            global::System.Func<global::Anthropic.BetaManagedAgentsSandboxPathSkillParams, TResult>? sandboxPath = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3MountSkillParams, TResult>? s3Mount = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathSkillParams>? sandboxPath = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountSkillParams>? s3Mount = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathSkillParams>? sandboxPath = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountSkillParams>? s3Mount = null,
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
                typeof(global::Anthropic.BetaManagedAgentsSandboxPathSkillParams),
                S3Mount,
                typeof(global::Anthropic.BetaManagedAgentsS3MountSkillParams),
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
        public bool Equals(BetaManagedAgentsSandboxSkillParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSandboxPathSkillParams?>.Default.Equals(SandboxPath, other.SandboxPath) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3MountSkillParams?>.Default.Equals(S3Mount, other.S3Mount)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsSandboxSkillParams obj1, BetaManagedAgentsSandboxSkillParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsSandboxSkillParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsSandboxSkillParams obj1, BetaManagedAgentsSandboxSkillParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsSandboxSkillParams o && Equals(o);
        }
    }
}
