#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// How the request was resolved: `auto_approval` when it was approved automatically under the organization's auto-approval setting, and `decision` for every other resolution (an approve or deny call to this API, an admin's action in claude.ai, or an action by Anthropic).
    /// </summary>
    public readonly partial struct SpendLimitIncreaseRequestResolution : global::System.IEquatable<SpendLimitIncreaseRequestResolution>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.SpendLimitIncreaseRequestResolutionDiscriminatorType? Type { get; }

        /// <summary>
        /// The request was resolved in some way other than automatic approval: an<br/>
        /// approve or deny call to this API, an admin's action in claude.ai, or an<br/>
        /// action by Anthropic.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.SpendLimitIncreaseRequestDecisionResolution? Decision { get; init; }
#else
        public global::Anthropic.SpendLimitIncreaseRequestDecisionResolution? Decision { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Decision))]
#endif
        public bool IsDecision => Decision != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDecision(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.SpendLimitIncreaseRequestDecisionResolution? value)
        {
            value = Decision;
            return IsDecision;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.SpendLimitIncreaseRequestDecisionResolution PickDecision() => Decision is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Decision' but the value was {ToString()}.");

        /// <summary>
        /// The request was approved automatically under the organization's<br/>
        /// auto-approval setting. The member's per-user limit for the request's<br/>
        /// `period` was raised by a fixed amount for the rest of that period. While<br/>
        /// the raise is in place, that limit's `auto_raise` field says when it<br/>
        /// expires.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution? AutoApproval { get; init; }
#else
        public global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution? AutoApproval { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AutoApproval))]
#endif
        public bool IsAutoApproval => AutoApproval != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAutoApproval(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution? value)
        {
            value = AutoApproval;
            return IsAutoApproval;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution PickAutoApproval() => AutoApproval is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AutoApproval' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpendLimitIncreaseRequestResolution(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution value) => new SpendLimitIncreaseRequestResolution((global::Anthropic.SpendLimitIncreaseRequestDecisionResolution?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.SpendLimitIncreaseRequestDecisionResolution?(SpendLimitIncreaseRequestResolution @this) => @this.Decision;

        /// <summary>
        ///
        /// </summary>
        public SpendLimitIncreaseRequestResolution(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution? value)
        {
            Decision = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpendLimitIncreaseRequestResolution FromDecision(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution? value) => new SpendLimitIncreaseRequestResolution(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpendLimitIncreaseRequestResolution(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution value) => new SpendLimitIncreaseRequestResolution((global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution?(SpendLimitIncreaseRequestResolution @this) => @this.AutoApproval;

        /// <summary>
        ///
        /// </summary>
        public SpendLimitIncreaseRequestResolution(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution? value)
        {
            AutoApproval = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpendLimitIncreaseRequestResolution FromAutoApproval(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution? value) => new SpendLimitIncreaseRequestResolution(value);

        /// <summary>
        ///
        /// </summary>
        public SpendLimitIncreaseRequestResolution(
            global::Anthropic.SpendLimitIncreaseRequestResolutionDiscriminatorType? type,
            global::Anthropic.SpendLimitIncreaseRequestDecisionResolution? decision,
            global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution? autoApproval
            )
        {
            Type = type;

            Decision = decision;
            AutoApproval = autoApproval;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AutoApproval as object ??
            Decision as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Decision?.ToString() ??
            AutoApproval?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsDecision && !IsAutoApproval || !IsDecision && IsAutoApproval;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.SpendLimitIncreaseRequestDecisionResolution, TResult>? decision = null,
            global::System.Func<global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution, TResult>? autoApproval = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Decision is { } __value0 && decision != null)
            {
                return decision(__value0);
            }
            else if (AutoApproval is { } __value1 && autoApproval != null)
            {
                return autoApproval(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.SpendLimitIncreaseRequestDecisionResolution>? decision = null,

            global::System.Action<global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution>? autoApproval = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Decision is { } __value0)
            {
                decision?.Invoke(__value0);
            }
            else if (AutoApproval is { } __value1)
            {
                autoApproval?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.SpendLimitIncreaseRequestDecisionResolution>? decision = null,
            global::System.Action<global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution>? autoApproval = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Decision is { } __value0)
            {
                decision?.Invoke(__value0);
            }
            else if (AutoApproval is { } __value1)
            {
                autoApproval?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Decision,
                typeof(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution),
                AutoApproval,
                typeof(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution),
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
        public bool Equals(SpendLimitIncreaseRequestResolution other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.SpendLimitIncreaseRequestDecisionResolution?>.Default.Equals(Decision, other.Decision) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution?>.Default.Equals(AutoApproval, other.AutoApproval)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SpendLimitIncreaseRequestResolution obj1, SpendLimitIncreaseRequestResolution obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SpendLimitIncreaseRequestResolution>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SpendLimitIncreaseRequestResolution obj1, SpendLimitIncreaseRequestResolution obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SpendLimitIncreaseRequestResolution o && Equals(o);
        }
    }
}
