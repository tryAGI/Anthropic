
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaIpAllowlistAdminAccessDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AnyAddress,
        /// <summary>
        ///
        /// </summary>
        ListedAddressesOnly,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaIpAllowlistAdminAccessDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaIpAllowlistAdminAccessDiscriminatorType value)
        {
            return value switch
            {
                BetaIpAllowlistAdminAccessDiscriminatorType.AnyAddress => "any_address",
                BetaIpAllowlistAdminAccessDiscriminatorType.ListedAddressesOnly => "listed_addresses_only",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaIpAllowlistAdminAccessDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "any_address" => BetaIpAllowlistAdminAccessDiscriminatorType.AnyAddress,
                "listed_addresses_only" => BetaIpAllowlistAdminAccessDiscriminatorType.ListedAddressesOnly,
                _ => null,
            };
        }
    }
}