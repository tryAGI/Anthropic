
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The mode the folder is mounted in each time the sandbox starts, as set when the session was created. It does not report the folder's current mode.
    /// </summary>
    public enum BetaManagedAgentsS3MountResourceMountAs
    {
        /// <summary>
        ///
        /// </summary>
        ReadOnly,
        /// <summary>
        ///
        /// </summary>
        ReadWrite,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsS3MountResourceMountAsExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsS3MountResourceMountAs value)
        {
            return value switch
            {
                BetaManagedAgentsS3MountResourceMountAs.ReadOnly => "read_only",
                BetaManagedAgentsS3MountResourceMountAs.ReadWrite => "read_write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsS3MountResourceMountAs? ToEnum(string value)
        {
            return value switch
            {
                "read_only" => BetaManagedAgentsS3MountResourceMountAs.ReadOnly,
                "read_write" => BetaManagedAgentsS3MountResourceMountAs.ReadWrite,
                _ => null,
            };
        }
    }
}