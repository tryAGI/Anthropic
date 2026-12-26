#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaStopDetails : global::System.IEquatable<BetaStopDetails>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaStopDetailsDiscriminatorType? Type { get; }

        /// <summary>
        /// Structured information about a refusal.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRefusalStopDetails? Refusal { get; init; }
#else
        public global::Anthropic.BetaRefusalStopDetails? Refusal { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Refusal))]
#endif
        public bool IsRefusal => Refusal != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRefusal(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaRefusalStopDetails? value)
        {
            value = Refusal;
            return IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRefusalStopDetails PickRefusal() => Refusal is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Refusal' but the value was {ToString()}.");

        /// <summary>
        /// The server paused the turn. The caller continues it by sending the request again with the response's content at the end of `messages` in an `assistant` message. That request also sends the token, or disables `resumption`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaPauseStopDetails? PauseTurn { get; init; }
#else
        public global::Anthropic.BetaPauseStopDetails? PauseTurn { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PauseTurn))]
#endif
        public bool IsPauseTurn => PauseTurn != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPauseTurn(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaPauseStopDetails? value)
        {
            value = PauseTurn;
            return IsPauseTurn;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaPauseStopDetails PickPauseTurn() => PauseTurn is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PauseTurn' but the value was {ToString()}.");

        /// <summary>
        /// The response reached `max_tokens`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaMaxTokensStopDetails? MaxTokens { get; init; }
#else
        public global::Anthropic.BetaMaxTokensStopDetails? MaxTokens { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MaxTokens))]
#endif
        public bool IsMaxTokens => MaxTokens != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMaxTokens(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaMaxTokensStopDetails? value)
        {
            value = MaxTokens;
            return IsMaxTokens;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaMaxTokensStopDetails PickMaxTokens() => MaxTokens is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MaxTokens' but the value was {ToString()}.");

        /// <summary>
        /// The response reached the server timeout.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaServerTimeoutStopDetails? ServerTimeout { get; init; }
#else
        public global::Anthropic.BetaServerTimeoutStopDetails? ServerTimeout { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServerTimeout))]
#endif
        public bool IsServerTimeout => ServerTimeout != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServerTimeout(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaServerTimeoutStopDetails? value)
        {
            value = ServerTimeout;
            return IsServerTimeout;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaServerTimeoutStopDetails PickServerTimeout() => ServerTimeout is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServerTimeout' but the value was {ToString()}.");

        /// <summary>
        /// The model reached a natural stopping point.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaEndTurnStopDetails? EndTurn { get; init; }
#else
        public global::Anthropic.BetaEndTurnStopDetails? EndTurn { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EndTurn))]
#endif
        public bool IsEndTurn => EndTurn != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEndTurn(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaEndTurnStopDetails? value)
        {
            value = EndTurn;
            return IsEndTurn;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaEndTurnStopDetails PickEndTurn() => EndTurn is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EndTurn' but the value was {ToString()}.");

        /// <summary>
        /// The model called one or more tools.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaToolUseStopDetails? ToolUse { get; init; }
#else
        public global::Anthropic.BetaToolUseStopDetails? ToolUse { get; }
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
            out global::Anthropic.BetaToolUseStopDetails? value)
        {
            value = ToolUse;
            return IsToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaToolUseStopDetails PickToolUse() => ToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolUse' but the value was {ToString()}.");

        /// <summary>
        /// The model wrote a stop sequence.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaStopSequenceStopDetails? StopSequence { get; init; }
#else
        public global::Anthropic.BetaStopSequenceStopDetails? StopSequence { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(StopSequence))]
#endif
        public bool IsStopSequence => StopSequence != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStopSequence(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaStopSequenceStopDetails? value)
        {
            value = StopSequence;
            return IsStopSequence;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaStopSequenceStopDetails PickStopSequence() => StopSequence is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'StopSequence' but the value was {ToString()}.");

        /// <summary>
        /// The server compacted the conversation.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaCompactionStopDetails? Compaction { get; init; }
#else
        public global::Anthropic.BetaCompactionStopDetails? Compaction { get; }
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
            out global::Anthropic.BetaCompactionStopDetails? value)
        {
            value = Compaction;
            return IsCompaction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaCompactionStopDetails PickCompaction() => Compaction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Compaction' but the value was {ToString()}.");

        /// <summary>
        /// The turn filled the model's context window.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaModelContextWindowExceededStopDetails? ModelContextWindowExceeded { get; init; }
#else
        public global::Anthropic.BetaModelContextWindowExceededStopDetails? ModelContextWindowExceeded { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ModelContextWindowExceeded))]
