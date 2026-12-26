
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaStorageMemberDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        External,
        /// <summary>
        ///
        /// </summary>
        Internal,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaStorageMemberDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaStorageMemberDiscriminatorType value)
        {
            return value switch
            {
                BetaStorageMemberDiscriminatorType.External => "external",
                BetaStorageMemberDiscriminatorType.Internal => "internal",
                BetaStorageMemberDiscriminatorType.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaStorageMemberDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "external" => BetaStorageMemberDiscriminatorType.External,
                "internal" => BetaStorageMemberDiscriminatorType.Internal,
                "none" => BetaStorageMemberDiscriminatorType.None,
                _ => null,
            };
        }
    }
}