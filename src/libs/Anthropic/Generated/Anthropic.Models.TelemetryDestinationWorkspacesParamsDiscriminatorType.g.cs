
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum TelemetryDestinationWorkspacesParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Exclude,
        /// <summary>
        ///
        /// </summary>
        Include,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TelemetryDestinationWorkspacesParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TelemetryDestinationWorkspacesParamsDiscriminatorType value)
        {
            return value switch
            {
                TelemetryDestinationWorkspacesParamsDiscriminatorType.All => "all",
                TelemetryDestinationWorkspacesParamsDiscriminatorType.Exclude => "exclude",
                TelemetryDestinationWorkspacesParamsDiscriminatorType.Include => "include",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TelemetryDestinationWorkspacesParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "all" => TelemetryDestinationWorkspacesParamsDiscriminatorType.All,
                "exclude" => TelemetryDestinationWorkspacesParamsDiscriminatorType.Exclude,
                "include" => TelemetryDestinationWorkspacesParamsDiscriminatorType.Include,
                _ => null,
            };
        }
    }
}