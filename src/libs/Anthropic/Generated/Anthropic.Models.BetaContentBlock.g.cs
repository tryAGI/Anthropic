#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaContentBlock : global::System.IEquatable<BetaContentBlock>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaContentBlockDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseTextBlock? Text { get; init; }
#else
        public global::Anthropic.BetaResponseTextBlock? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseTextBlock? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseTextBlock PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseThinkingBlock? Thinking { get; init; }
#else
        public global::Anthropic.BetaResponseThinkingBlock? Thinking { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Thinking))]
#endif
        public bool IsThinking => Thinking != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickThinking(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseThinkingBlock? value)
        {
            value = Thinking;
            return IsThinking;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseThinkingBlock PickThinking() => Thinking is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Thinking' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseRedactedThinkingBlock? RedactedThinking { get; init; }
#else
        public global::Anthropic.BetaResponseRedactedThinkingBlock? RedactedThinking { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RedactedThinking))]
#endif
        public bool IsRedactedThinking => RedactedThinking != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRedactedThinking(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseRedactedThinkingBlock? value)
        {
            value = RedactedThinking;
            return IsRedactedThinking;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseRedactedThinkingBlock PickRedactedThinking() => RedactedThinking is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RedactedThinking' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseToolUseBlock? ToolUse { get; init; }
#else
        public global::Anthropic.BetaResponseToolUseBlock? ToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolUse))]
#endif
        public bool IsToolUse => ToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseToolUseBlock? value)
        {
            value = ToolUse;
            return IsToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseToolUseBlock PickToolUse() => ToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolUse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseServerToolUseBlock? ServerToolUse { get; init; }
#else
        public global::Anthropic.BetaResponseServerToolUseBlock? ServerToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServerToolUse))]
#endif
        public bool IsServerToolUse => ServerToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServerToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseServerToolUseBlock? value)
        {
            value = ServerToolUse;
            return IsServerToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseServerToolUseBlock PickServerToolUse() => ServerToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServerToolUse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseWebSearchToolResultBlock? WebSearchToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseWebSearchToolResultBlock? WebSearchToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSearchToolResult))]
#endif
        public bool IsWebSearchToolResult => WebSearchToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSearchToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseWebSearchToolResultBlock? value)
        {
            value = WebSearchToolResult;
            return IsWebSearchToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseWebSearchToolResultBlock PickWebSearchToolResult() => WebSearchToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseWebFetchToolResultBlock? WebFetchToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseWebFetchToolResultBlock? WebFetchToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebFetchToolResult))]
#endif
        public bool IsWebFetchToolResult => WebFetchToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebFetchToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseWebFetchToolResultBlock? value)
        {
            value = WebFetchToolResult;
            return IsWebFetchToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseWebFetchToolResultBlock PickWebFetchToolResult() => WebFetchToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebFetchToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseAdvisorToolResultBlock? AdvisorToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseAdvisorToolResultBlock? AdvisorToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AdvisorToolResult))]
#endif
        public bool IsAdvisorToolResult => AdvisorToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAdvisorToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseAdvisorToolResultBlock? value)
        {
            value = AdvisorToolResult;
            return IsAdvisorToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseAdvisorToolResultBlock PickAdvisorToolResult() => AdvisorToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AdvisorToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseCodeExecutionToolResultBlock? CodeExecutionToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseCodeExecutionToolResultBlock? CodeExecutionToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CodeExecutionToolResult))]
#endif
        public bool IsCodeExecutionToolResult => CodeExecutionToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCodeExecutionToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseCodeExecutionToolResultBlock? value)
        {
            value = CodeExecutionToolResult;
            return IsCodeExecutionToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseCodeExecutionToolResultBlock PickCodeExecutionToolResult() => CodeExecutionToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeExecutionToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock? BashCodeExecutionToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock? BashCodeExecutionToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BashCodeExecutionToolResult))]
