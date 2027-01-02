#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Why the destination is disabled: `caller` when a caller disabled it, or the reason the API disabled it automatically (`sustained_failure`, `invalid_address`, or `redirect`). Every automatic disable is reversible with an update that sets `state` to `enabled`. An update that sets `disabled` on a destination that is already disabled keeps its reason.
    /// </summary>
    public readonly partial struct TelemetryDestinationDisabledReason : global::System.IEquatable<TelemetryDestinationDisabledReason>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationDisabledReasonDiscriminatorType? Type { get; }

        /// <summary>
        /// A caller disabled the destination with an update that set `state` to `disabled`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationDisabledReasonCaller? Caller { get; init; }
#else
        public global::Anthropic.TelemetryDestinationDisabledReasonCaller? Caller { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Caller))]
#endif
        public bool IsCaller => Caller != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCaller(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationDisabledReasonCaller? value)
        {
            value = Caller;
            return IsCaller;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationDisabledReasonCaller PickCaller() => Caller is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Caller' but the value was {ToString()}.");

        /// <summary>
        /// The API disabled the destination because deliveries to it failed, with no successful delivery in between, for longer than a threshold that Anthropic configures and that is not part of this contract. The reason is `invalid_address` instead when the most recent failed delivery failed with an invalid address.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure? SustainedFailure { get; init; }
#else
        public global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure? SustainedFailure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SustainedFailure))]
#endif
        public bool IsSustainedFailure => SustainedFailure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSustainedFailure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure? value)
        {
            value = SustainedFailure;
            return IsSustainedFailure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure PickSustainedFailure() => SustainedFailure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SustainedFailure' but the value was {ToString()}.");

        /// <summary>
        /// The API disabled the destination because deliveries to it failed for longer than the same threshold as for `sustained_failure`, and the most recent failed delivery failed with an invalid address: the DNS answer says that the endpoint's hostname doesn't exist or doesn't have an address, or the address that the API would connect to isn't publicly routable or is reserved, for example a loopback, link-local, private-network, or cloud-metadata address. The API doesn't connect to such an address, and retries the delivery a bounded number of times as it does after a timeout. A timeout or a server failure of the DNS lookup is a temporary DNS failure instead, not an invalid address.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress? InvalidAddress { get; init; }
#else
        public global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress? InvalidAddress { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InvalidAddress))]
#endif
        public bool IsInvalidAddress => InvalidAddress != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInvalidAddress(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress? value)
        {
            value = InvalidAddress;
            return IsInvalidAddress;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress PickInvalidAddress() => InvalidAddress is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InvalidAddress' but the value was {ToString()}.");

        /// <summary>
        /// The API disabled the destination because the endpoint answered a delivery with a 3xx status. Redirects are never followed, and one such answer disables the destination at once.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationDisabledReasonRedirect? Redirect { get; init; }
#else
        public global::Anthropic.TelemetryDestinationDisabledReasonRedirect? Redirect { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Redirect))]
