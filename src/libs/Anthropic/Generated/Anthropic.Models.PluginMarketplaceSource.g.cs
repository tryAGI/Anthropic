
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginMarketplaceSource
    {
        /// <summary>
        ///
        /// </summary>
        Directory,
        /// <summary>
        ///
        /// </summary>
        Github,
        /// <summary>
        ///
        /// </summary>
        Gitlab,
        /// <summary>
        ///
        /// </summary>
        Manual,
        /// <summary>
        ///
        /// </summary>
        PublicGit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginMarketplaceSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginMarketplaceSource value)
        {
            return value switch
            {
                PluginMarketplaceSource.Directory => "directory",
                PluginMarketplaceSource.Github => "github",
                PluginMarketplaceSource.Gitlab => "gitlab",
                PluginMarketplaceSource.Manual => "manual",
                PluginMarketplaceSource.PublicGit => "public_git",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginMarketplaceSource? ToEnum(string value)
        {
            return value switch
            {
                "directory" => PluginMarketplaceSource.Directory,
                "github" => PluginMarketplaceSource.Github,
                "gitlab" => PluginMarketplaceSource.Gitlab,
                "manual" => PluginMarketplaceSource.Manual,
                "public_git" => PluginMarketplaceSource.PublicGit,
                _ => null,
            };
        }
    }
}