#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaInputContentBlock : global::System.IEquatable<BetaInputContentBlock>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaInputContentBlockDiscriminatorType? Type { get; }

        /// <summary>
        /// Regular text content.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestTextBlock? Text { get; init; }
#else
        public global::Anthropic.BetaRequestTextBlock? Text { get; }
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
            out global::Anthropic.BetaRequestTextBlock? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestTextBlock PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        /// Image content specified directly as base64 data or as a reference via a URL.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestImageBlock? Image { get; init; }
#else
        public global::Anthropic.BetaRequestImageBlock? Image { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Image))]
#endif
        public bool IsImage => Image != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaRequestImageBlock? value)
        {
            value = Image;
            return IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestImageBlock PickImage() => Image is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Image' but the value was {ToString()}.");

        /// <summary>
        /// Document content, either specified directly as base64 data, as text, or as a reference via a URL.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestDocumentBlock? Document { get; init; }
#else
        public global::Anthropic.BetaRequestDocumentBlock? Document { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Document))]
#endif
        public bool IsDocument => Document != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDocument(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaRequestDocumentBlock? value)
        {
            value = Document;
            return IsDocument;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestDocumentBlock PickDocument() => Document is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Document' but the value was {ToString()}.");

        /// <summary>
        /// A search result block containing source, title, and content from search operations.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestSearchResultBlock? SearchResult { get; init; }
#else
        public global::Anthropic.BetaRequestSearchResultBlock? SearchResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SearchResult))]
