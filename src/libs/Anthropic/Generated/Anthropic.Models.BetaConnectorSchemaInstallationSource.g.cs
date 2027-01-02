
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// `directory` when added from a directory listing, otherwise `custom`.
    /// </summary>
    public enum BetaConnectorSchemaInstallationSource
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
    public static class BetaConnectorSchemaInstallationSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorSchemaInstallationSource value)
        {
            return value switch
            {
                BetaConnectorSchemaInstallationSource.Custom => "custom",
                BetaConnectorSchemaInstallationSource.Directory => "directory",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorSchemaInstallationSource? ToEnum(string value)
        {
            return value switch
            {
                "custom" => BetaConnectorSchemaInstallationSource.Custom,
                "directory" => BetaConnectorSchemaInstallationSource.Directory,
                _ => null,
            };
        }
    }
}