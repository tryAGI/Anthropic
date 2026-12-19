
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginInstallationPreference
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
    public static class PluginInstallationPreferenceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginInstallationPreference value)
        {
            return value switch
            {
                PluginInstallationPreference.AutoInstall => "auto_install",
                PluginInstallationPreference.Available => "available",
                PluginInstallationPreference.NotAvailable => "not_available",
                PluginInstallationPreference.Required => "required",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginInstallationPreference? ToEnum(string value)
        {
            return value switch
            {
                "auto_install" => PluginInstallationPreference.AutoInstall,
                "available" => PluginInstallationPreference.Available,
                "not_available" => PluginInstallationPreference.NotAvailable,
                "required" => PluginInstallationPreference.Required,
                _ => null,
            };
        }
    }
}