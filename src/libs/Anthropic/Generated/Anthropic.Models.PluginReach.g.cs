
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginReach
    {
        /// <summary>
        ///
        /// </summary>
        Contained,
        /// <summary>
        ///
        /// </summary>
        Privileged,
        /// <summary>
        ///
        /// </summary>
        Remote,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginReachExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginReach value)
        {
            return value switch
            {
                PluginReach.Contained => "contained",
                PluginReach.Privileged => "privileged",
                PluginReach.Remote => "remote",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginReach? ToEnum(string value)
        {
            return value switch
            {
                "contained" => PluginReach.Contained,
                "privileged" => PluginReach.Privileged,
                "remote" => PluginReach.Remote,
                _ => null,
            };
        }
    }
}