#endif
        public bool IsSearchResult => SearchResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSearchResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaRequestSearchResultBlock? value)
        {
            value = SearchResult;
            return IsSearchResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestSearchResultBlock PickSearchResult() => SearchResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SearchResult' but the value was {ToString()}.");

        /// <summary>
        /// A block specifying internal thinking by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestThinkingBlock? Thinking { get; init; }
#else
        public global::Anthropic.BetaRequestThinkingBlock? Thinking { get; }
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
            out global::Anthropic.BetaRequestThinkingBlock? value)
        {
            value = Thinking;
            return IsThinking;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestThinkingBlock PickThinking() => Thinking is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Thinking' but the value was {ToString()}.");

        /// <summary>
        /// A block specifying internal, redacted thinking by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestRedactedThinkingBlock? RedactedThinking { get; init; }
#else
        public global::Anthropic.BetaRequestRedactedThinkingBlock? RedactedThinking { get; }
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
            out global::Anthropic.BetaRequestRedactedThinkingBlock? value)
        {
            value = RedactedThinking;
            return IsRedactedThinking;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestRedactedThinkingBlock PickRedactedThinking() => RedactedThinking is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RedactedThinking' but the value was {ToString()}.");

        /// <summary>
        /// A block indicating a tool use by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestToolUseBlock? ToolUse { get; init; }
#else
        public global::Anthropic.BetaRequestToolUseBlock? ToolUse { get; }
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
            out global::Anthropic.BetaRequestToolUseBlock? value)
        {
            value = ToolUse;
            return IsToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestToolUseBlock PickToolUse() => ToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolUse' but the value was {ToString()}.");

        /// <summary>
        /// A block specifying the results of a tool use by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestToolResultBlock? ToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestToolResultBlock? ToolResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolResult))]
#endif
        public bool IsToolResult => ToolResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaRequestToolResultBlock? value)
        {
            value = ToolResult;
            return IsToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestToolResultBlock PickToolResult() => ToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestServerToolUseBlock? ServerToolUse { get; init; }
#else
        public global::Anthropic.BetaRequestServerToolUseBlock? ServerToolUse { get; }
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
            out global::Anthropic.BetaRequestServerToolUseBlock? value)
        {
            value = ServerToolUse;
            return IsServerToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestServerToolUseBlock PickServerToolUse() => ServerToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServerToolUse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestWebSearchToolResultBlock? WebSearchToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestWebSearchToolResultBlock? WebSearchToolResult { get; }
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
            out global::Anthropic.BetaRequestWebSearchToolResultBlock? value)
        {
            value = WebSearchToolResult;
            return IsWebSearchToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestWebSearchToolResultBlock PickWebSearchToolResult() => WebSearchToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestWebFetchToolResultBlock? WebFetchToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestWebFetchToolResultBlock? WebFetchToolResult { get; }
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
            out global::Anthropic.BetaRequestWebFetchToolResultBlock? value)
        {
            value = WebFetchToolResult;
            return IsWebFetchToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestWebFetchToolResultBlock PickWebFetchToolResult() => WebFetchToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebFetchToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestAdvisorToolResultBlock? AdvisorToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestAdvisorToolResultBlock? AdvisorToolResult { get; }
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
            out global::Anthropic.BetaRequestAdvisorToolResultBlock? value)
        {
            value = AdvisorToolResult;
            return IsAdvisorToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestAdvisorToolResultBlock PickAdvisorToolResult() => AdvisorToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AdvisorToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestCodeExecutionToolResultBlock? CodeExecutionToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestCodeExecutionToolResultBlock? CodeExecutionToolResult { get; }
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
            out global::Anthropic.BetaRequestCodeExecutionToolResultBlock? value)
        {
            value = CodeExecutionToolResult;
            return IsCodeExecutionToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestCodeExecutionToolResultBlock PickCodeExecutionToolResult() => CodeExecutionToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeExecutionToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock? BashCodeExecutionToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock? BashCodeExecutionToolResult { get; }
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
            out global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock? value)
        {
            value = BashCodeExecutionToolResult;
            return IsBashCodeExecutionToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock PickBashCodeExecutionToolResult() => BashCodeExecutionToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BashCodeExecutionToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock? TextEditorCodeExecutionToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock? TextEditorCodeExecutionToolResult { get; }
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
            out global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock? value)
        {
            value = TextEditorCodeExecutionToolResult;
            return IsTextEditorCodeExecutionToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock PickTextEditorCodeExecutionToolResult() => TextEditorCodeExecutionToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TextEditorCodeExecutionToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestToolSearchToolResultBlock? ToolSearchToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestToolSearchToolResultBlock? ToolSearchToolResult { get; }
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
            out global::Anthropic.BetaRequestToolSearchToolResultBlock? value)
        {
            value = ToolSearchToolResult;
            return IsToolSearchToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestToolSearchToolResultBlock PickToolSearchToolResult() => ToolSearchToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchToolResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestMCPToolUseBlock? McpToolUse { get; init; }
#else
        public global::Anthropic.BetaRequestMCPToolUseBlock? McpToolUse { get; }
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
            out global::Anthropic.BetaRequestMCPToolUseBlock? value)
        {
            value = McpToolUse;
            return IsMcpToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestMCPToolUseBlock PickMcpToolUse() => McpToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolUse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestMCPToolResultBlock? McpToolResult { get; init; }
#else
        public global::Anthropic.BetaRequestMCPToolResultBlock? McpToolResult { get; }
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
            out global::Anthropic.BetaRequestMCPToolResultBlock? value)
        {
            value = McpToolResult;
            return IsMcpToolResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestMCPToolResultBlock PickMcpToolResult() => McpToolResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolResult' but the value was {ToString()}.");

        /// <summary>
        /// A content block that represents a file to be uploaded to the container<br/>
        /// Files uploaded via this block will be available in the container's input directory.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestContainerUploadBlock? ContainerUpload { get; init; }
#else
        public global::Anthropic.BetaRequestContainerUploadBlock? ContainerUpload { get; }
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
            out global::Anthropic.BetaRequestContainerUploadBlock? value)
        {
            value = ContainerUpload;
            return IsContainerUpload;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestContainerUploadBlock PickContainerUpload() => ContainerUpload is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContainerUpload' but the value was {ToString()}.");

        /// <summary>
        /// A compaction block containing summary of previous context.<br/>
        /// Users should round-trip these blocks from responses to subsequent requests<br/>
        /// to maintain context across compaction boundaries.<br/>
        /// When content is None, the block represents a failed compaction. The server<br/>
        /// treats these as no-ops. Empty string content is not allowed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestCompactionBlock? Compaction { get; init; }
#else
        public global::Anthropic.BetaRequestCompactionBlock? Compaction { get; }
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
            out global::Anthropic.BetaRequestCompactionBlock? value)
        {
            value = Compaction;
            return IsCompaction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestCompactionBlock PickCompaction() => Compaction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Compaction' but the value was {ToString()}.");

        /// <summary>
        /// Mid-conversation directive to make a tool available.<br/>
        /// ``tool`` is a reference to a tool (or MCP toolset) declared in the<br/>
        /// request's ``tools``. Under the ``inline-tools-2026-09-15`` beta it may<br/>
        /// instead be a reference to a tool defined earlier in ``messages``, or a<br/>
        /// ``tool_definition`` object that carries an inline tool definition in<br/>
        /// ``definition`` (the same object a ``tools`` entry holds). An ``mcp_toolset``<br/>
        /// definition also requires ``mcp-client-2026-09-15`` or a later MCP beta. The tool is<br/>
        /// offered to the model from this point in the conversation onward.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestToolAdditionBlock? ToolAddition { get; init; }
#else
        public global::Anthropic.BetaRequestToolAdditionBlock? ToolAddition { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolAddition))]
#endif
        public bool IsToolAddition => ToolAddition != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolAddition(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaRequestToolAdditionBlock? value)
        {
            value = ToolAddition;
            return IsToolAddition;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestToolAdditionBlock PickToolAddition() => ToolAddition is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolAddition' but the value was {ToString()}.");

        /// <summary>
        /// Mid-conversation directive to withdraw a tool.<br/>
        /// ``tool`` references a tool (or MCP toolset) by name: one declared in the<br/>
        /// request's ``tools`` or defined earlier in ``messages``. It is no longer<br/>
        /// offered to the model from this point in the conversation onward.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestToolRemovalBlock? ToolRemoval { get; init; }
#else
        public global::Anthropic.BetaRequestToolRemovalBlock? ToolRemoval { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolRemoval))]