#endif
        public bool IsBashCodeExecutionToolResult => BashCodeExecutionToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBashCodeExecutionToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock? value)
        {
            value = BashCodeExecutionToolResult;
            return IsBashCodeExecutionToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock PickBashCodeExecutionToolResult() => BashCodeExecutionToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BashCodeExecutionToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock? TextEditorCodeExecutionToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock? TextEditorCodeExecutionToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TextEditorCodeExecutionToolResult))]
#endif
        public bool IsTextEditorCodeExecutionToolResult => TextEditorCodeExecutionToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTextEditorCodeExecutionToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock? value)
        {
            value = TextEditorCodeExecutionToolResult;
            return IsTextEditorCodeExecutionToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock PickTextEditorCodeExecutionToolResult() => TextEditorCodeExecutionToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TextEditorCodeExecutionToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseToolSearchToolResultBlock? ToolSearchToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseToolSearchToolResultBlock? ToolSearchToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchToolResult))]
#endif
        public bool IsToolSearchToolResult => ToolSearchToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseToolSearchToolResultBlock? value)
        {
            value = ToolSearchToolResult;
            return IsToolSearchToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseToolSearchToolResultBlock PickToolSearchToolResult() => ToolSearchToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseMCPToolUseBlock? McpToolUse { get; init; }
#else
        public global::Anthropic.BetaResponseMCPToolUseBlock? McpToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpToolUse))]
#endif
        public bool IsMcpToolUse => McpToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseMCPToolUseBlock? value)
        {
            value = McpToolUse;
            return IsMcpToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseMCPToolUseBlock PickMcpToolUse() => McpToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolUse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseMCPToolResultBlock? McpToolResult { get; init; }
#else
        public global::Anthropic.BetaResponseMCPToolResultBlock? McpToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpToolResult))]
#endif
        public bool IsMcpToolResult => McpToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseMCPToolResultBlock? value)
        {
            value = McpToolResult;
            return IsMcpToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseMCPToolResultBlock PickMcpToolResult() => McpToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolResult' but the value was {ToString()}.");

        /// <summary>
        /// Response model for a file uploaded to the container.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseContainerUploadBlock? ContainerUpload { get; init; }
#else
        public global::Anthropic.BetaResponseContainerUploadBlock? ContainerUpload { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ContainerUpload))]
#endif
        public bool IsContainerUpload => ContainerUpload != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContainerUpload(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseContainerUploadBlock? value)
        {
            value = ContainerUpload;
            return IsContainerUpload;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseContainerUploadBlock PickContainerUpload() => ContainerUpload is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContainerUpload' but the value was {ToString()}.");

        /// <summary>
        /// A summary that stands in for the messages it summarizes.<br/>
        /// A block that carries a `signature` (the compact-2026-09-04 beta) never has<br/>
        /// null content. A block without a `signature` has null content when no<br/>
        /// summary was produced. A block with null content can be sent back as<br/>
        /// returned, and the server ignores it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseCompactionBlock? Compaction { get; init; }
#else
        public global::Anthropic.BetaResponseCompactionBlock? Compaction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Compaction))]
#endif
        public bool IsCompaction => Compaction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCompaction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseCompactionBlock? value)
        {
            value = Compaction;
            return IsCompaction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseCompactionBlock PickCompaction() => Compaction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Compaction' but the value was {ToString()}.");

        /// <summary>
        /// Marks the point in `content` where one model's output gives way to the next.<br/>
        /// One block appears per hop where a preceding model actually ran this turn and<br/>
        /// declined. A turn where no preceding model ran and declined has no such<br/>
        /// boundary and carries no block — the signal for whether a fallback model<br/>
        /// served the response is the presence of a `fallback_message` entry in<br/>
        /// `usage.iterations`, not this block.<br/>
        /// The block is treated like a server-tool content block for streaming: it<br/>
        /// arrives via the standard `content_block_start` / `content_block_stop`<br/>
        /// pair and carries no deltas.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseFallbackBlock? Fallback { get; init; }
#else
        public global::Anthropic.BetaResponseFallbackBlock? Fallback { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Fallback))]