#endif
        public bool IsRedirect => Redirect != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRedirect(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationDisabledReasonRedirect? value)
        {
            value = Redirect;
            return IsRedirect;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationDisabledReasonRedirect PickRedirect() => Redirect is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Redirect' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonCaller value) => new TelemetryDestinationDisabledReason((global::Anthropic.TelemetryDestinationDisabledReasonCaller?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationDisabledReasonCaller?(TelemetryDestinationDisabledReason @this) => @this.Caller;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonCaller? value)
        {
            Caller = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationDisabledReason FromCaller(global::Anthropic.TelemetryDestinationDisabledReasonCaller? value) => new TelemetryDestinationDisabledReason(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure value) => new TelemetryDestinationDisabledReason((global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure?(TelemetryDestinationDisabledReason @this) => @this.SustainedFailure;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure? value)
        {
            SustainedFailure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationDisabledReason FromSustainedFailure(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure? value) => new TelemetryDestinationDisabledReason(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress value) => new TelemetryDestinationDisabledReason((global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress?(TelemetryDestinationDisabledReason @this) => @this.InvalidAddress;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress? value)
        {
            InvalidAddress = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationDisabledReason FromInvalidAddress(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress? value) => new TelemetryDestinationDisabledReason(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonRedirect value) => new TelemetryDestinationDisabledReason((global::Anthropic.TelemetryDestinationDisabledReasonRedirect?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationDisabledReasonRedirect?(TelemetryDestinationDisabledReason @this) => @this.Redirect;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationDisabledReason(global::Anthropic.TelemetryDestinationDisabledReasonRedirect? value)
        {
            Redirect = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationDisabledReason FromRedirect(global::Anthropic.TelemetryDestinationDisabledReasonRedirect? value) => new TelemetryDestinationDisabledReason(value);

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationDisabledReason(
            global::Anthropic.TelemetryDestinationDisabledReasonDiscriminatorType? type,
            global::Anthropic.TelemetryDestinationDisabledReasonCaller? caller,
            global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure? sustainedFailure,
            global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress? invalidAddress,
            global::Anthropic.TelemetryDestinationDisabledReasonRedirect? redirect
            )
        {
            Type = type;

            Caller = caller;
            SustainedFailure = sustainedFailure;
            InvalidAddress = invalidAddress;
            Redirect = redirect;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Redirect as object ??
            InvalidAddress as object ??
            SustainedFailure as object ??
            Caller as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Caller?.ToString() ??
            SustainedFailure?.ToString() ??
            InvalidAddress?.ToString() ??
            Redirect?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsCaller && !IsSustainedFailure && !IsInvalidAddress && !IsRedirect || !IsCaller && IsSustainedFailure && !IsInvalidAddress && !IsRedirect || !IsCaller && !IsSustainedFailure && IsInvalidAddress && !IsRedirect || !IsCaller && !IsSustainedFailure && !IsInvalidAddress && IsRedirect;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.TelemetryDestinationDisabledReasonCaller, TResult>? caller = null,
            global::System.Func<global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure, TResult>? sustainedFailure = null,
            global::System.Func<global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress, TResult>? invalidAddress = null,
            global::System.Func<global::Anthropic.TelemetryDestinationDisabledReasonRedirect, TResult>? redirect = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Caller is { } __value0 && caller != null)
            {
                return caller(__value0);
            }
            else if (SustainedFailure is { } __value1 && sustainedFailure != null)
            {
                return sustainedFailure(__value1);
            }
            else if (InvalidAddress is { } __value2 && invalidAddress != null)
            {
                return invalidAddress(__value2);
            }
            else if (Redirect is { } __value3 && redirect != null)
            {
                return redirect(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonCaller>? caller = null,

            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure>? sustainedFailure = null,

            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress>? invalidAddress = null,

            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonRedirect>? redirect = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Caller is { } __value0)
            {
                caller?.Invoke(__value0);
            }
            else if (SustainedFailure is { } __value1)
            {
                sustainedFailure?.Invoke(__value1);
            }
            else if (InvalidAddress is { } __value2)
            {
                invalidAddress?.Invoke(__value2);
            }
            else if (Redirect is { } __value3)
            {
                redirect?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonCaller>? caller = null,
            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure>? sustainedFailure = null,
            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress>? invalidAddress = null,
            global::System.Action<global::Anthropic.TelemetryDestinationDisabledReasonRedirect>? redirect = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Caller is { } __value0)
            {
                caller?.Invoke(__value0);
            }
            else if (SustainedFailure is { } __value1)
            {
                sustainedFailure?.Invoke(__value1);
            }
            else if (InvalidAddress is { } __value2)
            {
                invalidAddress?.Invoke(__value2);
            }
            else if (Redirect is { } __value3)
            {
                redirect?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Caller,
                typeof(global::Anthropic.TelemetryDestinationDisabledReasonCaller),
                SustainedFailure,
                typeof(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure),
                InvalidAddress,
                typeof(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress),
                Redirect,
                typeof(global::Anthropic.TelemetryDestinationDisabledReasonRedirect),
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
        public bool Equals(TelemetryDestinationDisabledReason other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationDisabledReasonCaller?>.Default.Equals(Caller, other.Caller) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure?>.Default.Equals(SustainedFailure, other.SustainedFailure) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress?>.Default.Equals(InvalidAddress, other.InvalidAddress) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationDisabledReasonRedirect?>.Default.Equals(Redirect, other.Redirect)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TelemetryDestinationDisabledReason obj1, TelemetryDestinationDisabledReason obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TelemetryDestinationDisabledReason>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TelemetryDestinationDisabledReason obj1, TelemetryDestinationDisabledReason obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TelemetryDestinationDisabledReason o && Equals(o);
        }
    }
}
