
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaClaudeTagBundleDomainActionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
        /// <summary>
        ///
        /// </summary>
        Block,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaClaudeTagBundleDomainActionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaClaudeTagBundleDomainActionDiscriminatorType value)
        {
            return value switch
            {
                BetaClaudeTagBundleDomainActionDiscriminatorType.Allow => "allow",
                BetaClaudeTagBundleDomainActionDiscriminatorType.Block => "block",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaClaudeTagBundleDomainActionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "allow" => BetaClaudeTagBundleDomainActionDiscriminatorType.Allow,
                "block" => BetaClaudeTagBundleDomainActionDiscriminatorType.Block,
                _ => null,
            };
        }
    }
}