#endif
        public bool IsModelContextWindowExceeded => ModelContextWindowExceeded != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModelContextWindowExceeded(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaModelContextWindowExceededStopDetails? value)
        {
            value = ModelContextWindowExceeded;
            return IsModelContextWindowExceeded;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaModelContextWindowExceededStopDetails PickModelContextWindowExceeded() => ModelContextWindowExceeded is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ModelContextWindowExceeded' but the value was {ToString()}.");

        /// <summary>
        /// The model's output didn't match your schema.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaSchemaEnforcementFailedStopDetails? SchemaEnforcementFailed { get; init; }
#else
        public global::Anthropic.BetaSchemaEnforcementFailedStopDetails? SchemaEnforcementFailed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SchemaEnforcementFailed))]
#endif
        public bool IsSchemaEnforcementFailed => SchemaEnforcementFailed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSchemaEnforcementFailed(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaSchemaEnforcementFailedStopDetails? value)
        {
            value = SchemaEnforcementFailed;
            return IsSchemaEnforcementFailed;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSchemaEnforcementFailedStopDetails PickSchemaEnforcementFailed() => SchemaEnforcementFailed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SchemaEnforcementFailed' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaRefusalStopDetails value) => new BetaStopDetails((global::Anthropic.BetaRefusalStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRefusalStopDetails?(BetaStopDetails @this) => @this.Refusal;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaRefusalStopDetails? value)
        {
            Refusal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromRefusal(global::Anthropic.BetaRefusalStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaPauseStopDetails value) => new BetaStopDetails((global::Anthropic.BetaPauseStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaPauseStopDetails?(BetaStopDetails @this) => @this.PauseTurn;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaPauseStopDetails? value)
        {
            PauseTurn = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromPauseTurn(global::Anthropic.BetaPauseStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaMaxTokensStopDetails value) => new BetaStopDetails((global::Anthropic.BetaMaxTokensStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaMaxTokensStopDetails?(BetaStopDetails @this) => @this.MaxTokens;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaMaxTokensStopDetails? value)
        {
            MaxTokens = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromMaxTokens(global::Anthropic.BetaMaxTokensStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaServerTimeoutStopDetails value) => new BetaStopDetails((global::Anthropic.BetaServerTimeoutStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaServerTimeoutStopDetails?(BetaStopDetails @this) => @this.ServerTimeout;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaServerTimeoutStopDetails? value)
        {
            ServerTimeout = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromServerTimeout(global::Anthropic.BetaServerTimeoutStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaEndTurnStopDetails value) => new BetaStopDetails((global::Anthropic.BetaEndTurnStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaEndTurnStopDetails?(BetaStopDetails @this) => @this.EndTurn;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaEndTurnStopDetails? value)
        {
            EndTurn = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromEndTurn(global::Anthropic.BetaEndTurnStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaToolUseStopDetails value) => new BetaStopDetails((global::Anthropic.BetaToolUseStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaToolUseStopDetails?(BetaStopDetails @this) => @this.ToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaToolUseStopDetails? value)
        {
            ToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromToolUse(global::Anthropic.BetaToolUseStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaStopSequenceStopDetails value) => new BetaStopDetails((global::Anthropic.BetaStopSequenceStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaStopSequenceStopDetails?(BetaStopDetails @this) => @this.StopSequence;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaStopSequenceStopDetails? value)
        {
            StopSequence = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromStopSequence(global::Anthropic.BetaStopSequenceStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaCompactionStopDetails value) => new BetaStopDetails((global::Anthropic.BetaCompactionStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaCompactionStopDetails?(BetaStopDetails @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaCompactionStopDetails? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromCompaction(global::Anthropic.BetaCompactionStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaModelContextWindowExceededStopDetails value) => new BetaStopDetails((global::Anthropic.BetaModelContextWindowExceededStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaModelContextWindowExceededStopDetails?(BetaStopDetails @this) => @this.ModelContextWindowExceeded;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaModelContextWindowExceededStopDetails? value)
        {
            ModelContextWindowExceeded = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromModelContextWindowExceeded(global::Anthropic.BetaModelContextWindowExceededStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetails(global::Anthropic.BetaSchemaEnforcementFailedStopDetails value) => new BetaStopDetails((global::Anthropic.BetaSchemaEnforcementFailedStopDetails?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaSchemaEnforcementFailedStopDetails?(BetaStopDetails @this) => @this.SchemaEnforcementFailed;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(global::Anthropic.BetaSchemaEnforcementFailedStopDetails? value)
        {
            SchemaEnforcementFailed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetails FromSchemaEnforcementFailed(global::Anthropic.BetaSchemaEnforcementFailedStopDetails? value) => new BetaStopDetails(value);

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetails(
            global::Anthropic.BetaStopDetailsDiscriminatorType? type,
            global::Anthropic.BetaRefusalStopDetails? refusal,
            global::Anthropic.BetaPauseStopDetails? pauseTurn,
            global::Anthropic.BetaMaxTokensStopDetails? maxTokens,
            global::Anthropic.BetaServerTimeoutStopDetails? serverTimeout,
            global::Anthropic.BetaEndTurnStopDetails? endTurn,
            global::Anthropic.BetaToolUseStopDetails? toolUse,
            global::Anthropic.BetaStopSequenceStopDetails? stopSequence,
            global::Anthropic.BetaCompactionStopDetails? compaction,
            global::Anthropic.BetaModelContextWindowExceededStopDetails? modelContextWindowExceeded,
            global::Anthropic.BetaSchemaEnforcementFailedStopDetails? schemaEnforcementFailed
            )
        {
            Type = type;

            Refusal = refusal;
            PauseTurn = pauseTurn;
            MaxTokens = maxTokens;
            ServerTimeout = serverTimeout;
            EndTurn = endTurn;
            ToolUse = toolUse;
            StopSequence = stopSequence;
            Compaction = compaction;
            ModelContextWindowExceeded = modelContextWindowExceeded;
            SchemaEnforcementFailed = schemaEnforcementFailed;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SchemaEnforcementFailed as object ??
            ModelContextWindowExceeded as object ??
            Compaction as object ??
            StopSequence as object ??
            ToolUse as object ??
            EndTurn as object ??
            ServerTimeout as object ??
            MaxTokens as object ??
            PauseTurn as object ??
            Refusal as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Refusal?.ToString() ??
            PauseTurn?.ToString() ??
            MaxTokens?.ToString() ??
            ServerTimeout?.ToString() ??
            EndTurn?.ToString() ??
            ToolUse?.ToString() ??
            StopSequence?.ToString() ??
            Compaction?.ToString() ??
            ModelContextWindowExceeded?.ToString() ??
            SchemaEnforcementFailed?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsRefusal && !IsPauseTurn && !IsMaxTokens && !IsServerTimeout && !IsEndTurn && !IsToolUse && !IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && IsPauseTurn && !IsMaxTokens && !IsServerTimeout && !IsEndTurn && !IsToolUse && !IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && IsMaxTokens && !IsServerTimeout && !IsEndTurn && !IsToolUse && !IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && !IsMaxTokens && IsServerTimeout && !IsEndTurn && !IsToolUse && !IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && !IsMaxTokens && !IsServerTimeout && IsEndTurn && !IsToolUse && !IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && !IsMaxTokens && !IsServerTimeout && !IsEndTurn && IsToolUse && !IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && !IsMaxTokens && !IsServerTimeout && !IsEndTurn && !IsToolUse && IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && !IsMaxTokens && !IsServerTimeout && !IsEndTurn && !IsToolUse && !IsStopSequence && IsCompaction && !IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && !IsMaxTokens && !IsServerTimeout && !IsEndTurn && !IsToolUse && !IsStopSequence && !IsCompaction && IsModelContextWindowExceeded && !IsSchemaEnforcementFailed || !IsRefusal && !IsPauseTurn && !IsMaxTokens && !IsServerTimeout && !IsEndTurn && !IsToolUse && !IsStopSequence && !IsCompaction && !IsModelContextWindowExceeded && IsSchemaEnforcementFailed;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaRefusalStopDetails, TResult>? refusal = null,
            global::System.Func<global::Anthropic.BetaPauseStopDetails, TResult>? pauseTurn = null,
            global::System.Func<global::Anthropic.BetaMaxTokensStopDetails, TResult>? maxTokens = null,
            global::System.Func<global::Anthropic.BetaServerTimeoutStopDetails, TResult>? serverTimeout = null,
            global::System.Func<global::Anthropic.BetaEndTurnStopDetails, TResult>? endTurn = null,
            global::System.Func<global::Anthropic.BetaToolUseStopDetails, TResult>? toolUse = null,
            global::System.Func<global::Anthropic.BetaStopSequenceStopDetails, TResult>? stopSequence = null,
            global::System.Func<global::Anthropic.BetaCompactionStopDetails, TResult>? compaction = null,
            global::System.Func<global::Anthropic.BetaModelContextWindowExceededStopDetails, TResult>? modelContextWindowExceeded = null,
            global::System.Func<global::Anthropic.BetaSchemaEnforcementFailedStopDetails, TResult>? schemaEnforcementFailed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Refusal is { } __value0 && refusal != null)
            {
                return refusal(__value0);
            }
            else if (PauseTurn is { } __value1 && pauseTurn != null)
            {
                return pauseTurn(__value1);
            }
            else if (MaxTokens is { } __value2 && maxTokens != null)
            {
                return maxTokens(__value2);
            }
            else if (ServerTimeout is { } __value3 && serverTimeout != null)
            {
                return serverTimeout(__value3);
            }
            else if (EndTurn is { } __value4 && endTurn != null)
            {
                return endTurn(__value4);
            }
            else if (ToolUse is { } __value5 && toolUse != null)
            {
                return toolUse(__value5);
            }
            else if (StopSequence is { } __value6 && stopSequence != null)
            {
                return stopSequence(__value6);
            }
            else if (Compaction is { } __value7 && compaction != null)
            {
                return compaction(__value7);
            }
            else if (ModelContextWindowExceeded is { } __value8 && modelContextWindowExceeded != null)
            {
                return modelContextWindowExceeded(__value8);
            }
            else if (SchemaEnforcementFailed is { } __value9 && schemaEnforcementFailed != null)
            {
                return schemaEnforcementFailed(__value9);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaRefusalStopDetails>? refusal = null,

            global::System.Action<global::Anthropic.BetaPauseStopDetails>? pauseTurn = null,

            global::System.Action<global::Anthropic.BetaMaxTokensStopDetails>? maxTokens = null,

            global::System.Action<global::Anthropic.BetaServerTimeoutStopDetails>? serverTimeout = null,

            global::System.Action<global::Anthropic.BetaEndTurnStopDetails>? endTurn = null,

            global::System.Action<global::Anthropic.BetaToolUseStopDetails>? toolUse = null,

            global::System.Action<global::Anthropic.BetaStopSequenceStopDetails>? stopSequence = null,

            global::System.Action<global::Anthropic.BetaCompactionStopDetails>? compaction = null,

            global::System.Action<global::Anthropic.BetaModelContextWindowExceededStopDetails>? modelContextWindowExceeded = null,

            global::System.Action<global::Anthropic.BetaSchemaEnforcementFailedStopDetails>? schemaEnforcementFailed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Refusal is { } __value0)
            {
                refusal?.Invoke(__value0);
            }
            else if (PauseTurn is { } __value1)
            {
                pauseTurn?.Invoke(__value1);
            }
            else if (MaxTokens is { } __value2)
            {
                maxTokens?.Invoke(__value2);
            }
            else if (ServerTimeout is { } __value3)
            {
                serverTimeout?.Invoke(__value3);
            }
            else if (EndTurn is { } __value4)
            {
                endTurn?.Invoke(__value4);
            }
            else if (ToolUse is { } __value5)
            {
                toolUse?.Invoke(__value5);
            }
            else if (StopSequence is { } __value6)
            {
                stopSequence?.Invoke(__value6);
            }
            else if (Compaction is { } __value7)
            {
                compaction?.Invoke(__value7);
            }
            else if (ModelContextWindowExceeded is { } __value8)
            {
                modelContextWindowExceeded?.Invoke(__value8);
            }
            else if (SchemaEnforcementFailed is { } __value9)
            {
                schemaEnforcementFailed?.Invoke(__value9);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaRefusalStopDetails>? refusal = null,
            global::System.Action<global::Anthropic.BetaPauseStopDetails>? pauseTurn = null,
            global::System.Action<global::Anthropic.BetaMaxTokensStopDetails>? maxTokens = null,
            global::System.Action<global::Anthropic.BetaServerTimeoutStopDetails>? serverTimeout = null,
            global::System.Action<global::Anthropic.BetaEndTurnStopDetails>? endTurn = null,
            global::System.Action<global::Anthropic.BetaToolUseStopDetails>? toolUse = null,
            global::System.Action<global::Anthropic.BetaStopSequenceStopDetails>? stopSequence = null,
            global::System.Action<global::Anthropic.BetaCompactionStopDetails>? compaction = null,
            global::System.Action<global::Anthropic.BetaModelContextWindowExceededStopDetails>? modelContextWindowExceeded = null,
            global::System.Action<global::Anthropic.BetaSchemaEnforcementFailedStopDetails>? schemaEnforcementFailed = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Refusal is { } __value0)
            {
                refusal?.Invoke(__value0);
            }
            else if (PauseTurn is { } __value1)
            {
                pauseTurn?.Invoke(__value1);
            }
            else if (MaxTokens is { } __value2)
            {
                maxTokens?.Invoke(__value2);
            }
            else if (ServerTimeout is { } __value3)
            {
                serverTimeout?.Invoke(__value3);
            }
            else if (EndTurn is { } __value4)
            {
                endTurn?.Invoke(__value4);
            }
            else if (ToolUse is { } __value5)
            {
                toolUse?.Invoke(__value5);
            }
            else if (StopSequence is { } __value6)
            {
                stopSequence?.Invoke(__value6);
            }
            else if (Compaction is { } __value7)
            {
                compaction?.Invoke(__value7);
            }
            else if (ModelContextWindowExceeded is { } __value8)
            {
                modelContextWindowExceeded?.Invoke(__value8);
            }
            else if (SchemaEnforcementFailed is { } __value9)
            {
                schemaEnforcementFailed?.Invoke(__value9);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Refusal,
                typeof(global::Anthropic.BetaRefusalStopDetails),
                PauseTurn,
                typeof(global::Anthropic.BetaPauseStopDetails),
                MaxTokens,
                typeof(global::Anthropic.BetaMaxTokensStopDetails),
                ServerTimeout,
                typeof(global::Anthropic.BetaServerTimeoutStopDetails),
                EndTurn,
                typeof(global::Anthropic.BetaEndTurnStopDetails),
                ToolUse,
                typeof(global::Anthropic.BetaToolUseStopDetails),
                StopSequence,
                typeof(global::Anthropic.BetaStopSequenceStopDetails),
                Compaction,
                typeof(global::Anthropic.BetaCompactionStopDetails),
                ModelContextWindowExceeded,
                typeof(global::Anthropic.BetaModelContextWindowExceededStopDetails),
                SchemaEnforcementFailed,
                typeof(global::Anthropic.BetaSchemaEnforcementFailedStopDetails),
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
        public bool Equals(BetaStopDetails other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRefusalStopDetails?>.Default.Equals(Refusal, other.Refusal) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaPauseStopDetails?>.Default.Equals(PauseTurn, other.PauseTurn) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaMaxTokensStopDetails?>.Default.Equals(MaxTokens, other.MaxTokens) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaServerTimeoutStopDetails?>.Default.Equals(ServerTimeout, other.ServerTimeout) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaEndTurnStopDetails?>.Default.Equals(EndTurn, other.EndTurn) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaToolUseStopDetails?>.Default.Equals(ToolUse, other.ToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaStopSequenceStopDetails?>.Default.Equals(StopSequence, other.StopSequence) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaCompactionStopDetails?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaModelContextWindowExceededStopDetails?>.Default.Equals(ModelContextWindowExceeded, other.ModelContextWindowExceeded) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaSchemaEnforcementFailedStopDetails?>.Default.Equals(SchemaEnforcementFailed, other.SchemaEnforcementFailed)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaStopDetails obj1, BetaStopDetails obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaStopDetails>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaStopDetails obj1, BetaStopDetails obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaStopDetails o && Equals(o);
        }
    }
}
