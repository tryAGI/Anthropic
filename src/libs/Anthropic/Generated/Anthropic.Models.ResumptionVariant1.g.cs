#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ResumptionVariant1 : global::System.IEquatable<ResumptionVariant1>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRefusalStopDetailsResumptionVariant1DiscriminatorType? Type { get; }

        /// <summary>
        /// This refusal has a token for another model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResumptionAvailableOnOtherModel? AvailableOnOtherModel { get; init; }
#else
        public global::Anthropic.BetaResumptionAvailableOnOtherModel? AvailableOnOtherModel { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AvailableOnOtherModel))]
#endif
        public bool IsAvailableOnOtherModel => AvailableOnOtherModel != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAvailableOnOtherModel(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResumptionAvailableOnOtherModel? value)
        {
            value = AvailableOnOtherModel;
            return IsAvailableOnOtherModel;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResumptionAvailableOnOtherModel PickAvailableOnOtherModel() => AvailableOnOtherModel is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AvailableOnOtherModel' but the value was {ToString()}.");

        /// <summary>
        /// This stop has no token.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResumptionUnavailable? Unavailable { get; init; }
#else
        public global::Anthropic.BetaResumptionUnavailable? Unavailable { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Unavailable))]
#endif
        public bool IsUnavailable => Unavailable != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUnavailable(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResumptionUnavailable? value)
        {
            value = Unavailable;
            return IsUnavailable;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResumptionUnavailable PickUnavailable() => Unavailable is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Unavailable' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResumptionVariant1(global::Anthropic.BetaResumptionAvailableOnOtherModel value) => new ResumptionVariant1((global::Anthropic.BetaResumptionAvailableOnOtherModel?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResumptionAvailableOnOtherModel?(ResumptionVariant1 @this) => @this.AvailableOnOtherModel;

        /// <summary>
        ///
        /// </summary>
        public ResumptionVariant1(global::Anthropic.BetaResumptionAvailableOnOtherModel? value)
        {
            AvailableOnOtherModel = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResumptionVariant1 FromAvailableOnOtherModel(global::Anthropic.BetaResumptionAvailableOnOtherModel? value) => new ResumptionVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResumptionVariant1(global::Anthropic.BetaResumptionUnavailable value) => new ResumptionVariant1((global::Anthropic.BetaResumptionUnavailable?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResumptionUnavailable?(ResumptionVariant1 @this) => @this.Unavailable;

        /// <summary>
        ///
        /// </summary>
        public ResumptionVariant1(global::Anthropic.BetaResumptionUnavailable? value)
        {
            Unavailable = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResumptionVariant1 FromUnavailable(global::Anthropic.BetaResumptionUnavailable? value) => new ResumptionVariant1(value);

        /// <summary>
        ///
        /// </summary>
        public ResumptionVariant1(
            global::Anthropic.BetaRefusalStopDetailsResumptionVariant1DiscriminatorType? type,
            global::Anthropic.BetaResumptionAvailableOnOtherModel? availableOnOtherModel,
            global::Anthropic.BetaResumptionUnavailable? unavailable
            )
        {
            Type = type;

            AvailableOnOtherModel = availableOnOtherModel;
            Unavailable = unavailable;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Unavailable as object ??
            AvailableOnOtherModel as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AvailableOnOtherModel?.ToString() ??
            Unavailable?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAvailableOnOtherModel && !IsUnavailable || !IsAvailableOnOtherModel && IsUnavailable;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaResumptionAvailableOnOtherModel, TResult>? availableOnOtherModel = null,
            global::System.Func<global::Anthropic.BetaResumptionUnavailable, TResult>? unavailable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AvailableOnOtherModel is { } __value0 && availableOnOtherModel != null)
            {
                return availableOnOtherModel(__value0);
            }
            else if (Unavailable is { } __value1 && unavailable != null)
            {
                return unavailable(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaResumptionAvailableOnOtherModel>? availableOnOtherModel = null,

            global::System.Action<global::Anthropic.BetaResumptionUnavailable>? unavailable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AvailableOnOtherModel is { } __value0)
            {
                availableOnOtherModel?.Invoke(__value0);
            }
            else if (Unavailable is { } __value1)
            {
                unavailable?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaResumptionAvailableOnOtherModel>? availableOnOtherModel = null,
            global::System.Action<global::Anthropic.BetaResumptionUnavailable>? unavailable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AvailableOnOtherModel is { } __value0)
            {
                availableOnOtherModel?.Invoke(__value0);
            }
            else if (Unavailable is { } __value1)
            {
                unavailable?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AvailableOnOtherModel,
                typeof(global::Anthropic.BetaResumptionAvailableOnOtherModel),
                Unavailable,
                typeof(global::Anthropic.BetaResumptionUnavailable),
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
        public bool Equals(ResumptionVariant1 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResumptionAvailableOnOtherModel?>.Default.Equals(AvailableOnOtherModel, other.AvailableOnOtherModel) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResumptionUnavailable?>.Default.Equals(Unavailable, other.Unavailable)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResumptionVariant1 obj1, ResumptionVariant1 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResumptionVariant1>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResumptionVariant1 obj1, ResumptionVariant1 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResumptionVariant1 o && Equals(o);
        }
    }
}
