#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaIncompleteContentBlock : global::System.IEquatable<BetaIncompleteContentBlock>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIncompleteContentBlockDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIncompleteTextBlock? IncompleteText { get; init; }
#else
        public global::Anthropic.BetaIncompleteTextBlock? IncompleteText { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IncompleteText))]
#endif
        public bool IsIncompleteText => IncompleteText != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIncompleteText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaIncompleteTextBlock? value)
        {
            value = IncompleteText;
            return IsIncompleteText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIncompleteTextBlock PickIncompleteText() => IncompleteText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IncompleteText' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIncompleteThinkingBlock? IncompleteThinking { get; init; }
#else
        public global::Anthropic.BetaIncompleteThinkingBlock? IncompleteThinking { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IncompleteThinking))]
#endif
        public bool IsIncompleteThinking => IncompleteThinking != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIncompleteThinking(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaIncompleteThinkingBlock? value)
        {
            value = IncompleteThinking;
            return IsIncompleteThinking;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIncompleteThinkingBlock PickIncompleteThinking() => IncompleteThinking is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IncompleteThinking' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIncompleteToolUseBlock? IncompleteToolUse { get; init; }
#else
        public global::Anthropic.BetaIncompleteToolUseBlock? IncompleteToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IncompleteToolUse))]
#endif
        public bool IsIncompleteToolUse => IncompleteToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIncompleteToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaIncompleteToolUseBlock? value)
        {
            value = IncompleteToolUse;
            return IsIncompleteToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIncompleteToolUseBlock PickIncompleteToolUse() => IncompleteToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IncompleteToolUse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIncompleteServerToolUseBlock? IncompleteServerToolUse { get; init; }
#else
        public global::Anthropic.BetaIncompleteServerToolUseBlock? IncompleteServerToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IncompleteServerToolUse))]
#endif
        public bool IsIncompleteServerToolUse => IncompleteServerToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIncompleteServerToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaIncompleteServerToolUseBlock? value)
        {
            value = IncompleteServerToolUse;
            return IsIncompleteServerToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIncompleteServerToolUseBlock PickIncompleteServerToolUse() => IncompleteServerToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IncompleteServerToolUse' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaIncompleteMCPToolUseBlock? IncompleteMcpToolUse { get; init; }
#else
        public global::Anthropic.BetaIncompleteMCPToolUseBlock? IncompleteMcpToolUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(IncompleteMcpToolUse))]
