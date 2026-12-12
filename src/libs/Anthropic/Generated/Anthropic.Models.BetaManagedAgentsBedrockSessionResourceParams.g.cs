#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A resource for a session's sandbox on Amazon Bedrock. With any type but `memory_store`, the session's agent must have the `read` tool enabled, or the create-session request fails with a 400 error.<br/>
    /// Example: {"type":"s3_mount","s3_uri":"s3://acme-agents/outputs/{session_id}/","region":"us-east-1","mount_path":"/mnt/outputs","mount_as":"read_write","is_output":true,"description":"The finished claim report"}
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockSessionResourceParams : global::System.IEquatable<BetaManagedAgentsBedrockSessionResourceParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// Parameters for attaching a memory store to an agent session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam? MemoryStore { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam? MemoryStore { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MemoryStore))]
#endif
        public bool IsMemoryStore => MemoryStore != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMemoryStore(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam? value)
        {
            value = MemoryStore;
            return IsMemoryStore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam PickMemoryStore() => MemoryStore is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MemoryStore' but the value was {ToString()}.");

        /// <summary>
        /// An S3 folder to mount into the session's sandbox. It is mounted each time the sandbox starts. S3 folders and files must be turned on for your account (ask your AWS contact), or the create-session request fails with a 400 error. The session's `environment_id` must name an AgentCore Runtime on platform version V2, or an endpoint of one, and that runtime's image must be able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows how to build one). Otherwise the create-session request fails with a 400 error, or every start of the sandbox fails with `s3_mount_error`. The session's agent must have the `read` tool enabled.<br/>
        /// Example: {"type":"s3_mount","s3_uri":"s3://acme-agents/claims/2291/","region":"us-east-1","mount_path":"/mnt/claim","mount_as":"read_only","description":"The documents filed with claim 2291","instructions":"Cite the file and page for every fact you take from these."}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3MountResourceParams? S3Mount { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3MountResourceParams? S3Mount { get; }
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
            out global::Anthropic.BetaManagedAgentsS3MountResourceParams? value)
        {
            value = S3Mount;
            return IsS3Mount;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3MountResourceParams PickS3Mount() => S3Mount is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3Mount' but the value was {ToString()}.");

        /// <summary>
        /// One S3 object to copy into the session's sandbox. It is copied when the sandbox first starts, and again at a later start only if the copy is gone. To keep a changed file, have the agent save it in an `s3_mount` folder mounted `read_write`. An object can be up to 100 MB, and the objects of one session up to 250 MB in all, where 1 MB is 1,000,000 bytes. S3 folders and files must be turned on for your account (ask your AWS contact), or the create-session request fails with a 400 error. The session's `environment_id` must name an AgentCore Runtime on platform version V2, or an endpoint of one, and that runtime's image must be able to mount S3 folders (the Claude Managed Agents for Amazon Bedrock guide shows how to build one). Otherwise the create-session request fails with a 400 error, or every start of the sandbox fails with `s3_copy_error`. The session's agent must have the `read` tool enabled. The runtime's execution role must be able to read the object. That role is not the one in `execution_identity`.<br/>
        /// Example: {"type":"s3_object","s3_uri":"s3://acme-agents/templates/report.xlsx","region":"us-east-1","mount_path":"/mnt/workspace/report.xlsx"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3ObjectResourceParams? S3Object { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3ObjectResourceParams? S3Object { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(S3Object))]
#endif
        public bool IsS3Object => S3Object != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickS3Object(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsS3ObjectResourceParams? value)
        {
            value = S3Object;
            return IsS3Object;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3ObjectResourceParams PickS3Object() => S3Object is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3Object' but the value was {ToString()}.");

        /// <summary>
        /// A folder or file that the session's sandbox already holds. Nothing is mounted, and the path is not checked to exist. The session's agent must have the `read` tool enabled.<br/>
        /// Example: {"type":"sandbox_path","path":"/opt/reference-data","description":"Rate tables for 2026"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSandboxPathResourceParams? SandboxPath { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSandboxPathResourceParams? SandboxPath { get; }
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
            out global::Anthropic.BetaManagedAgentsSandboxPathResourceParams? value)
        {
            value = SandboxPath;
            return IsSandboxPath;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSandboxPathResourceParams PickSandboxPath() => SandboxPath is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SandboxPath' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam value) => new BetaManagedAgentsBedrockSessionResourceParams((global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam?(BetaManagedAgentsBedrockSessionResourceParams @this) => @this.MemoryStore;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam? value)
        {
            MemoryStore = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResourceParams FromMemoryStore(global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam? value) => new BetaManagedAgentsBedrockSessionResourceParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsS3MountResourceParams value) => new BetaManagedAgentsBedrockSessionResourceParams((global::Anthropic.BetaManagedAgentsS3MountResourceParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3MountResourceParams?(BetaManagedAgentsBedrockSessionResourceParams @this) => @this.S3Mount;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsS3MountResourceParams? value)
        {
            S3Mount = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResourceParams FromS3Mount(global::Anthropic.BetaManagedAgentsS3MountResourceParams? value) => new BetaManagedAgentsBedrockSessionResourceParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsS3ObjectResourceParams value) => new BetaManagedAgentsBedrockSessionResourceParams((global::Anthropic.BetaManagedAgentsS3ObjectResourceParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3ObjectResourceParams?(BetaManagedAgentsBedrockSessionResourceParams @this) => @this.S3Object;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsS3ObjectResourceParams? value)
        {
            S3Object = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResourceParams FromS3Object(global::Anthropic.BetaManagedAgentsS3ObjectResourceParams? value) => new BetaManagedAgentsBedrockSessionResourceParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsSandboxPathResourceParams value) => new BetaManagedAgentsBedrockSessionResourceParams((global::Anthropic.BetaManagedAgentsSandboxPathResourceParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSandboxPathResourceParams?(BetaManagedAgentsBedrockSessionResourceParams @this) => @this.SandboxPath;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResourceParams(global::Anthropic.BetaManagedAgentsSandboxPathResourceParams? value)
        {
            SandboxPath = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResourceParams FromSandboxPath(global::Anthropic.BetaManagedAgentsSandboxPathResourceParams? value) => new BetaManagedAgentsBedrockSessionResourceParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResourceParams(
            global::Anthropic.BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam? memoryStore,
            global::Anthropic.BetaManagedAgentsS3MountResourceParams? s3Mount,
            global::Anthropic.BetaManagedAgentsS3ObjectResourceParams? s3Object,
            global::Anthropic.BetaManagedAgentsSandboxPathResourceParams? sandboxPath
            )
        {
            Type = type;

            MemoryStore = memoryStore;
            S3Mount = s3Mount;
            S3Object = s3Object;
            SandboxPath = sandboxPath;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SandboxPath as object ??
            S3Object as object ??
            S3Mount as object ??
            MemoryStore as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            MemoryStore?.ToString() ??
            S3Mount?.ToString() ??
            S3Object?.ToString() ??
            SandboxPath?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMemoryStore && !IsS3Mount && !IsS3Object && !IsSandboxPath || !IsMemoryStore && IsS3Mount && !IsS3Object && !IsSandboxPath || !IsMemoryStore && !IsS3Mount && IsS3Object && !IsSandboxPath || !IsMemoryStore && !IsS3Mount && !IsS3Object && IsSandboxPath;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam, TResult>? memoryStore = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3MountResourceParams, TResult>? s3Mount = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3ObjectResourceParams, TResult>? s3Object = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSandboxPathResourceParams, TResult>? sandboxPath = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (MemoryStore is { } __value0 && memoryStore != null)
            {
                return memoryStore(__value0);
            }
            else if (S3Mount is { } __value1 && s3Mount != null)
            {
                return s3Mount(__value1);
            }
            else if (S3Object is { } __value2 && s3Object != null)
            {
                return s3Object(__value2);
            }
            else if (SandboxPath is { } __value3 && sandboxPath != null)
            {
                return sandboxPath(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam>? memoryStore = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountResourceParams>? s3Mount = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3ObjectResourceParams>? s3Object = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathResourceParams>? sandboxPath = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (MemoryStore is { } __value0)
            {
                memoryStore?.Invoke(__value0);
            }
            else if (S3Mount is { } __value1)
            {
                s3Mount?.Invoke(__value1);
            }
            else if (S3Object is { } __value2)
            {
                s3Object?.Invoke(__value2);
            }
            else if (SandboxPath is { } __value3)
            {
                sandboxPath?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam>? memoryStore = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountResourceParams>? s3Mount = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3ObjectResourceParams>? s3Object = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathResourceParams>? sandboxPath = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (MemoryStore is { } __value0)
            {
                memoryStore?.Invoke(__value0);
            }
            else if (S3Mount is { } __value1)
            {
                s3Mount?.Invoke(__value1);
            }
            else if (S3Object is { } __value2)
            {
                s3Object?.Invoke(__value2);
            }
            else if (SandboxPath is { } __value3)
            {
                sandboxPath?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                MemoryStore,
                typeof(global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam),
                S3Mount,
                typeof(global::Anthropic.BetaManagedAgentsS3MountResourceParams),
                S3Object,
                typeof(global::Anthropic.BetaManagedAgentsS3ObjectResourceParams),
                SandboxPath,
                typeof(global::Anthropic.BetaManagedAgentsSandboxPathResourceParams),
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
        public bool Equals(BetaManagedAgentsBedrockSessionResourceParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsMemoryStoreResourceParam?>.Default.Equals(MemoryStore, other.MemoryStore) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3MountResourceParams?>.Default.Equals(S3Mount, other.S3Mount) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3ObjectResourceParams?>.Default.Equals(S3Object, other.S3Object) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSandboxPathResourceParams?>.Default.Equals(SandboxPath, other.SandboxPath)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockSessionResourceParams obj1, BetaManagedAgentsBedrockSessionResourceParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockSessionResourceParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockSessionResourceParams obj1, BetaManagedAgentsBedrockSessionResourceParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockSessionResourceParams o && Equals(o);
        }
    }
}
