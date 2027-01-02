#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A resource of a session's sandbox on Amazon Bedrock, as returned in API responses.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockSessionResource : global::System.IEquatable<BetaManagedAgentsBedrockSessionResource>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionResourceDiscriminatorType? Type { get; }

        /// <summary>
        /// A memory store attached to an agent session on Amazon Bedrock. `name` and `description` are copied from the memory store when the session is created.<br/>
        /// Example: {"type":"memory_store","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1a","memory_store_id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd","name":"User Preferences","description":"Per-user preferences and project context.","access":"read_write","instructions":"Check the formatting preferences before you write a report.","created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource? MemoryStore { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource? MemoryStore { get; }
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
            out global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource? value)
        {
            value = MemoryStore;
            return IsMemoryStore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource PickMemoryStore() => MemoryStore is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MemoryStore' but the value was {ToString()}.");

        /// <summary>
        /// An S3 folder mounted into the session's sandbox.<br/>
        /// Example: {"type":"s3_mount","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1a","s3_uri":"s3://acme-agents/claims/2291/","region":"us-east-1","mount_path":"/mnt/claim","mount_as":"read_only","is_output":false,"description":"The documents filed with claim 2291","instructions":"Cite the file and page for every fact you take from these.","created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3MountResource? S3Mount { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3MountResource? S3Mount { get; }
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
            out global::Anthropic.BetaManagedAgentsS3MountResource? value)
        {
            value = S3Mount;
            return IsS3Mount;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3MountResource PickS3Mount() => S3Mount is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3Mount' but the value was {ToString()}.");

        /// <summary>
        /// One S3 object copied into the session's sandbox.<br/>
        /// Example: {"type":"s3_object","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1c","s3_uri":"s3://acme-agents/templates/report.xlsx","region":"us-east-1","mount_path":"/mnt/workspace/report.xlsx","description":null,"instructions":null,"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsS3ObjectResource? S3Object { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsS3ObjectResource? S3Object { get; }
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
            out global::Anthropic.BetaManagedAgentsS3ObjectResource? value)
        {
            value = S3Object;
            return IsS3Object;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsS3ObjectResource PickS3Object() => S3Object is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'S3Object' but the value was {ToString()}.");

        /// <summary>
        /// A folder or file that the session's sandbox already holds.<br/>
        /// Example: {"type":"sandbox_path","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1d","path":"/opt/reference-data","is_output":false,"description":"Rate tables for 2026","instructions":null,"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSandboxPathResource? SandboxPath { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSandboxPathResource? SandboxPath { get; }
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
            out global::Anthropic.BetaManagedAgentsSandboxPathResource? value)
        {
            value = SandboxPath;
            return IsSandboxPath;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSandboxPathResource PickSandboxPath() => SandboxPath is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SandboxPath' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource value) => new BetaManagedAgentsBedrockSessionResource((global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource?(BetaManagedAgentsBedrockSessionResource @this) => @this.MemoryStore;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource? value)
        {
            MemoryStore = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResource FromMemoryStore(global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource? value) => new BetaManagedAgentsBedrockSessionResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsS3MountResource value) => new BetaManagedAgentsBedrockSessionResource((global::Anthropic.BetaManagedAgentsS3MountResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3MountResource?(BetaManagedAgentsBedrockSessionResource @this) => @this.S3Mount;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsS3MountResource? value)
        {
            S3Mount = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResource FromS3Mount(global::Anthropic.BetaManagedAgentsS3MountResource? value) => new BetaManagedAgentsBedrockSessionResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsS3ObjectResource value) => new BetaManagedAgentsBedrockSessionResource((global::Anthropic.BetaManagedAgentsS3ObjectResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsS3ObjectResource?(BetaManagedAgentsBedrockSessionResource @this) => @this.S3Object;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsS3ObjectResource? value)
        {
            S3Object = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResource FromS3Object(global::Anthropic.BetaManagedAgentsS3ObjectResource? value) => new BetaManagedAgentsBedrockSessionResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsSandboxPathResource value) => new BetaManagedAgentsBedrockSessionResource((global::Anthropic.BetaManagedAgentsSandboxPathResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSandboxPathResource?(BetaManagedAgentsBedrockSessionResource @this) => @this.SandboxPath;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResource(global::Anthropic.BetaManagedAgentsSandboxPathResource? value)
        {
            SandboxPath = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResource FromSandboxPath(global::Anthropic.BetaManagedAgentsSandboxPathResource? value) => new BetaManagedAgentsBedrockSessionResource(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionResource(
            global::Anthropic.BetaManagedAgentsBedrockSessionResourceDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource? memoryStore,
            global::Anthropic.BetaManagedAgentsS3MountResource? s3Mount,
            global::Anthropic.BetaManagedAgentsS3ObjectResource? s3Object,
            global::Anthropic.BetaManagedAgentsSandboxPathResource? sandboxPath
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
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource, TResult>? memoryStore = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3MountResource, TResult>? s3Mount = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsS3ObjectResource, TResult>? s3Object = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSandboxPathResource, TResult>? sandboxPath = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource>? memoryStore = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountResource>? s3Mount = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsS3ObjectResource>? s3Object = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathResource>? sandboxPath = null,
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
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource>? memoryStore = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3MountResource>? s3Mount = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsS3ObjectResource>? s3Object = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSandboxPathResource>? sandboxPath = null,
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
                typeof(global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource),
                S3Mount,
                typeof(global::Anthropic.BetaManagedAgentsS3MountResource),
                S3Object,
                typeof(global::Anthropic.BetaManagedAgentsS3ObjectResource),
                SandboxPath,
                typeof(global::Anthropic.BetaManagedAgentsSandboxPathResource),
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
        public bool Equals(BetaManagedAgentsBedrockSessionResource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMemoryStoreResource?>.Default.Equals(MemoryStore, other.MemoryStore) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3MountResource?>.Default.Equals(S3Mount, other.S3Mount) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsS3ObjectResource?>.Default.Equals(S3Object, other.S3Object) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSandboxPathResource?>.Default.Equals(SandboxPath, other.SandboxPath)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockSessionResource obj1, BetaManagedAgentsBedrockSessionResource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockSessionResource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockSessionResource obj1, BetaManagedAgentsBedrockSessionResource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockSessionResource o && Equals(o);
        }
    }
}