#endif
        public bool IsToolRemoval => ToolRemoval != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolRemoval(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaRequestToolRemovalBlock? value)
        {
            value = ToolRemoval;
            return IsToolRemoval;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestToolRemovalBlock PickToolRemoval() => ToolRemoval is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolRemoval' but the value was {ToString()}.");

        /// <summary>
        /// The tool listing an MCP server returned while an earlier response was<br/>
        /// produced, as that response carried it. Send the assistant message back<br/>
        /// unchanged, this block included, and the server uses this listing for the<br/>
        /// matching `mcp_toolset` instead of asking the MCP server again.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestMCPToolListingBlock? McpToolListing { get; init; }
#else
        public global::Anthropic.BetaRequestMCPToolListingBlock? McpToolListing { get; }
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
            out global::Anthropic.BetaRequestMCPToolListingBlock? value)
        {
            value = McpToolListing;
            return IsMcpToolListing;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestMCPToolListingBlock PickMcpToolListing() => McpToolListing is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpToolListing' but the value was {ToString()}.");

        /// <summary>
        /// A `fallback` block echoed back from a prior response.<br/>
        /// Accepted in `messages[].content` and not rendered into the prompt; not<br/>
        /// validated against the request's `fallbacks` chain or top-level `model`.<br/>
        /// When you send the assistant turn back, keep this block in its<br/>
        /// original position. The block marks the boundary between content produced<br/>
        /// before and after a fallback hop, and the server relies on that boundary<br/>
        /// to validate the turn: when thinking runs flank the boundary, omitting<br/>
        /// the block merges them into one span the server cannot validate (the<br/>
        /// request is rejected), and moving it into the middle of a single run is<br/>
        /// likewise rejected; between non-thinking blocks the block's placement has<br/>
        /// no effect on thinking validation.<br/>
        /// Some blocks from before the turn's final `fallback` block must be left<br/>
        /// out when you send the turn back, and no `tool_result` is sent for a<br/>
        /// `tool_use` block you left out.<br/>
        /// See the [refusals and fallback guide](https://platform.claude.com/docs/en/build-with-claude/refusals-and-fallback#continuing-the-conversation) to learn which blocks to keep.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestFallbackBlock? Fallback { get; init; }
#else
        public global::Anthropic.BetaRequestFallbackBlock? Fallback { get; }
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
            out global::Anthropic.BetaRequestFallbackBlock? value)
        {
            value = Fallback;
            return IsFallback;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestFallbackBlock PickFallback() => Fallback is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Fallback' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestTextBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestTextBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestTextBlock?(BetaInputContentBlock @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestTextBlock? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromText(global::Anthropic.BetaRequestTextBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestImageBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestImageBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestImageBlock?(BetaInputContentBlock @this) => @this.Image;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestImageBlock? value)
        {
            Image = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromImage(global::Anthropic.BetaRequestImageBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestDocumentBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestDocumentBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestDocumentBlock?(BetaInputContentBlock @this) => @this.Document;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestDocumentBlock? value)
        {
            Document = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromDocument(global::Anthropic.BetaRequestDocumentBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestSearchResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestSearchResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestSearchResultBlock?(BetaInputContentBlock @this) => @this.SearchResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestSearchResultBlock? value)
        {
            SearchResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromSearchResult(global::Anthropic.BetaRequestSearchResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestThinkingBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestThinkingBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestThinkingBlock?(BetaInputContentBlock @this) => @this.Thinking;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestThinkingBlock? value)
        {
            Thinking = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromThinking(global::Anthropic.BetaRequestThinkingBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestRedactedThinkingBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestRedactedThinkingBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestRedactedThinkingBlock?(BetaInputContentBlock @this) => @this.RedactedThinking;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestRedactedThinkingBlock? value)
        {
            RedactedThinking = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromRedactedThinking(global::Anthropic.BetaRequestRedactedThinkingBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestToolUseBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestToolUseBlock?(BetaInputContentBlock @this) => @this.ToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestToolUseBlock? value)
        {
            ToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromToolUse(global::Anthropic.BetaRequestToolUseBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestToolResultBlock?(BetaInputContentBlock @this) => @this.ToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestToolResultBlock? value)
        {
            ToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromToolResult(global::Anthropic.BetaRequestToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestServerToolUseBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestServerToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestServerToolUseBlock?(BetaInputContentBlock @this) => @this.ServerToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestServerToolUseBlock? value)
        {
            ServerToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromServerToolUse(global::Anthropic.BetaRequestServerToolUseBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestWebSearchToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestWebSearchToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestWebSearchToolResultBlock?(BetaInputContentBlock @this) => @this.WebSearchToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestWebSearchToolResultBlock? value)
        {
            WebSearchToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromWebSearchToolResult(global::Anthropic.BetaRequestWebSearchToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestWebFetchToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestWebFetchToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestWebFetchToolResultBlock?(BetaInputContentBlock @this) => @this.WebFetchToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestWebFetchToolResultBlock? value)
        {
            WebFetchToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromWebFetchToolResult(global::Anthropic.BetaRequestWebFetchToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestAdvisorToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestAdvisorToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestAdvisorToolResultBlock?(BetaInputContentBlock @this) => @this.AdvisorToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestAdvisorToolResultBlock? value)
        {
            AdvisorToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromAdvisorToolResult(global::Anthropic.BetaRequestAdvisorToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestCodeExecutionToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestCodeExecutionToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestCodeExecutionToolResultBlock?(BetaInputContentBlock @this) => @this.CodeExecutionToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestCodeExecutionToolResultBlock? value)
        {
            CodeExecutionToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromCodeExecutionToolResult(global::Anthropic.BetaRequestCodeExecutionToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock?(BetaInputContentBlock @this) => @this.BashCodeExecutionToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock? value)
        {
            BashCodeExecutionToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromBashCodeExecutionToolResult(global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock?(BetaInputContentBlock @this) => @this.TextEditorCodeExecutionToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock? value)
        {
            TextEditorCodeExecutionToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromTextEditorCodeExecutionToolResult(global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestToolSearchToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestToolSearchToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestToolSearchToolResultBlock?(BetaInputContentBlock @this) => @this.ToolSearchToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestToolSearchToolResultBlock? value)
        {
            ToolSearchToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromToolSearchToolResult(global::Anthropic.BetaRequestToolSearchToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestMCPToolUseBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestMCPToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestMCPToolUseBlock?(BetaInputContentBlock @this) => @this.McpToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestMCPToolUseBlock? value)
        {
            McpToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromMcpToolUse(global::Anthropic.BetaRequestMCPToolUseBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestMCPToolResultBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestMCPToolResultBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestMCPToolResultBlock?(BetaInputContentBlock @this) => @this.McpToolResult;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestMCPToolResultBlock? value)
        {
            McpToolResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromMcpToolResult(global::Anthropic.BetaRequestMCPToolResultBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestContainerUploadBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestContainerUploadBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestContainerUploadBlock?(BetaInputContentBlock @this) => @this.ContainerUpload;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestContainerUploadBlock? value)
        {
            ContainerUpload = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromContainerUpload(global::Anthropic.BetaRequestContainerUploadBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestCompactionBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestCompactionBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestCompactionBlock?(BetaInputContentBlock @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestCompactionBlock? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromCompaction(global::Anthropic.BetaRequestCompactionBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestToolAdditionBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestToolAdditionBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestToolAdditionBlock?(BetaInputContentBlock @this) => @this.ToolAddition;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestToolAdditionBlock? value)
        {
            ToolAddition = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromToolAddition(global::Anthropic.BetaRequestToolAdditionBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestToolRemovalBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestToolRemovalBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestToolRemovalBlock?(BetaInputContentBlock @this) => @this.ToolRemoval;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestToolRemovalBlock? value)
        {
            ToolRemoval = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromToolRemoval(global::Anthropic.BetaRequestToolRemovalBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestMCPToolListingBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestMCPToolListingBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestMCPToolListingBlock?(BetaInputContentBlock @this) => @this.McpToolListing;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestMCPToolListingBlock? value)
        {
            McpToolListing = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromMcpToolListing(global::Anthropic.BetaRequestMCPToolListingBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaInputContentBlock(global::Anthropic.BetaRequestFallbackBlock value) => new BetaInputContentBlock((global::Anthropic.BetaRequestFallbackBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestFallbackBlock?(BetaInputContentBlock @this) => @this.Fallback;

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(global::Anthropic.BetaRequestFallbackBlock? value)
        {
            Fallback = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaInputContentBlock FromFallback(global::Anthropic.BetaRequestFallbackBlock? value) => new BetaInputContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public BetaInputContentBlock(
            global::Anthropic.BetaInputContentBlockDiscriminatorType? type,
            global::Anthropic.BetaRequestTextBlock? text,
            global::Anthropic.BetaRequestImageBlock? image,
            global::Anthropic.BetaRequestDocumentBlock? document,
            global::Anthropic.BetaRequestSearchResultBlock? searchResult,
            global::Anthropic.BetaRequestThinkingBlock? thinking,
            global::Anthropic.BetaRequestRedactedThinkingBlock? redactedThinking,
            global::Anthropic.BetaRequestToolUseBlock? toolUse,
            global::Anthropic.BetaRequestToolResultBlock? toolResult,
            global::Anthropic.BetaRequestServerToolUseBlock? serverToolUse,
            global::Anthropic.BetaRequestWebSearchToolResultBlock? webSearchToolResult,
            global::Anthropic.BetaRequestWebFetchToolResultBlock? webFetchToolResult,
            global::Anthropic.BetaRequestAdvisorToolResultBlock? advisorToolResult,
            global::Anthropic.BetaRequestCodeExecutionToolResultBlock? codeExecutionToolResult,
            global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock? bashCodeExecutionToolResult,
            global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock? textEditorCodeExecutionToolResult,
            global::Anthropic.BetaRequestToolSearchToolResultBlock? toolSearchToolResult,
            global::Anthropic.BetaRequestMCPToolUseBlock? mcpToolUse,
            global::Anthropic.BetaRequestMCPToolResultBlock? mcpToolResult,
            global::Anthropic.BetaRequestContainerUploadBlock? containerUpload,
            global::Anthropic.BetaRequestCompactionBlock? compaction,
            global::Anthropic.BetaRequestToolAdditionBlock? toolAddition,
            global::Anthropic.BetaRequestToolRemovalBlock? toolRemoval,
            global::Anthropic.BetaRequestMCPToolListingBlock? mcpToolListing,
            global::Anthropic.BetaRequestFallbackBlock? fallback
            )
        {
            Type = type;

            Text = text;
            Image = image;
            Document = document;
            SearchResult = searchResult;
            Thinking = thinking;
            RedactedThinking = redactedThinking;
            ToolUse = toolUse;
            ToolResult = toolResult;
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
            ToolAddition = toolAddition;
            ToolRemoval = toolRemoval;
            McpToolListing = mcpToolListing;
            Fallback = fallback;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Fallback as object ??
            McpToolListing as object ??
            ToolRemoval as object ??
            ToolAddition as object ??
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
            ToolResult as object ??
            ToolUse as object ??
            RedactedThinking as object ??
            Thinking as object ??
            SearchResult as object ??
            Document as object ??
            Image as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            Image?.ToString() ??
            Document?.ToString() ??
            SearchResult?.ToString() ??
            Thinking?.ToString() ??
            RedactedThinking?.ToString() ??
            ToolUse?.ToString() ??
            ToolResult?.ToString() ??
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
            ToolAddition?.ToString() ??
            ToolRemoval?.ToString() ??
            McpToolListing?.ToString() ??
            Fallback?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && IsToolAddition && !IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && IsToolRemoval && !IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && IsMcpToolListing && !IsFallback || !IsText && !IsImage && !IsDocument && !IsSearchResult && !IsThinking && !IsRedactedThinking && !IsToolUse && !IsToolResult && !IsServerToolUse && !IsWebSearchToolResult && !IsWebFetchToolResult && !IsAdvisorToolResult && !IsCodeExecutionToolResult && !IsBashCodeExecutionToolResult && !IsTextEditorCodeExecutionToolResult && !IsToolSearchToolResult && !IsMcpToolUse && !IsMcpToolResult && !IsContainerUpload && !IsCompaction && !IsToolAddition && !IsToolRemoval && !IsMcpToolListing && IsFallback;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaRequestTextBlock, TResult>? text = null,
            global::System.Func<global::Anthropic.BetaRequestImageBlock, TResult>? image = null,
            global::System.Func<global::Anthropic.BetaRequestDocumentBlock, TResult>? document = null,
            global::System.Func<global::Anthropic.BetaRequestSearchResultBlock, TResult>? searchResult = null,
            global::System.Func<global::Anthropic.BetaRequestThinkingBlock, TResult>? thinking = null,
            global::System.Func<global::Anthropic.BetaRequestRedactedThinkingBlock, TResult>? redactedThinking = null,
            global::System.Func<global::Anthropic.BetaRequestToolUseBlock, TResult>? toolUse = null,
            global::System.Func<global::Anthropic.BetaRequestToolResultBlock, TResult>? toolResult = null,
            global::System.Func<global::Anthropic.BetaRequestServerToolUseBlock, TResult>? serverToolUse = null,
            global::System.Func<global::Anthropic.BetaRequestWebSearchToolResultBlock, TResult>? webSearchToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestWebFetchToolResultBlock, TResult>? webFetchToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestAdvisorToolResultBlock, TResult>? advisorToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestCodeExecutionToolResultBlock, TResult>? codeExecutionToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock, TResult>? bashCodeExecutionToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock, TResult>? textEditorCodeExecutionToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestToolSearchToolResultBlock, TResult>? toolSearchToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestMCPToolUseBlock, TResult>? mcpToolUse = null,
            global::System.Func<global::Anthropic.BetaRequestMCPToolResultBlock, TResult>? mcpToolResult = null,
            global::System.Func<global::Anthropic.BetaRequestContainerUploadBlock, TResult>? containerUpload = null,
            global::System.Func<global::Anthropic.BetaRequestCompactionBlock, TResult>? compaction = null,
            global::System.Func<global::Anthropic.BetaRequestToolAdditionBlock, TResult>? toolAddition = null,
            global::System.Func<global::Anthropic.BetaRequestToolRemovalBlock, TResult>? toolRemoval = null,
            global::System.Func<global::Anthropic.BetaRequestMCPToolListingBlock, TResult>? mcpToolListing = null,
            global::System.Func<global::Anthropic.BetaRequestFallbackBlock, TResult>? fallback = null,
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
            else if (Image is { } __value1 && image != null)
            {
                return image(__value1);
            }
            else if (Document is { } __value2 && document != null)
            {
                return document(__value2);
            }
            else if (SearchResult is { } __value3 && searchResult != null)
            {
                return searchResult(__value3);
            }
            else if (Thinking is { } __value4 && thinking != null)
            {
                return thinking(__value4);
            }
            else if (RedactedThinking is { } __value5 && redactedThinking != null)
            {
                return redactedThinking(__value5);
            }
            else if (ToolUse is { } __value6 && toolUse != null)
            {
                return toolUse(__value6);
            }
            else if (ToolResult is { } __value7 && toolResult != null)
            {
                return toolResult(__value7);
            }
            else if (ServerToolUse is { } __value8 && serverToolUse != null)
            {
                return serverToolUse(__value8);
            }
            else if (WebSearchToolResult is { } __value9 && webSearchToolResult != null)
            {
                return webSearchToolResult(__value9);
            }
            else if (WebFetchToolResult is { } __value10 && webFetchToolResult != null)
            {
                return webFetchToolResult(__value10);
            }
            else if (AdvisorToolResult is { } __value11 && advisorToolResult != null)
            {
                return advisorToolResult(__value11);
            }
            else if (CodeExecutionToolResult is { } __value12 && codeExecutionToolResult != null)
            {
                return codeExecutionToolResult(__value12);
            }
            else if (BashCodeExecutionToolResult is { } __value13 && bashCodeExecutionToolResult != null)
            {
                return bashCodeExecutionToolResult(__value13);
            }
            else if (TextEditorCodeExecutionToolResult is { } __value14 && textEditorCodeExecutionToolResult != null)
            {
                return textEditorCodeExecutionToolResult(__value14);
            }
            else if (ToolSearchToolResult is { } __value15 && toolSearchToolResult != null)
            {
                return toolSearchToolResult(__value15);
            }
            else if (McpToolUse is { } __value16 && mcpToolUse != null)
            {
                return mcpToolUse(__value16);
            }
            else if (McpToolResult is { } __value17 && mcpToolResult != null)
            {
                return mcpToolResult(__value17);
            }
            else if (ContainerUpload is { } __value18 && containerUpload != null)
            {
                return containerUpload(__value18);
            }
            else if (Compaction is { } __value19 && compaction != null)
            {
                return compaction(__value19);
            }
            else if (ToolAddition is { } __value20 && toolAddition != null)
            {
                return toolAddition(__value20);
            }
            else if (ToolRemoval is { } __value21 && toolRemoval != null)
            {
                return toolRemoval(__value21);
            }
            else if (McpToolListing is { } __value22 && mcpToolListing != null)
            {
                return mcpToolListing(__value22);
            }
            else if (Fallback is { } __value23 && fallback != null)
            {
                return fallback(__value23);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaRequestTextBlock>? text = null,

            global::System.Action<global::Anthropic.BetaRequestImageBlock>? image = null,

            global::System.Action<global::Anthropic.BetaRequestDocumentBlock>? document = null,

            global::System.Action<global::Anthropic.BetaRequestSearchResultBlock>? searchResult = null,

            global::System.Action<global::Anthropic.BetaRequestThinkingBlock>? thinking = null,

            global::System.Action<global::Anthropic.BetaRequestRedactedThinkingBlock>? redactedThinking = null,

            global::System.Action<global::Anthropic.BetaRequestToolUseBlock>? toolUse = null,

            global::System.Action<global::Anthropic.BetaRequestToolResultBlock>? toolResult = null,

            global::System.Action<global::Anthropic.BetaRequestServerToolUseBlock>? serverToolUse = null,

            global::System.Action<global::Anthropic.BetaRequestWebSearchToolResultBlock>? webSearchToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestWebFetchToolResultBlock>? webFetchToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestAdvisorToolResultBlock>? advisorToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestCodeExecutionToolResultBlock>? codeExecutionToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock>? bashCodeExecutionToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock>? textEditorCodeExecutionToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestToolSearchToolResultBlock>? toolSearchToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestMCPToolUseBlock>? mcpToolUse = null,

            global::System.Action<global::Anthropic.BetaRequestMCPToolResultBlock>? mcpToolResult = null,

            global::System.Action<global::Anthropic.BetaRequestContainerUploadBlock>? containerUpload = null,

            global::System.Action<global::Anthropic.BetaRequestCompactionBlock>? compaction = null,

            global::System.Action<global::Anthropic.BetaRequestToolAdditionBlock>? toolAddition = null,

            global::System.Action<global::Anthropic.BetaRequestToolRemovalBlock>? toolRemoval = null,

            global::System.Action<global::Anthropic.BetaRequestMCPToolListingBlock>? mcpToolListing = null,

            global::System.Action<global::Anthropic.BetaRequestFallbackBlock>? fallback = null,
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
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
            else if (Document is { } __value2)
            {
                document?.Invoke(__value2);
            }
            else if (SearchResult is { } __value3)
            {
                searchResult?.Invoke(__value3);
            }
            else if (Thinking is { } __value4)
            {
                thinking?.Invoke(__value4);
            }
            else if (RedactedThinking is { } __value5)
            {
                redactedThinking?.Invoke(__value5);
            }
            else if (ToolUse is { } __value6)
            {
                toolUse?.Invoke(__value6);
            }
            else if (ToolResult is { } __value7)
            {
                toolResult?.Invoke(__value7);
            }
            else if (ServerToolUse is { } __value8)
            {
                serverToolUse?.Invoke(__value8);
            }
            else if (WebSearchToolResult is { } __value9)
            {
                webSearchToolResult?.Invoke(__value9);
            }
            else if (WebFetchToolResult is { } __value10)
            {
                webFetchToolResult?.Invoke(__value10);
            }
            else if (AdvisorToolResult is { } __value11)
            {
                advisorToolResult?.Invoke(__value11);
            }
            else if (CodeExecutionToolResult is { } __value12)
            {
                codeExecutionToolResult?.Invoke(__value12);
            }
            else if (BashCodeExecutionToolResult is { } __value13)
            {
                bashCodeExecutionToolResult?.Invoke(__value13);
            }
            else if (TextEditorCodeExecutionToolResult is { } __value14)
            {
                textEditorCodeExecutionToolResult?.Invoke(__value14);
            }
            else if (ToolSearchToolResult is { } __value15)
            {
                toolSearchToolResult?.Invoke(__value15);
            }
            else if (McpToolUse is { } __value16)
            {
                mcpToolUse?.Invoke(__value16);
            }
            else if (McpToolResult is { } __value17)
            {
                mcpToolResult?.Invoke(__value17);
            }
            else if (ContainerUpload is { } __value18)
            {
                containerUpload?.Invoke(__value18);
            }
            else if (Compaction is { } __value19)
            {
                compaction?.Invoke(__value19);
            }
            else if (ToolAddition is { } __value20)
            {
                toolAddition?.Invoke(__value20);
            }
            else if (ToolRemoval is { } __value21)
            {
                toolRemoval?.Invoke(__value21);
            }
            else if (McpToolListing is { } __value22)
            {
                mcpToolListing?.Invoke(__value22);
            }
            else if (Fallback is { } __value23)
            {
                fallback?.Invoke(__value23);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaRequestTextBlock>? text = null,
            global::System.Action<global::Anthropic.BetaRequestImageBlock>? image = null,
            global::System.Action<global::Anthropic.BetaRequestDocumentBlock>? document = null,
            global::System.Action<global::Anthropic.BetaRequestSearchResultBlock>? searchResult = null,
            global::System.Action<global::Anthropic.BetaRequestThinkingBlock>? thinking = null,
            global::System.Action<global::Anthropic.BetaRequestRedactedThinkingBlock>? redactedThinking = null,
            global::System.Action<global::Anthropic.BetaRequestToolUseBlock>? toolUse = null,
            global::System.Action<global::Anthropic.BetaRequestToolResultBlock>? toolResult = null,
            global::System.Action<global::Anthropic.BetaRequestServerToolUseBlock>? serverToolUse = null,
            global::System.Action<global::Anthropic.BetaRequestWebSearchToolResultBlock>? webSearchToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestWebFetchToolResultBlock>? webFetchToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestAdvisorToolResultBlock>? advisorToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestCodeExecutionToolResultBlock>? codeExecutionToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock>? bashCodeExecutionToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock>? textEditorCodeExecutionToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestToolSearchToolResultBlock>? toolSearchToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestMCPToolUseBlock>? mcpToolUse = null,
            global::System.Action<global::Anthropic.BetaRequestMCPToolResultBlock>? mcpToolResult = null,
            global::System.Action<global::Anthropic.BetaRequestContainerUploadBlock>? containerUpload = null,
            global::System.Action<global::Anthropic.BetaRequestCompactionBlock>? compaction = null,
            global::System.Action<global::Anthropic.BetaRequestToolAdditionBlock>? toolAddition = null,
            global::System.Action<global::Anthropic.BetaRequestToolRemovalBlock>? toolRemoval = null,
            global::System.Action<global::Anthropic.BetaRequestMCPToolListingBlock>? mcpToolListing = null,
            global::System.Action<global::Anthropic.BetaRequestFallbackBlock>? fallback = null,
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
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
            else if (Document is { } __value2)
            {
                document?.Invoke(__value2);
            }
            else if (SearchResult is { } __value3)
            {
                searchResult?.Invoke(__value3);
            }
            else if (Thinking is { } __value4)
            {
                thinking?.Invoke(__value4);
            }
            else if (RedactedThinking is { } __value5)
            {
                redactedThinking?.Invoke(__value5);
            }
            else if (ToolUse is { } __value6)
            {
                toolUse?.Invoke(__value6);
            }
            else if (ToolResult is { } __value7)
            {
                toolResult?.Invoke(__value7);
            }
            else if (ServerToolUse is { } __value8)
            {
                serverToolUse?.Invoke(__value8);
            }
            else if (WebSearchToolResult is { } __value9)
            {
                webSearchToolResult?.Invoke(__value9);
            }
            else if (WebFetchToolResult is { } __value10)
            {
                webFetchToolResult?.Invoke(__value10);
            }
            else if (AdvisorToolResult is { } __value11)
            {
                advisorToolResult?.Invoke(__value11);
            }
            else if (CodeExecutionToolResult is { } __value12)
            {
                codeExecutionToolResult?.Invoke(__value12);
            }
            else if (BashCodeExecutionToolResult is { } __value13)
            {
                bashCodeExecutionToolResult?.Invoke(__value13);
            }
            else if (TextEditorCodeExecutionToolResult is { } __value14)
            {
                textEditorCodeExecutionToolResult?.Invoke(__value14);
            }
            else if (ToolSearchToolResult is { } __value15)
            {
                toolSearchToolResult?.Invoke(__value15);
            }
            else if (McpToolUse is { } __value16)
            {
                mcpToolUse?.Invoke(__value16);
            }
            else if (McpToolResult is { } __value17)
            {
                mcpToolResult?.Invoke(__value17);
            }
            else if (ContainerUpload is { } __value18)
            {
                containerUpload?.Invoke(__value18);
            }
            else if (Compaction is { } __value19)
            {
                compaction?.Invoke(__value19);
            }
            else if (ToolAddition is { } __value20)
            {
                toolAddition?.Invoke(__value20);
            }
            else if (ToolRemoval is { } __value21)
            {
                toolRemoval?.Invoke(__value21);
            }
            else if (McpToolListing is { } __value22)
            {
                mcpToolListing?.Invoke(__value22);
            }
            else if (Fallback is { } __value23)
            {
                fallback?.Invoke(__value23);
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
                typeof(global::Anthropic.BetaRequestTextBlock),
                Image,
                typeof(global::Anthropic.BetaRequestImageBlock),
                Document,
                typeof(global::Anthropic.BetaRequestDocumentBlock),
                SearchResult,
                typeof(global::Anthropic.BetaRequestSearchResultBlock),
                Thinking,
                typeof(global::Anthropic.BetaRequestThinkingBlock),
                RedactedThinking,
                typeof(global::Anthropic.BetaRequestRedactedThinkingBlock),
                ToolUse,
                typeof(global::Anthropic.BetaRequestToolUseBlock),
                ToolResult,
                typeof(global::Anthropic.BetaRequestToolResultBlock),
                ServerToolUse,
                typeof(global::Anthropic.BetaRequestServerToolUseBlock),
                WebSearchToolResult,
                typeof(global::Anthropic.BetaRequestWebSearchToolResultBlock),
                WebFetchToolResult,
                typeof(global::Anthropic.BetaRequestWebFetchToolResultBlock),
                AdvisorToolResult,
                typeof(global::Anthropic.BetaRequestAdvisorToolResultBlock),
                CodeExecutionToolResult,
                typeof(global::Anthropic.BetaRequestCodeExecutionToolResultBlock),
                BashCodeExecutionToolResult,
                typeof(global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock),
                TextEditorCodeExecutionToolResult,
                typeof(global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock),
                ToolSearchToolResult,
                typeof(global::Anthropic.BetaRequestToolSearchToolResultBlock),
                McpToolUse,
                typeof(global::Anthropic.BetaRequestMCPToolUseBlock),
                McpToolResult,
                typeof(global::Anthropic.BetaRequestMCPToolResultBlock),
                ContainerUpload,
                typeof(global::Anthropic.BetaRequestContainerUploadBlock),
                Compaction,
                typeof(global::Anthropic.BetaRequestCompactionBlock),
                ToolAddition,
                typeof(global::Anthropic.BetaRequestToolAdditionBlock),
                ToolRemoval,
                typeof(global::Anthropic.BetaRequestToolRemovalBlock),
                McpToolListing,
                typeof(global::Anthropic.BetaRequestMCPToolListingBlock),
                Fallback,
                typeof(global::Anthropic.BetaRequestFallbackBlock),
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
        public bool Equals(BetaInputContentBlock other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestTextBlock?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestImageBlock?>.Default.Equals(Image, other.Image) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestDocumentBlock?>.Default.Equals(Document, other.Document) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestSearchResultBlock?>.Default.Equals(SearchResult, other.SearchResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestThinkingBlock?>.Default.Equals(Thinking, other.Thinking) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestRedactedThinkingBlock?>.Default.Equals(RedactedThinking, other.RedactedThinking) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestToolUseBlock?>.Default.Equals(ToolUse, other.ToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestToolResultBlock?>.Default.Equals(ToolResult, other.ToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestServerToolUseBlock?>.Default.Equals(ServerToolUse, other.ServerToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestWebSearchToolResultBlock?>.Default.Equals(WebSearchToolResult, other.WebSearchToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestWebFetchToolResultBlock?>.Default.Equals(WebFetchToolResult, other.WebFetchToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestAdvisorToolResultBlock?>.Default.Equals(AdvisorToolResult, other.AdvisorToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestCodeExecutionToolResultBlock?>.Default.Equals(CodeExecutionToolResult, other.CodeExecutionToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestBashCodeExecutionToolResultBlock?>.Default.Equals(BashCodeExecutionToolResult, other.BashCodeExecutionToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestTextEditorCodeExecutionToolResultBlock?>.Default.Equals(TextEditorCodeExecutionToolResult, other.TextEditorCodeExecutionToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestToolSearchToolResultBlock?>.Default.Equals(ToolSearchToolResult, other.ToolSearchToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestMCPToolUseBlock?>.Default.Equals(McpToolUse, other.McpToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestMCPToolResultBlock?>.Default.Equals(McpToolResult, other.McpToolResult) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestContainerUploadBlock?>.Default.Equals(ContainerUpload, other.ContainerUpload) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestCompactionBlock?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestToolAdditionBlock?>.Default.Equals(ToolAddition, other.ToolAddition) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestToolRemovalBlock?>.Default.Equals(ToolRemoval, other.ToolRemoval) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestMCPToolListingBlock?>.Default.Equals(McpToolListing, other.McpToolListing) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestFallbackBlock?>.Default.Equals(Fallback, other.Fallback)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaInputContentBlock obj1, BetaInputContentBlock obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaInputContentBlock>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaInputContentBlock obj1, BetaInputContentBlock obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaInputContentBlock o && Equals(o);
        }
    }
}
