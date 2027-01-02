#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaStopDetailsResumption : global::System.IEquatable<BetaStopDetailsResumption>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaStopDetailsResumptionDiscriminatorType? Type { get; }

        /// <summary>
        /// This stop has a token.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResumptionAvailable? Available { get; init; }
#else
        public global::Anthropic.BetaResumptionAvailable? Available { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Available))]
#endif
        public bool IsAvailable => Available != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAvailable(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaResumptionAvailable? value)
        {
            value = Available;
            return IsAvailable;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResumptionAvailable PickAvailable() => Available is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Available' but the value was {ToString()}.");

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
        public static implicit operator BetaStopDetailsResumption(global::Anthropic.BetaResumptionAvailable value) => new BetaStopDetailsResumption((global::Anthropic.BetaResumptionAvailable?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResumptionAvailable?(BetaStopDetailsResumption @this) => @this.Available;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetailsResumption(global::Anthropic.BetaResumptionAvailable? value)
        {
            Available = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetailsResumption FromAvailable(global::Anthropic.BetaResumptionAvailable? value) => new BetaStopDetailsResumption(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaStopDetailsResumption(global::Anthropic.BetaResumptionUnavailable value) => new BetaStopDetailsResumption((global::Anthropic.BetaResumptionUnavailable?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResumptionUnavailable?(BetaStopDetailsResumption @this) => @this.Unavailable;

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetailsResumption(global::Anthropic.BetaResumptionUnavailable? value)
        {
            Unavailable = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaStopDetailsResumption FromUnavailable(global::Anthropic.BetaResumptionUnavailable? value) => new BetaStopDetailsResumption(value);

        /// <summary>
        ///
        /// </summary>
        public BetaStopDetailsResumption(
            global::Anthropic.BetaStopDetailsResumptionDiscriminatorType? type,
            global::Anthropic.BetaResumptionAvailable? available,
            global::Anthropic.BetaResumptionUnavailable? unavailable
            )
        {
            Type = type;

            Available = available;
            Unavailable = unavailable;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Unavailable as object ??
            Available as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Available?.ToString() ??
            Unavailable?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAvailable && !IsUnavailable || !IsAvailable && IsUnavailable;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaResumptionAvailable, TResult>? available = null,
            global::System.Func<global::Anthropic.BetaResumptionUnavailable, TResult>? unavailable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Available is { } __value0 && available != null)
            {
                return available(__value0);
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
            global::System.Action<global::Anthropic.BetaResumptionAvailable>? available = null,

            global::System.Action<global::Anthropic.BetaResumptionUnavailable>? unavailable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Available is { } __value0)
            {
                available?.Invoke(__value0);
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
            global::System.Action<global::Anthropic.BetaResumptionAvailable>? available = null,
            global::System.Action<global::Anthropic.BetaResumptionUnavailable>? unavailable = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Available is { } __value0)
            {
                available?.Invoke(__value0);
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
                Available,
                typeof(global::Anthropic.BetaResumptionAvailable),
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
        public bool Equals(BetaStopDetailsResumption other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResumptionAvailable?>.Default.Equals(Available, other.Available) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResumptionUnavailable?>.Default.Equals(Unavailable, other.Unavailable)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaStopDetailsResumption obj1, BetaStopDetailsResumption obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaStopDetailsResumption>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaStopDetailsResumption obj1, BetaStopDetailsResumption obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaStopDetailsResumption o && Equals(o);
        }
    }
}
