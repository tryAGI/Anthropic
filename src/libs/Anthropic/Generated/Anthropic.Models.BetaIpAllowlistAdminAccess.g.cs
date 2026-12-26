#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaIpAllowlistAdminAccess : global::System.IEquatable<BetaIpAllowlistAdminAccess>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIpAllowlistAdminAccessDiscriminatorType? Type { get; }

        /// <summary>
        /// People who manage the list may open its settings page from any address.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress? AnyAddress { get; init; }
#else
        public global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress? AnyAddress { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AnyAddress))]
#endif
        public bool IsAnyAddress => AnyAddress != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAnyAddress(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress? value)
        {
            value = AnyAddress;
            return IsAnyAddress;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress PickAnyAddress() => AnyAddress is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AnyAddress' but the value was {ToString()}.");

        /// <summary>
        /// People who manage the list must open its settings page from a listed address.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly? ListedAddressesOnly { get; init; }
#else
        public global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly? ListedAddressesOnly { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListedAddressesOnly))]
#endif
        public bool IsListedAddressesOnly => ListedAddressesOnly != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListedAddressesOnly(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly? value)
        {
            value = ListedAddressesOnly;
            return IsListedAddressesOnly;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly PickListedAddressesOnly() => ListedAddressesOnly is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListedAddressesOnly' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIpAllowlistAdminAccess(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress value) => new BetaIpAllowlistAdminAccess((global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress?(BetaIpAllowlistAdminAccess @this) => @this.AnyAddress;

        /// <summary>
        ///
        /// </summary>
        public BetaIpAllowlistAdminAccess(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress? value)
        {
            AnyAddress = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIpAllowlistAdminAccess FromAnyAddress(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress? value) => new BetaIpAllowlistAdminAccess(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIpAllowlistAdminAccess(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly value) => new BetaIpAllowlistAdminAccess((global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly?(BetaIpAllowlistAdminAccess @this) => @this.ListedAddressesOnly;

        /// <summary>
        ///
        /// </summary>
        public BetaIpAllowlistAdminAccess(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly? value)
        {
            ListedAddressesOnly = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIpAllowlistAdminAccess FromListedAddressesOnly(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly? value) => new BetaIpAllowlistAdminAccess(value);

        /// <summary>
        ///
        /// </summary>
        public BetaIpAllowlistAdminAccess(
            global::Anthropic.BetaIpAllowlistAdminAccessDiscriminatorType? type,
            global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress? anyAddress,
            global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly? listedAddressesOnly
            )
        {
            Type = type;

            AnyAddress = anyAddress;
            ListedAddressesOnly = listedAddressesOnly;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ListedAddressesOnly as object ??
            AnyAddress as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AnyAddress?.ToString() ??
            ListedAddressesOnly?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAnyAddress && !IsListedAddressesOnly || !IsAnyAddress && IsListedAddressesOnly;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress, TResult>? anyAddress = null,
            global::System.Func<global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly, TResult>? listedAddressesOnly = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AnyAddress is { } __value0 && anyAddress != null)
            {
                return anyAddress(__value0);
            }
            else if (ListedAddressesOnly is { } __value1 && listedAddressesOnly != null)
            {
                return listedAddressesOnly(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress>? anyAddress = null,

            global::System.Action<global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly>? listedAddressesOnly = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AnyAddress is { } __value0)
            {
                anyAddress?.Invoke(__value0);
            }
            else if (ListedAddressesOnly is { } __value1)
            {
                listedAddressesOnly?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress>? anyAddress = null,
            global::System.Action<global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly>? listedAddressesOnly = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AnyAddress is { } __value0)
            {
                anyAddress?.Invoke(__value0);
            }
            else if (ListedAddressesOnly is { } __value1)
            {
                listedAddressesOnly?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AnyAddress,
                typeof(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress),
                ListedAddressesOnly,
                typeof(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly),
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
        public bool Equals(BetaIpAllowlistAdminAccess other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress?>.Default.Equals(AnyAddress, other.AnyAddress) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly?>.Default.Equals(ListedAddressesOnly, other.ListedAddressesOnly)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaIpAllowlistAdminAccess obj1, BetaIpAllowlistAdminAccess obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaIpAllowlistAdminAccess>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaIpAllowlistAdminAccess obj1, BetaIpAllowlistAdminAccess obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaIpAllowlistAdminAccess o && Equals(o);
        }
    }
}
