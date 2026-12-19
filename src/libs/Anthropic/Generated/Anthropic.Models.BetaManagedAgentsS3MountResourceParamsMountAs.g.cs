
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The mode the folder is mounted in each time the sandbox starts. Required, so no folder starts writable unless you ask for it. In a `read_write` folder a tool can create, replace and delete files, but cannot append to or rename them. A save that appends, renames or changes a file in place fails and can leave the file empty, so a tool should build the file elsewhere and copy it in.<br/>
    /// This is only the starting mode. Code in the sandbox may be able to mount the folder again in the other mode, and can call S3 directly as the execution role of the sandbox that `environment_id` names. That role is not the one in `execution_identity`. To keep a folder read-only, give the sandbox's execution role no write access to it.<br/>
    /// In either mode, the sandbox's execution role must be able to list and read the folder. A folder that it can write but not read can mount while it is empty, and then fail at every start with `s3_access_denied_error` once it holds a file.
    /// </summary>
    public enum BetaManagedAgentsS3MountResourceParamsMountAs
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
    public static class BetaManagedAgentsS3MountResourceParamsMountAsExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsS3MountResourceParamsMountAs value)
        {
            return value switch
            {
                BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly => "read_only",
                BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite => "read_write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsS3MountResourceParamsMountAs? ToEnum(string value)
        {
            return value switch
            {
                "read_only" => BetaManagedAgentsS3MountResourceParamsMountAs.ReadOnly,
                "read_write" => BetaManagedAgentsS3MountResourceParamsMountAs.ReadWrite,
                _ => null,
            };
        }
    }
}