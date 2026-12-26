
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaPluginMarketplaceSource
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
    public static class BetaPluginMarketplaceSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaPluginMarketplaceSource value)
        {
            return value switch
            {
                BetaPluginMarketplaceSource.Directory => "directory",
                BetaPluginMarketplaceSource.Github => "github",
                BetaPluginMarketplaceSource.Gitlab => "gitlab",
                BetaPluginMarketplaceSource.Manual => "manual",
                BetaPluginMarketplaceSource.PublicGit => "public_git",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaPluginMarketplaceSource? ToEnum(string value)
        {
            return value switch
            {
                "directory" => BetaPluginMarketplaceSource.Directory,
                "github" => BetaPluginMarketplaceSource.Github,
                "gitlab" => BetaPluginMarketplaceSource.Gitlab,
                "manual" => BetaPluginMarketplaceSource.Manual,
                "public_git" => BetaPluginMarketplaceSource.PublicGit,
                _ => null,
            };
        }
    }
}