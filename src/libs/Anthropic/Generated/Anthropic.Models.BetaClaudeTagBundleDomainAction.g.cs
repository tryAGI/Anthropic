#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// What happens to the requests. More types can be added.
    /// </summary>
    public readonly partial struct BetaClaudeTagBundleDomainAction : global::System.IEquatable<BetaClaudeTagBundleDomainAction>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleDomainActionDiscriminatorType? Type { get; }

        /// <summary>
        /// Let the requests through.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleDomainAllow? Allow { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleDomainAllow? Allow { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Allow))]
#endif
        public bool IsAllow => Allow != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAllow(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleDomainAllow? value)
        {
            value = Allow;
            return IsAllow;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleDomainAllow PickAllow() => Allow is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Allow' but the value was {ToString()}.");

        /// <summary>
        /// Refuse the requests.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaClaudeTagBundleDomainBlock? Block { get; init; }
#else
        public global::Anthropic.BetaClaudeTagBundleDomainBlock? Block { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Block))]
#endif
        public bool IsBlock => Block != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBlock(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaClaudeTagBundleDomainBlock? value)
        {
            value = Block;
            return IsBlock;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaClaudeTagBundleDomainBlock PickBlock() => Block is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Block' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleDomainAction(global::Anthropic.BetaClaudeTagBundleDomainAllow value) => new BetaClaudeTagBundleDomainAction((global::Anthropic.BetaClaudeTagBundleDomainAllow?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleDomainAllow?(BetaClaudeTagBundleDomainAction @this) => @this.Allow;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleDomainAction(global::Anthropic.BetaClaudeTagBundleDomainAllow? value)
        {
            Allow = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleDomainAction FromAllow(global::Anthropic.BetaClaudeTagBundleDomainAllow? value) => new BetaClaudeTagBundleDomainAction(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaClaudeTagBundleDomainAction(global::Anthropic.BetaClaudeTagBundleDomainBlock value) => new BetaClaudeTagBundleDomainAction((global::Anthropic.BetaClaudeTagBundleDomainBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaClaudeTagBundleDomainBlock?(BetaClaudeTagBundleDomainAction @this) => @this.Block;

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleDomainAction(global::Anthropic.BetaClaudeTagBundleDomainBlock? value)
        {
            Block = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaClaudeTagBundleDomainAction FromBlock(global::Anthropic.BetaClaudeTagBundleDomainBlock? value) => new BetaClaudeTagBundleDomainAction(value);

        /// <summary>
        ///
        /// </summary>
        public BetaClaudeTagBundleDomainAction(
            global::Anthropic.BetaClaudeTagBundleDomainActionDiscriminatorType? type,
            global::Anthropic.BetaClaudeTagBundleDomainAllow? allow,
            global::Anthropic.BetaClaudeTagBundleDomainBlock? block
            )
        {
            Type = type;

            Allow = allow;
            Block = block;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Block as object ??
            Allow as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Allow?.ToString() ??
            Block?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAllow && !IsBlock || !IsAllow && IsBlock;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaClaudeTagBundleDomainAllow, TResult>? allow = null,
            global::System.Func<global::Anthropic.BetaClaudeTagBundleDomainBlock, TResult>? block = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Allow is { } __value0 && allow != null)
            {
                return allow(__value0);
            }
            else if (Block is { } __value1 && block != null)
            {
                return block(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaClaudeTagBundleDomainAllow>? allow = null,

            global::System.Action<global::Anthropic.BetaClaudeTagBundleDomainBlock>? block = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Allow is { } __value0)
            {
                allow?.Invoke(__value0);
            }
            else if (Block is { } __value1)
            {
                block?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaClaudeTagBundleDomainAllow>? allow = null,
            global::System.Action<global::Anthropic.BetaClaudeTagBundleDomainBlock>? block = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Allow is { } __value0)
            {
                allow?.Invoke(__value0);
            }
            else if (Block is { } __value1)
            {
                block?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Allow,
                typeof(global::Anthropic.BetaClaudeTagBundleDomainAllow),
                Block,
                typeof(global::Anthropic.BetaClaudeTagBundleDomainBlock),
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
        public bool Equals(BetaClaudeTagBundleDomainAction other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleDomainAllow?>.Default.Equals(Allow, other.Allow) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaClaudeTagBundleDomainBlock?>.Default.Equals(Block, other.Block)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaClaudeTagBundleDomainAction obj1, BetaClaudeTagBundleDomainAction obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaClaudeTagBundleDomainAction>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaClaudeTagBundleDomainAction obj1, BetaClaudeTagBundleDomainAction obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaClaudeTagBundleDomainAction o && Equals(o);
        }
    }
}
