#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A resource of a `session`, as the list of sessions on Amazon Bedrock returns it.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockSessionListItemResource : global::System.IEquatable<BetaManagedAgentsBedrockSessionListItemResource>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorType? Type { get; }

        /// <summary>
        /// A memory store attached to a `session`, as the list of sessions on Amazon Bedrock returns it: the type tag and the two IDs only. Retrieve the session to read the resource's other fields.<br/>
        /// Example: {"type":"memory_store","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1a","memory_store_id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource? MemoryStore { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource? MemoryStore { get; }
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
            out global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource? value)
        {
            value = MemoryStore;
            return IsMemoryStore;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource PickMemoryStore() => MemoryStore is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MemoryStore' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockSessionListItemResource(global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource value) => new BetaManagedAgentsBedrockSessionListItemResource((global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource?(BetaManagedAgentsBedrockSessionListItemResource @this) => @this.MemoryStore;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionListItemResource(global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource? value)
        {
            MemoryStore = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockSessionListItemResource FromMemoryStore(global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource? value) => new BetaManagedAgentsBedrockSessionListItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockSessionListItemResource(
            global::Anthropic.BetaManagedAgentsBedrockSessionListItemResourceDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource? memoryStore
            )
        {
            Type = type;

            MemoryStore = memoryStore;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            MemoryStore as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            MemoryStore?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMemoryStore;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource, TResult>? memoryStore = null,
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

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource>? memoryStore = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource>? memoryStore = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                MemoryStore,
                typeof(global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource),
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
        public bool Equals(BetaManagedAgentsBedrockSessionListItemResource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockSessionListItemMemoryStoreResource?>.Default.Equals(MemoryStore, other.MemoryStore)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockSessionListItemResource obj1, BetaManagedAgentsBedrockSessionListItemResource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockSessionListItemResource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockSessionListItemResource obj1, BetaManagedAgentsBedrockSessionListItemResource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockSessionListItemResource o && Equals(o);
        }
    }
}
