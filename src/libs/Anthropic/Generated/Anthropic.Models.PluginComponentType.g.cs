
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The kind of component.
    /// </summary>
    public enum PluginComponentType
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Cli,
        /// <summary>
        ///
        /// </summary>
        Command,
        /// <summary>
        ///
        /// </summary>
        Hook,
        /// <summary>
        ///
        /// </summary>
        McpServer,
        /// <summary>
        ///
        /// </summary>
        Skill,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginComponentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginComponentType value)
        {
            return value switch
            {
                PluginComponentType.Agent => "agent",
                PluginComponentType.Cli => "cli",
                PluginComponentType.Command => "command",
                PluginComponentType.Hook => "hook",
                PluginComponentType.McpServer => "mcp_server",
                PluginComponentType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginComponentType? ToEnum(string value)
        {
            return value switch
            {
                "agent" => PluginComponentType.Agent,
                "cli" => PluginComponentType.Cli,
                "command" => PluginComponentType.Command,
                "hook" => PluginComponentType.Hook,
                "mcp_server" => PluginComponentType.McpServer,
                "skill" => PluginComponentType.Skill,
                _ => null,
            };
        }
    }
}