#endif
        public bool IsFallback => Fallback != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFallback(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseFallbackBlock? value)
        {
            value = Fallback;
            return IsFallback;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseFallbackBlock PickFallback() => Fallback is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Fallback' but the value was {ToString()}.");

        /// <summary>
        /// The tool listing the server fetched from an MCP server while producing<br/>
        /// this response. Send the assistant message back unchanged, this block<br/>
        /// included, so later requests use this listing instead of asking the MCP<br/>
        /// server again.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseMCPToolListingBlock? McpToolListing { get; init; }
#else
        public global::Anthropic.BetaResponseMCPToolListingBlock? McpToolListing { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpToolListing))]
#endif
        public bool IsMcpToolListing => McpToolListing != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpToolListing(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResponseMCPToolListingBlock? value)
        {
            value = McpToolListing;
            return IsMcpToolListing;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseMCPToolListingBlock PickMcpToolListing() => McpToolListing is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolListing' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseTextBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseTextBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseTextBlock?(BetaContentBlock @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseTextBlock? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromText(global::Anthropic.BetaResponseTextBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseThinkingBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseThinkingBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseThinkingBlock?(BetaContentBlock @this) => @this.Thinking;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseThinkingBlock? value)
        {
            Thinking = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromThinking(global::Anthropic.BetaResponseThinkingBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseRedactedThinkingBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseRedactedThinkingBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseRedactedThinkingBlock?(BetaContentBlock @this) => @this.RedactedThinking;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseRedactedThinkingBlock? value)
        {
            RedactedThinking = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromRedactedThinking(global::Anthropic.BetaResponseRedactedThinkingBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseToolUseBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseToolUseBlock?(BetaContentBlock @this) => @this.ToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseToolUseBlock? value)
        {
            ToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromToolUse(global::Anthropic.BetaResponseToolUseBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseServerToolUseBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseServerToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseServerToolUseBlock?(BetaContentBlock @this) => @this.ServerToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseServerToolUseBlock? value)
        {
            ServerToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromServerToolUse(global::Anthropic.BetaResponseServerToolUseBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseWebSearchToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseWebSearchToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseWebSearchToolResultBlock?(BetaContentBlock @this) => @this.WebSearchToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseWebSearchToolResultBlock? value)
        {
            WebSearchToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromWebSearchToolResult(global::Anthropic.BetaResponseWebSearchToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseWebFetchToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseWebFetchToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseWebFetchToolResultBlock?(BetaContentBlock @this) => @this.WebFetchToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseWebFetchToolResultBlock? value)
        {
            WebFetchToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromWebFetchToolResult(global::Anthropic.BetaResponseWebFetchToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseAdvisorToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseAdvisorToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseAdvisorToolResultBlock?(BetaContentBlock @this) => @this.AdvisorToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseAdvisorToolResultBlock? value)
        {
            AdvisorToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromAdvisorToolResult(global::Anthropic.BetaResponseAdvisorToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseCodeExecutionToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseCodeExecutionToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseCodeExecutionToolResultBlock?(BetaContentBlock @this) => @this.CodeExecutionToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseCodeExecutionToolResultBlock? value)
        {
            CodeExecutionToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromCodeExecutionToolResult(global::Anthropic.BetaResponseCodeExecutionToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock?(BetaContentBlock @this) => @this.BashCodeExecutionToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock? value)
        {
            BashCodeExecutionToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromBashCodeExecutionToolResult(global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock?(BetaContentBlock @this) => @this.TextEditorCodeExecutionToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock? value)
        {
            TextEditorCodeExecutionToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromTextEditorCodeExecutionToolResult(global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseToolSearchToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseToolSearchToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseToolSearchToolResultBlock?(BetaContentBlock @this) => @this.ToolSearchToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseToolSearchToolResultBlock? value)
        {
            ToolSearchToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromToolSearchToolResult(global::Anthropic.BetaResponseToolSearchToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseMCPToolUseBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseMCPToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseMCPToolUseBlock?(BetaContentBlock @this) => @this.McpToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseMCPToolUseBlock? value)
        {
            McpToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromMcpToolUse(global::Anthropic.BetaResponseMCPToolUseBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseMCPToolResultBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseMCPToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseMCPToolResultBlock?(BetaContentBlock @this) => @this.McpToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseMCPToolResultBlock? value)
        {
            McpToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromMcpToolResult(global::Anthropic.BetaResponseMCPToolResultBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseContainerUploadBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseContainerUploadBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseContainerUploadBlock?(BetaContentBlock @this) => @this.ContainerUpload;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseContainerUploadBlock? value)
        {
            ContainerUpload = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromContainerUpload(global::Anthropic.BetaResponseContainerUploadBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseCompactionBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseCompactionBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseCompactionBlock?(BetaContentBlock @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseCompactionBlock? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromCompaction(global::Anthropic.BetaResponseCompactionBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseFallbackBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseFallbackBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseFallbackBlock?(BetaContentBlock @this) => @this.Fallback;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseFallbackBlock? value)
        {
            Fallback = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromFallback(global::Anthropic.BetaResponseFallbackBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaContentBlock(global::Anthropic.BetaResponseMCPToolListingBlock value) => new BetaContentBlock((global::Anthropic.BetaResponseMCPToolListingBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseMCPToolListingBlock?(BetaContentBlock @this) => @this.McpToolListing;

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(global::Anthropic.BetaResponseMCPToolListingBlock? value)
        {
            McpToolListing = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaContentBlock FromMcpToolListing(global::Anthropic.BetaResponseMCPToolListingBlock? value) => new BetaContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public BetaContentBlock(
            global::Anthropic.BetaContentBlockDiscriminatorType? type,
            global::Anthropic.BetaResponseTextBlock? text,
            global::Anthropic.BetaResponseThinkingBlock? thinking,
            global::Anthropic.BetaResponseRedactedThinkingBlock? redactedThinking,
            global::Anthropic.BetaResponseToolUseBlock? toolUse,
            global::Anthropic.BetaResponseServerToolUseBlock? serverToolUse,
            global::Anthropic.BetaResponseWebSearchToolResultBlock? webSearchToolResult,
            global::Anthropic.BetaResponseWebFetchToolResultBlock? webFetchToolResult,
            global::Anthropic.BetaResponseAdvisorToolResultBlock? advisorToolResult,
            global::Anthropic.BetaResponseCodeExecutionToolResultBlock? codeExecutionToolResult,
            global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock? bashCodeExecutionToolResult,
            global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock? textEditorCodeExecutionToolResult,
            global::Anthropic.BetaResponseToolSearchToolResultBlock? toolSearchToolResult,
            global::Anthropic.BetaResponseMCPToolUseBlock? mcpToolUse,
            global::Anthropic.BetaResponseMCPToolResultBlock? mcpToolResult,
            global::Anthropic.BetaResponseContainerUploadBlock? containerUpload,
            global::Anthropic.BetaResponseCompactionBlock? compaction,
            global::Anthropic.BetaResponseFallbackBlock? fallback,
            global::Anthropic.BetaResponseMCPToolListingBlock? mcpToolListing
            )
        {
            Type = type;

            Text = text;
            Thinking = thinking;
            RedactedThinking = redactedThinking;
            ToolUse = toolUse;
            ServerToolUse = serverToolUse;
            WebSearchToolResult = webSearchToolResult;
            WebFetchToolResult = webFetchToolResult;
            AdvisorToolResult = advisorToolResult;
            CodeExecutionToolResult = codeExecutionToolResult;
            BashCodeExecutionToolResult = bashCodeExecutionToolResult;
            TextEditorCodeExecutionToolResult = textEditorCodeExecutionToolResult;
            ToolSearchToolResult = toolSearchToolResult;
            McpToolUse = mcpToolUse;
            McpToolResult = mcpToolResult;
            ContainerUpload = containerUpload;
            Compaction = compaction;
            Fallback = fallback;
            McpToolListing = mcpToolListing;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            McpToolListing as object ??
            Fallback as object ??
            Compaction as object ??
            ContainerUpload as object ??
            McpToolResult as object ??
            McpToolUse as object ??
            ToolSearchToolResult as object ??
            TextEditorCodeExecutionToolResult as object ??
            BashCodeExecutionToolResult as object ??
            CodeExecutionToolResult as object ??
            AdvisorToolResult as object ??
            WebFetchToolResult as object ??
            WebSearchToolResult as object ??
            ServerToolUse as object ??
            ToolUse as object ??
            RedactedThinking as object ??
            Thinking as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            Thinking?.ToString() ??
            RedactedThinking?.ToString() ??
            ToolUse?.ToString() ??
            ServerToolUse?.ToString() ??
            WebSearchToolResult?.ToString() ??
            WebFetchToolResult?.ToString() ??
            AdvisorToolResult?.ToString() ??
            CodeExecutionToolResult?.ToString() ??
            BashCodeExecutionToolResult?.ToString() ??
            TextEditorCodeExecutionToolResult?.ToString() ??
            ToolSearchToolResult?.ToString() ??
            McpToolUse?.ToString() ??
            McpToolResult?.ToString() ??
            ContainerUpload?.ToString() ??
            Compaction?.ToString() ??
            Fallback?.ToString() ??
            McpToolListing?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && IsContainerUpload && !IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && IsCompaction && !IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && IsFallback && !IsMcpToolListing || !IsText && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsFallback && IsMcpToolListing;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaResponseTextBlock, TResult>? text = null,
            global::System.Func<global::Anthropic.BetaResponseThinkingBlock, TResult>? thinking = null,
            global::System.Func<global::Anthropic.BetaResponseRedactedThinkingBlock, TResult>? redactedThinking = null,
            global::System.Func<global::Anthropic.BetaResponseToolUseBlock, TResult>? toolUse = null,
            global::System.Func<global::Anthropic.BetaResponseServerToolUseBlock, TResult>? serverToolUse = null,
            global::System.Func<global::Anthropic.BetaResponseWebSearchToolResultBlock, TResult>? webSearchToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseWebFetchToolResultBlock, TResult>? webFetchToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseAdvisorToolResultBlock, TResult>? advisorToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseCodeExecutionToolResultBlock, TResult>? codeExecutionToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock, TResult>? bashCodeExecutionToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock, TResult>? textEditorCodeExecutionToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseToolSearchToolResultBlock, TResult>? toolSearchToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseMCPToolUseBlock, TResult>? mcpToolUse = null,
            global::System.Func<global::Anthropic.BetaResponseMCPToolResultBlock, TResult>? mcpToolResult = null,
            global::System.Func<global::Anthropic.BetaResponseContainerUploadBlock, TResult>? containerUpload = null,
            global::System.Func<global::Anthropic.BetaResponseCompactionBlock, TResult>? compaction = null,
            global::System.Func<global::Anthropic.BetaResponseFallbackBlock, TResult>? fallback = null,
            global::System.Func<global::Anthropic.BetaResponseMCPToolListingBlock, TResult>? mcpToolListing = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0 && text != null)
            {
                return text(__value0);
            }
            else if (Thinking is { } __value1 && thinking != null)
            {
                return thinking(__value1);
            }
            else if (RedactedThinking is { } __value2 && redactedThinking != null)
            {
                return redactedThinking(__value2);
            }
            else if (ToolUse is { } __value3 && toolUse != null)
            {
                return toolUse(__value3);
            }
            else if (ServerToolUse is { } __value4 && serverToolUse != null)
            {
                return serverToolUse(__value4);
            }
            else if (WebSearchToolResult is { } __value5 && webSearchToolResult != null)
            {
                return webSearchToolResult(__value5);
            }
            else if (WebFetchToolResult is { } __value6 && webFetchToolResult != null)
            {
                return webFetchToolResult(__value6);
            }
            else if (AdvisorToolResult is { } __value7 && advisorToolResult != null)
            {
                return advisorToolResult(__value7);
            }
            else if (CodeExecutionToolResult is { } __value8 && codeExecutionToolResult != null)
            {
                return codeExecutionToolResult(__value8);
            }
            else if (BashCodeExecutionToolResult is { } __value9 && bashCodeExecutionToolResult != null)
            {
                return bashCodeExecutionToolResult(__value9);
            }
            else if (TextEditorCodeExecutionToolResult is { } __value10 && textEditorCodeExecutionToolResult != null)
            {
                return textEditorCodeExecutionToolResult(__value10);
            }
            else if (ToolSearchToolResult is { } __value11 && toolSearchToolResult != null)
            {
                return toolSearchToolResult(__value11);
            }
            else if (McpToolUse is { } __value12 && mcpToolUse != null)
            {
                return mcpToolUse(__value12);
            }
            else if (McpToolResult is { } __value13 && mcpToolResult != null)
            {
                return mcpToolResult(__value13);
            }
            else if (ContainerUpload is { } __value14 && containerUpload != null)
            {
                return containerUpload(__value14);
            }
            else if (Compaction is { } __value15 && compaction != null)
            {
                return compaction(__value15);
            }
            else if (Fallback is { } __value16 && fallback != null)
            {
                return fallback(__value16);
            }
            else if (McpToolListing is { } __value17 && mcpToolListing != null)
            {
                return mcpToolListing(__value17);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaResponseTextBlock>? text = null,

            global::System.Action<global::Anthropic.BetaResponseThinkingBlock>? thinking = null,

            global::System.Action<global::Anthropic.BetaResponseRedactedThinkingBlock>? redactedThinking = null,

            global::System.Action<global::Anthropic.BetaResponseToolUseBlock>? toolUse = null,

            global::System.Action<global::Anthropic.BetaResponseServerToolUseBlock>? serverToolUse = null,

            global::System.Action<global::Anthropic.BetaResponseWebSearchToolResultBlock>? webSearchToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseWebFetchToolResultBlock>? webFetchToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseAdvisorToolResultBlock>? advisorToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseCodeExecutionToolResultBlock>? codeExecutionToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock>? bashCodeExecutionToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock>? textEditorCodeExecutionToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseToolSearchToolResultBlock>? toolSearchToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseMCPToolUseBlock>? mcpToolUse = null,

            global::System.Action<global::Anthropic.BetaResponseMCPToolResultBlock>? mcpToolResult = null,

            global::System.Action<global::Anthropic.BetaResponseContainerUploadBlock>? containerUpload = null,

            global::System.Action<global::Anthropic.BetaResponseCompactionBlock>? compaction = null,

            global::System.Action<global::Anthropic.BetaResponseFallbackBlock>? fallback = null,

            global::System.Action<global::Anthropic.BetaResponseMCPToolListingBlock>? mcpToolListing = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Thinking is { } __value1)
            {
                thinking?.Invoke(__value1);
            }
            else if (RedactedThinking is { } __value2)
            {
                redactedThinking?.Invoke(__value2);
            }
            else if (ToolUse is { } __value3)
            {
                toolUse?.Invoke(__value3);
            }
            else if (ServerToolUse is { } __value4)
            {
                serverToolUse?.Invoke(__value4);
            }
            else if (WebSearchToolResult is { } __value5)
            {
                webSearchToolResult?.Invoke(__value5);
            }
            else if (WebFetchToolResult is { } __value6)
            {
                webFetchToolResult?.Invoke(__value6);
            }
            else if (AdvisorToolResult is { } __value7)
            {
                advisorToolResult?.Invoke(__value7);
            }
            else if (CodeExecutionToolResult is { } __value8)
            {
                codeExecutionToolResult?.Invoke(__value8);
            }
            else if (BashCodeExecutionToolResult is { } __value9)
            {
                bashCodeExecutionToolResult?.Invoke(__value9);
            }
            else if (TextEditorCodeExecutionToolResult is { } __value10)
            {
                textEditorCodeExecutionToolResult?.Invoke(__value10);
            }
            else if (ToolSearchToolResult is { } __value11)
            {
                toolSearchToolResult?.Invoke(__value11);
            }
            else if (McpToolUse is { } __value12)
            {
                mcpToolUse?.Invoke(__value12);
            }
            else if (McpToolResult is { } __value13)
            {
                mcpToolResult?.Invoke(__value13);
            }
            else if (ContainerUpload is { } __value14)
            {
                containerUpload?.Invoke(__value14);
            }
            else if (Compaction is { } __value15)
            {
                compaction?.Invoke(__value15);
            }
            else if (Fallback is { } __value16)
            {
                fallback?.Invoke(__value16);
            }
            else if (McpToolListing is { } __value17)
            {
                mcpToolListing?.Invoke(__value17);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaResponseTextBlock>? text = null,
            global::System.Action<global::Anthropic.BetaResponseThinkingBlock>? thinking = null,
            global::System.Action<global::Anthropic.BetaResponseRedactedThinkingBlock>? redactedThinking = null,
            global::System.Action<global::Anthropic.BetaResponseToolUseBlock>? toolUse = null,
            global::System.Action<global::Anthropic.BetaResponseServerToolUseBlock>? serverToolUse = null,
            global::System.Action<global::Anthropic.BetaResponseWebSearchToolResultBlock>? webSearchToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseWebFetchToolResultBlock>? webFetchToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseAdvisorToolResultBlock>? advisorToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseCodeExecutionToolResultBlock>? codeExecutionToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock>? bashCodeExecutionToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock>? textEditorCodeExecutionToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseToolSearchToolResultBlock>? toolSearchToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseMCPToolUseBlock>? mcpToolUse = null,
            global::System.Action<global::Anthropic.BetaResponseMCPToolResultBlock>? mcpToolResult = null,
            global::System.Action<global::Anthropic.BetaResponseContainerUploadBlock>? containerUpload = null,
            global::System.Action<global::Anthropic.BetaResponseCompactionBlock>? compaction = null,
            global::System.Action<global::Anthropic.BetaResponseFallbackBlock>? fallback = null,
            global::System.Action<global::Anthropic.BetaResponseMCPToolListingBlock>? mcpToolListing = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Thinking is { } __value1)
            {
                thinking?.Invoke(__value1);
            }
            else if (RedactedThinking is { } __value2)
            {
                redactedThinking?.Invoke(__value2);
            }
            else if (ToolUse is { } __value3)
            {
                toolUse?.Invoke(__value3);
            }
            else if (ServerToolUse is { } __value4)
            {
                serverToolUse?.Invoke(__value4);
            }
            else if (WebSearchToolResult is { } __value5)
            {
                webSearchToolResult?.Invoke(__value5);
            }
            else if (WebFetchToolResult is { } __value6)
            {
                webFetchToolResult?.Invoke(__value6);
            }
            else if (AdvisorToolResult is { } __value7)
            {
                advisorToolResult?.Invoke(__value7);
            }
            else if (CodeExecutionToolResult is { } __value8)
            {
                codeExecutionToolResult?.Invoke(__value8);
            }
            else if (BashCodeExecutionToolResult is { } __value9)
            {
                bashCodeExecutionToolResult?.Invoke(__value9);
            }
            else if (TextEditorCodeExecutionToolResult is { } __value10)
            {
                textEditorCodeExecutionToolResult?.Invoke(__value10);
            }
            else if (ToolSearchToolResult is { } __value11)
            {
                toolSearchToolResult?.Invoke(__value11);
            }
            else if (McpToolUse is { } __value12)
            {
                mcpToolUse?.Invoke(__value12);
            }
            else if (McpToolResult is { } __value13)
            {
                mcpToolResult?.Invoke(__value13);
            }
            else if (ContainerUpload is { } __value14)
            {
                containerUpload?.Invoke(__value14);
            }
            else if (Compaction is { } __value15)
            {
                compaction?.Invoke(__value15);
            }
            else if (Fallback is { } __value16)
            {
                fallback?.Invoke(__value16);
            }
            else if (McpToolListing is { } __value17)
            {
                mcpToolListing?.Invoke(__value17);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::Anthropic.BetaResponseTextBlock),
                Thinking,
                typeof(global::Anthropic.BetaResponseThinkingBlock),
                RedactedThinking,
                typeof(global::Anthropic.BetaResponseRedactedThinkingBlock),
                ToolUse,
                typeof(global::Anthropic.BetaResponseToolUseBlock),
                ServerToolUse,
                typeof(global::Anthropic.BetaResponseServerToolUseBlock),
                WebSearchToolResult,
                typeof(global::Anthropic.BetaResponseWebSearchToolResultBlock),
                WebFetchToolResult,
                typeof(global::Anthropic.BetaResponseWebFetchToolResultBlock),
                AdvisorToolResult,
                typeof(global::Anthropic.BetaResponseAdvisorToolResultBlock),
                CodeExecutionToolResult,
                typeof(global::Anthropic.BetaResponseCodeExecutionToolResultBlock),
                BashCodeExecutionToolResult,
                typeof(global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock),
                TextEditorCodeExecutionToolResult,
                typeof(global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock),
                ToolSearchToolResult,
                typeof(global::Anthropic.BetaResponseToolSearchToolResultBlock),
                McpToolUse,
                typeof(global::Anthropic.BetaResponseMCPToolUseBlock),
                McpToolResult,
                typeof(global::Anthropic.BetaResponseMCPToolResultBlock),
                ContainerUpload,
                typeof(global::Anthropic.BetaResponseContainerUploadBlock),
                Compaction,
                typeof(global::Anthropic.BetaResponseCompactionBlock),
                Fallback,
                typeof(global::Anthropic.BetaResponseFallbackBlock),
                McpToolListing,
                typeof(global::Anthropic.BetaResponseMCPToolListingBlock),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(BetaContentBlock other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseTextBlock?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseThinkingBlock?>.Default.Equals(Thinking, other.Thinking) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseRedactedThinkingBlock?>.Default.Equals(RedactedThinking, other.RedactedThinking) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseToolUseBlock?>.Default.Equals(ToolUse, other.ToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseServerToolUseBlock?>.Default.Equals(ServerToolUse, other.ServerToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseWebSearchToolResultBlock?>.Default.Equals(WebSearchToolResult, other.WebSearchToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseWebFetchToolResultBlock?>.Default.Equals(WebFetchToolResult, other.WebFetchToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseAdvisorToolResultBlock?>.Default.Equals(AdvisorToolResult, other.AdvisorToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseCodeExecutionToolResultBlock?>.Default.Equals(CodeExecutionToolResult, other.CodeExecutionToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseBashCodeExecutionToolResultBlock?>.Default.Equals(BashCodeExecutionToolResult, other.BashCodeExecutionToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseTextEditorCodeExecutionToolResultBlock?>.Default.Equals(TextEditorCodeExecutionToolResult, other.TextEditorCodeExecutionToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseToolSearchToolResultBlock?>.Default.Equals(ToolSearchToolResult, other.ToolSearchToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseMCPToolUseBlock?>.Default.Equals(McpToolUse, other.McpToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseMCPToolResultBlock?>.Default.Equals(McpToolResult, other.McpToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseContainerUploadBlock?>.Default.Equals(ContainerUpload, other.ContainerUpload) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseCompactionBlock?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseFallbackBlock?>.Default.Equals(Fallback, other.Fallback) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseMCPToolListingBlock?>.Default.Equals(McpToolListing, other.McpToolListing)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaContentBlock obj1, BetaContentBlock obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaContentBlock>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaContentBlock obj1, BetaContentBlock obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaContentBlock o && Equals(o);
        }
    }
}
