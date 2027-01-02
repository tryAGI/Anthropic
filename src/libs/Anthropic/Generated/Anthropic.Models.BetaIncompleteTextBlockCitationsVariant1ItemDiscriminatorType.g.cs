
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        CharLocation,
        /// <summary>
        ///
        /// </summary>
        ContentBlockLocation,
        /// <summary>
        ///
        /// </summary>
        PageLocation,
        /// <summary>
        ///
        /// </summary>
        SearchResultLocation,
        /// <summary>
        ///
        /// </summary>
        WebSearchResultLocation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType value)
        {
            return value switch
            {
                BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.CharLocation => "char_location",
                BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.ContentBlockLocation => "content_block_location",
                BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.PageLocation => "page_location",
                BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.SearchResultLocation => "search_result_location",
                BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.WebSearchResultLocation => "web_search_result_location",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "char_location" => BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.CharLocation,
                "content_block_location" => BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.ContentBlockLocation,
                "page_location" => BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.PageLocation,
                "search_result_location" => BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.SearchResultLocation,
                "web_search_result_location" => BetaIncompleteTextBlockCitationsVariant1ItemDiscriminatorType.WebSearchResultLocation,
                _ => null,
            };
        }
    }
}