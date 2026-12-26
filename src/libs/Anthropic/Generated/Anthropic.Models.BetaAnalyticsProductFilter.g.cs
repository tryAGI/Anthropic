
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Publicly documented product surfaces. `claude-tag` is Claude Tag, the Claude product in Slack. `chat_cowork_unified` is Chat and Cowork unified, Cowork's features inside claude.ai chat: chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
    /// </summary>
    public enum BetaAnalyticsProductFilter
    {
        /// <summary>
        /// chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
        /// </summary>
        Chat,
        /// <summary>
        /// chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
        /// </summary>
        ChatCoworkUnified,
        /// <summary>
        /// chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
        /// </summary>
        ClaudeTag,
        /// <summary>
        /// chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
        /// </summary>
        ClaudeCode,
        /// <summary>
        ///
        /// </summary>
        ClaudeDesign,
        /// <summary>
        ///
        /// </summary>
        ClaudeInChrome,
        /// <summary>
        /// chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
        /// </summary>
        ClaudeMeetings,
        /// <summary>
        /// chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
        /// </summary>
        Cowork,
        /// <summary>
        ///
        /// </summary>
        OfficeAgent,
        /// <summary>
        /// chat and Cowork usage by a member who has it turned on is reported under this value instead of `chat` or `cowork`. It is accepted as a filter only where Chat and Cowork unified is available. `claude_meetings` is work that Claude Meetings runs for the organization rather than for a user account. Some of that work is reported under `claude_code` instead, including work from before the organization's reports began to show `claude_meetings`. Other Claude Meetings usage, such as Claude using a member's connectors in a meeting, is reported as a member's own usage and not under `claude_meetings`. `science` is Claude Science. Use of the Claude Science plugin in chat and Cowork can be reported under `chat`, `cowork`, or `chat_cowork_unified` instead.
        /// </summary>
        Science,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaAnalyticsProductFilterExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaAnalyticsProductFilter value)
        {
            return value switch
            {
                BetaAnalyticsProductFilter.Chat => "chat",
                BetaAnalyticsProductFilter.ChatCoworkUnified => "chat_cowork_unified",
                BetaAnalyticsProductFilter.ClaudeTag => "claude-tag",
                BetaAnalyticsProductFilter.ClaudeCode => "claude_code",
                BetaAnalyticsProductFilter.ClaudeDesign => "claude_design",
                BetaAnalyticsProductFilter.ClaudeInChrome => "claude_in_chrome",
                BetaAnalyticsProductFilter.ClaudeMeetings => "claude_meetings",
                BetaAnalyticsProductFilter.Cowork => "cowork",
                BetaAnalyticsProductFilter.OfficeAgent => "office_agent",
                BetaAnalyticsProductFilter.Science => "science",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaAnalyticsProductFilter? ToEnum(string value)
        {
            return value switch
            {
                "chat" => BetaAnalyticsProductFilter.Chat,
                "chat_cowork_unified" => BetaAnalyticsProductFilter.ChatCoworkUnified,
                "claude-tag" => BetaAnalyticsProductFilter.ClaudeTag,
                "claude_code" => BetaAnalyticsProductFilter.ClaudeCode,
                "claude_design" => BetaAnalyticsProductFilter.ClaudeDesign,
                "claude_in_chrome" => BetaAnalyticsProductFilter.ClaudeInChrome,
                "claude_meetings" => BetaAnalyticsProductFilter.ClaudeMeetings,
                "cowork" => BetaAnalyticsProductFilter.Cowork,
                "office_agent" => BetaAnalyticsProductFilter.OfficeAgent,
                "science" => BetaAnalyticsProductFilter.Science,
                _ => null,
            };
        }
    }
}