#endif
        public bool IsIncompleteMcpToolUse => IncompleteMcpToolUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIncompleteMcpToolUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaIncompleteMCPToolUseBlock? value)
        {
            value = IncompleteMcpToolUse;
            return IsIncompleteMcpToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaIncompleteMCPToolUseBlock PickIncompleteMcpToolUse() => IncompleteMcpToolUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'IncompleteMcpToolUse' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteTextBlock value) => new BetaIncompleteContentBlock((global::Anthropic.BetaIncompleteTextBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIncompleteTextBlock?(BetaIncompleteContentBlock @this) => @this.IncompleteText;

        /// <summary>
        ///
        /// </summary>
        public BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteTextBlock? value)
        {
            IncompleteText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIncompleteContentBlock FromIncompleteText(global::Anthropic.BetaIncompleteTextBlock? value) => new BetaIncompleteContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteThinkingBlock value) => new BetaIncompleteContentBlock((global::Anthropic.BetaIncompleteThinkingBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIncompleteThinkingBlock?(BetaIncompleteContentBlock @this) => @this.IncompleteThinking;

        /// <summary>
        ///
        /// </summary>
        public BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteThinkingBlock? value)
        {
            IncompleteThinking = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIncompleteContentBlock FromIncompleteThinking(global::Anthropic.BetaIncompleteThinkingBlock? value) => new BetaIncompleteContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteToolUseBlock value) => new BetaIncompleteContentBlock((global::Anthropic.BetaIncompleteToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIncompleteToolUseBlock?(BetaIncompleteContentBlock @this) => @this.IncompleteToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteToolUseBlock? value)
        {
            IncompleteToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIncompleteContentBlock FromIncompleteToolUse(global::Anthropic.BetaIncompleteToolUseBlock? value) => new BetaIncompleteContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteServerToolUseBlock value) => new BetaIncompleteContentBlock((global::Anthropic.BetaIncompleteServerToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIncompleteServerToolUseBlock?(BetaIncompleteContentBlock @this) => @this.IncompleteServerToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteServerToolUseBlock? value)
        {
            IncompleteServerToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIncompleteContentBlock FromIncompleteServerToolUse(global::Anthropic.BetaIncompleteServerToolUseBlock? value) => new BetaIncompleteContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteMCPToolUseBlock value) => new BetaIncompleteContentBlock((global::Anthropic.BetaIncompleteMCPToolUseBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaIncompleteMCPToolUseBlock?(BetaIncompleteContentBlock @this) => @this.IncompleteMcpToolUse;

        /// <summary>
        ///
        /// </summary>
        public BetaIncompleteContentBlock(global::Anthropic.BetaIncompleteMCPToolUseBlock? value)
        {
            IncompleteMcpToolUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaIncompleteContentBlock FromIncompleteMcpToolUse(global::Anthropic.BetaIncompleteMCPToolUseBlock? value) => new BetaIncompleteContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public BetaIncompleteContentBlock(
            global::Anthropic.BetaIncompleteContentBlockDiscriminatorType? type,
            global::Anthropic.BetaIncompleteTextBlock? incompleteText,
            global::Anthropic.BetaIncompleteThinkingBlock? incompleteThinking,
            global::Anthropic.BetaIncompleteToolUseBlock? incompleteToolUse,
            global::Anthropic.BetaIncompleteServerToolUseBlock? incompleteServerToolUse,
            global::Anthropic.BetaIncompleteMCPToolUseBlock? incompleteMcpToolUse
            )
        {
            Type = type;

            IncompleteText = incompleteText;
            IncompleteThinking = incompleteThinking;
            IncompleteToolUse = incompleteToolUse;
            IncompleteServerToolUse = incompleteServerToolUse;
            IncompleteMcpToolUse = incompleteMcpToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            IncompleteMcpToolUse as object ??
            IncompleteServerToolUse as object ??
            IncompleteToolUse as object ??
            IncompleteThinking as object ??
            IncompleteText as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            IncompleteText?.ToString() ??
            IncompleteThinking?.ToString() ??
            IncompleteToolUse?.ToString() ??
            IncompleteServerToolUse?.ToString() ??
            IncompleteMcpToolUse?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsIncompleteText && !IsIncompleteThinking && !IsIncompleteToolUse && !IsIncompleteServerToolUse && !IsIncompleteMcpToolUse || !IsIncompleteText && IsIncompleteThinking && !IsIncompleteToolUse && !IsIncompleteServerToolUse && !IsIncompleteMcpToolUse || !IsIncompleteText && !IsIncompleteThinking && IsIncompleteToolUse && !IsIncompleteServerToolUse && !IsIncompleteMcpToolUse || !IsIncompleteText && !IsIncompleteThinking && !IsIncompleteToolUse && IsIncompleteServerToolUse && !IsIncompleteMcpToolUse || !IsIncompleteText && !IsIncompleteThinking && !IsIncompleteToolUse && !IsIncompleteServerToolUse && IsIncompleteMcpToolUse;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaIncompleteTextBlock, TResult>? incompleteText = null,
            global::System.Func<global::Anthropic.BetaIncompleteThinkingBlock, TResult>? incompleteThinking = null,
            global::System.Func<global::Anthropic.BetaIncompleteToolUseBlock, TResult>? incompleteToolUse = null,
            global::System.Func<global::Anthropic.BetaIncompleteServerToolUseBlock, TResult>? incompleteServerToolUse = null,
            global::System.Func<global::Anthropic.BetaIncompleteMCPToolUseBlock, TResult>? incompleteMcpToolUse = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IncompleteText is { } __value0 && incompleteText != null)
            {
                return incompleteText(__value0);
            }
            else if (IncompleteThinking is { } __value1 && incompleteThinking != null)
            {
                return incompleteThinking(__value1);
            }
            else if (IncompleteToolUse is { } __value2 && incompleteToolUse != null)
            {
                return incompleteToolUse(__value2);
            }
            else if (IncompleteServerToolUse is { } __value3 && incompleteServerToolUse != null)
            {
                return incompleteServerToolUse(__value3);
            }
            else if (IncompleteMcpToolUse is { } __value4 && incompleteMcpToolUse != null)
            {
                return incompleteMcpToolUse(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaIncompleteTextBlock>? incompleteText = null,

            global::System.Action<global::Anthropic.BetaIncompleteThinkingBlock>? incompleteThinking = null,

            global::System.Action<global::Anthropic.BetaIncompleteToolUseBlock>? incompleteToolUse = null,

            global::System.Action<global::Anthropic.BetaIncompleteServerToolUseBlock>? incompleteServerToolUse = null,

            global::System.Action<global::Anthropic.BetaIncompleteMCPToolUseBlock>? incompleteMcpToolUse = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IncompleteText is { } __value0)
            {
                incompleteText?.Invoke(__value0);
            }
            else if (IncompleteThinking is { } __value1)
            {
                incompleteThinking?.Invoke(__value1);
            }
            else if (IncompleteToolUse is { } __value2)
            {
                incompleteToolUse?.Invoke(__value2);
            }
            else if (IncompleteServerToolUse is { } __value3)
            {
                incompleteServerToolUse?.Invoke(__value3);
            }
            else if (IncompleteMcpToolUse is { } __value4)
            {
                incompleteMcpToolUse?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaIncompleteTextBlock>? incompleteText = null,
            global::System.Action<global::Anthropic.BetaIncompleteThinkingBlock>? incompleteThinking = null,
            global::System.Action<global::Anthropic.BetaIncompleteToolUseBlock>? incompleteToolUse = null,
            global::System.Action<global::Anthropic.BetaIncompleteServerToolUseBlock>? incompleteServerToolUse = null,
            global::System.Action<global::Anthropic.BetaIncompleteMCPToolUseBlock>? incompleteMcpToolUse = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (IncompleteText is { } __value0)
            {
                incompleteText?.Invoke(__value0);
            }
            else if (IncompleteThinking is { } __value1)
            {
                incompleteThinking?.Invoke(__value1);
            }
            else if (IncompleteToolUse is { } __value2)
            {
                incompleteToolUse?.Invoke(__value2);
            }
            else if (IncompleteServerToolUse is { } __value3)
            {
                incompleteServerToolUse?.Invoke(__value3);
            }
            else if (IncompleteMcpToolUse is { } __value4)
            {
                incompleteMcpToolUse?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                IncompleteText,
                typeof(global::Anthropic.BetaIncompleteTextBlock),
                IncompleteThinking,
                typeof(global::Anthropic.BetaIncompleteThinkingBlock),
                IncompleteToolUse,
                typeof(global::Anthropic.BetaIncompleteToolUseBlock),
                IncompleteServerToolUse,
                typeof(global::Anthropic.BetaIncompleteServerToolUseBlock),
                IncompleteMcpToolUse,
                typeof(global::Anthropic.BetaIncompleteMCPToolUseBlock),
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
        public bool Equals(BetaIncompleteContentBlock other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIncompleteTextBlock?>.Default.Equals(IncompleteText, other.IncompleteText) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIncompleteThinkingBlock?>.Default.Equals(IncompleteThinking, other.IncompleteThinking) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIncompleteToolUseBlock?>.Default.Equals(IncompleteToolUse, other.IncompleteToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIncompleteServerToolUseBlock?>.Default.Equals(IncompleteServerToolUse, other.IncompleteServerToolUse) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaIncompleteMCPToolUseBlock?>.Default.Equals(IncompleteMcpToolUse, other.IncompleteMcpToolUse)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaIncompleteContentBlock obj1, BetaIncompleteContentBlock obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaIncompleteContentBlock>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaIncompleteContentBlock obj1, BetaIncompleteContentBlock obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaIncompleteContentBlock o && Equals(o);
        }
    }
}
