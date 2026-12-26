
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaPluginInstallationPreference
    {
        /// <summary>
        ///
        /// </summary>
        AutoInstall,
        /// <summary>
        ///
        /// </summary>
        Available,
        /// <summary>
        ///
        /// </summary>
        NotAvailable,
        /// <summary>
        ///
        /// </summary>
        Required,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaPluginInstallationPreferenceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaPluginInstallationPreference value)
        {
            return value switch
            {
                BetaPluginInstallationPreference.AutoInstall => "auto_install",
                BetaPluginInstallationPreference.Available => "available",
                BetaPluginInstallationPreference.NotAvailable => "not_available",
                BetaPluginInstallationPreference.Required => "required",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaPluginInstallationPreference? ToEnum(string value)
        {
            return value switch
            {
                "auto_install" => BetaPluginInstallationPreference.AutoInstall,
                "available" => BetaPluginInstallationPreference.Available,
                "not_available" => BetaPluginInstallationPreference.NotAvailable,
                "required" => BetaPluginInstallationPreference.Required,
                _ => null,
            };
        }
    }
}