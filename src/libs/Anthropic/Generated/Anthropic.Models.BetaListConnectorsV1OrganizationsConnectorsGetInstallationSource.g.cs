
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource
    {
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        Directory,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaListConnectorsV1OrganizationsConnectorsGetInstallationSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource value)
        {
            return value switch
            {
                BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource.Custom => "custom",
                BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource.Directory => "directory",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource? ToEnum(string value)
        {
            return value switch
            {
                "custom" => BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource.Custom,
                "directory" => BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource.Directory,
                _ => null,
            };
        }
    }
}