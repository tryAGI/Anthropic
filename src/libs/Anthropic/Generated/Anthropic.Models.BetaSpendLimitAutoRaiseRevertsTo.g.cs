#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// What the revert does: restore the member's earlier per-user amount, or remove this limit so an inherited one applies again.
    /// </summary>
    public readonly partial struct BetaSpendLimitAutoRaiseRevertsTo : global::System.IEquatable<BetaSpendLimitAutoRaiseRevertsTo>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSpendLimitAutoRaiseRevertsToDiscriminatorType? Type { get; }

        /// <summary>
        /// The member had a per-user limit before the raise. The revert restores<br/>
        /// this amount.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount? Amount { get; init; }
#else
        public global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount? Amount { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Amount))]
#endif
        public bool IsAmount => Amount != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAmount(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount? value)
        {
            value = Amount;
            return IsAmount;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount PickAmount() => Amount is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Amount' but the value was {ToString()}.");

        /// <summary>
        /// The member had no per-user limit for this period before the raise. The<br/>
        /// revert removes this limit, and any inherited limit applies again.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited? Inherited { get; init; }
#else
        public global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited? Inherited { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Inherited))]
#endif
        public bool IsInherited => Inherited != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInherited(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited? value)
        {
            value = Inherited;
            return IsInherited;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited PickInherited() => Inherited is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Inherited' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaSpendLimitAutoRaiseRevertsTo(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount value) => new BetaSpendLimitAutoRaiseRevertsTo((global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount?(BetaSpendLimitAutoRaiseRevertsTo @this) => @this.Amount;

        /// <summary>
        ///
        /// </summary>
        public BetaSpendLimitAutoRaiseRevertsTo(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount? value)
        {
            Amount = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaSpendLimitAutoRaiseRevertsTo FromAmount(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount? value) => new BetaSpendLimitAutoRaiseRevertsTo(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaSpendLimitAutoRaiseRevertsTo(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited value) => new BetaSpendLimitAutoRaiseRevertsTo((global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited?(BetaSpendLimitAutoRaiseRevertsTo @this) => @this.Inherited;

        /// <summary>
        ///
        /// </summary>
        public BetaSpendLimitAutoRaiseRevertsTo(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited? value)
        {
            Inherited = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaSpendLimitAutoRaiseRevertsTo FromInherited(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited? value) => new BetaSpendLimitAutoRaiseRevertsTo(value);

        /// <summary>
        ///
        /// </summary>
        public BetaSpendLimitAutoRaiseRevertsTo(
            global::Anthropic.BetaSpendLimitAutoRaiseRevertsToDiscriminatorType? type,
            global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount? amount,
            global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited? inherited
            )
        {
            Type = type;

            Amount = amount;
            Inherited = inherited;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Inherited as object ??
            Amount as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Amount?.ToString() ??
            Inherited?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAmount && !IsInherited || !IsAmount && IsInherited;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount, TResult>? amount = null,
            global::System.Func<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited, TResult>? inherited = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Amount is { } __value0 && amount != null)
            {
                return amount(__value0);
            }
            else if (Inherited is { } __value1 && inherited != null)
            {
                return inherited(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount>? amount = null,

            global::System.Action<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited>? inherited = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Amount is { } __value0)
            {
                amount?.Invoke(__value0);
            }
            else if (Inherited is { } __value1)
            {
                inherited?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount>? amount = null,
            global::System.Action<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited>? inherited = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Amount is { } __value0)
            {
                amount?.Invoke(__value0);
            }
            else if (Inherited is { } __value1)
            {
                inherited?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Amount,
                typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount),
                Inherited,
                typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited),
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
        public bool Equals(BetaSpendLimitAutoRaiseRevertsTo other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount?>.Default.Equals(Amount, other.Amount) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited?>.Default.Equals(Inherited, other.Inherited)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaSpendLimitAutoRaiseRevertsTo obj1, BetaSpendLimitAutoRaiseRevertsTo obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaSpendLimitAutoRaiseRevertsTo>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaSpendLimitAutoRaiseRevertsTo obj1, BetaSpendLimitAutoRaiseRevertsTo obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaSpendLimitAutoRaiseRevertsTo o && Equals(o);
        }
    }
}
