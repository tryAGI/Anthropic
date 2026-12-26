
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An HTTP method.
    /// </summary>
    public enum BetaClaudeTagBundleDomainMethod
    {
        /// <summary>
        ///
        /// </summary>
        Delete,
        /// <summary>
        ///
        /// </summary>
        Get,
        /// <summary>
        ///
        /// </summary>
        Head,
        /// <summary>
        ///
        /// </summary>
        Options,
        /// <summary>
        ///
        /// </summary>
        Patch,
        /// <summary>
        ///
        /// </summary>
        Post,
        /// <summary>
        ///
        /// </summary>
        Put,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaClaudeTagBundleDomainMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaClaudeTagBundleDomainMethod value)
        {
            return value switch
            {
                BetaClaudeTagBundleDomainMethod.Delete => "DELETE",
                BetaClaudeTagBundleDomainMethod.Get => "GET",
                BetaClaudeTagBundleDomainMethod.Head => "HEAD",
                BetaClaudeTagBundleDomainMethod.Options => "OPTIONS",
                BetaClaudeTagBundleDomainMethod.Patch => "PATCH",
                BetaClaudeTagBundleDomainMethod.Post => "POST",
                BetaClaudeTagBundleDomainMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaClaudeTagBundleDomainMethod? ToEnum(string value)
        {
            return value switch
            {
                "DELETE" => BetaClaudeTagBundleDomainMethod.Delete,
                "GET" => BetaClaudeTagBundleDomainMethod.Get,
                "HEAD" => BetaClaudeTagBundleDomainMethod.Head,
                "OPTIONS" => BetaClaudeTagBundleDomainMethod.Options,
                "PATCH" => BetaClaudeTagBundleDomainMethod.Patch,
                "POST" => BetaClaudeTagBundleDomainMethod.Post,
                "PUT" => BetaClaudeTagBundleDomainMethod.Put,
                _ => null,
            };
        }
    }
}