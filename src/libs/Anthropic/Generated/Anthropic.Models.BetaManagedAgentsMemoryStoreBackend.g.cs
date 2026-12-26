#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Where a memory store's memories are kept. Set on create and never changed.
    /// </summary>
    public readonly partial struct BetaManagedAgentsMemoryStoreBackend : global::System.IEquatable<BetaManagedAgentsMemoryStoreBackend>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsMemoryStoreBackendDiscriminatorType? Type { get; }

        /// <summary>
        /// The service manages the memories. You supply no S3 bucket, and nothing is mounted in the sandbox.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend? Managed { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend? Managed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Managed))]
#endif
        public bool IsManaged => Managed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickManaged(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend? value)
        {
            value = Managed;
            return IsManaged;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend PickManaged() => Managed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Managed' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsMemoryStoreBackend(global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend value) => new BetaManagedAgentsMemoryStoreBackend((global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend?(BetaManagedAgentsMemoryStoreBackend @this) => @this.Managed;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsMemoryStoreBackend(global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend? value)
        {
            Managed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsMemoryStoreBackend FromManaged(global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend? value) => new BetaManagedAgentsMemoryStoreBackend(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsMemoryStoreBackend(
            global::Anthropic.BetaManagedAgentsMemoryStoreBackendDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend? managed
            )
        {
            Type = type;

            Managed = managed;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Managed as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Managed?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsManaged;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend, TResult>? managed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Managed is { } __value0 && managed != null)
            {
                return managed(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend>? managed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Managed is { } __value0)
            {
                managed?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend>? managed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Managed is { } __value0)
            {
                managed?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Managed,
                typeof(global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend),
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
        public bool Equals(BetaManagedAgentsMemoryStoreBackend other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsManagedMemoryStoreBackend?>.Default.Equals(Managed, other.Managed)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsMemoryStoreBackend obj1, BetaManagedAgentsMemoryStoreBackend obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsMemoryStoreBackend>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsMemoryStoreBackend obj1, BetaManagedAgentsMemoryStoreBackend obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsMemoryStoreBackend o && Equals(o);
        }
    }
}
