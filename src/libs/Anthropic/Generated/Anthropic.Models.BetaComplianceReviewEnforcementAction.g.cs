#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An action that Anthropic took on the flagged traffic. New types can appear, so accept a type that you don't know.
    /// </summary>
    public readonly partial struct BetaComplianceReviewEnforcementAction : global::System.IEquatable<BetaComplianceReviewEnforcementAction>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaComplianceReviewEnforcementActionDiscriminatorType? Type { get; }

        /// <summary>
        /// At least one listed message ended in a refusal.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaComplianceReviewRefusalAction? Refusal { get; init; }
#else
        public global::Anthropic.BetaComplianceReviewRefusalAction? Refusal { get; }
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
            out global::Anthropic.BetaComplianceReviewRefusalAction? value)
        {
            value = Refusal;
            return IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaComplianceReviewRefusalAction PickRefusal() => Refusal is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Refusal' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaComplianceReviewEnforcementAction(global::Anthropic.BetaComplianceReviewRefusalAction value) => new BetaComplianceReviewEnforcementAction((global::Anthropic.BetaComplianceReviewRefusalAction?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaComplianceReviewRefusalAction?(BetaComplianceReviewEnforcementAction @this) => @this.Refusal;

        /// <summary>
        ///
        /// </summary>
        public BetaComplianceReviewEnforcementAction(global::Anthropic.BetaComplianceReviewRefusalAction? value)
        {
            Refusal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaComplianceReviewEnforcementAction FromRefusal(global::Anthropic.BetaComplianceReviewRefusalAction? value) => new BetaComplianceReviewEnforcementAction(value);

        /// <summary>
        ///
        /// </summary>
        public BetaComplianceReviewEnforcementAction(
            global::Anthropic.BetaComplianceReviewEnforcementActionDiscriminatorType? type,
            global::Anthropic.BetaComplianceReviewRefusalAction? refusal
            )
        {
            Type = type;

            Refusal = refusal;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Refusal as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Refusal?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaComplianceReviewRefusalAction, TResult>? refusal = null,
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

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaComplianceReviewRefusalAction>? refusal = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaComplianceReviewRefusalAction>? refusal = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Refusal,
                typeof(global::Anthropic.BetaComplianceReviewRefusalAction),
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
        public bool Equals(BetaComplianceReviewEnforcementAction other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaComplianceReviewRefusalAction?>.Default.Equals(Refusal, other.Refusal)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaComplianceReviewEnforcementAction obj1, BetaComplianceReviewEnforcementAction obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaComplianceReviewEnforcementAction>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaComplianceReviewEnforcementAction obj1, BetaComplianceReviewEnforcementAction obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaComplianceReviewEnforcementAction o && Equals(o);
        }
    }
}
