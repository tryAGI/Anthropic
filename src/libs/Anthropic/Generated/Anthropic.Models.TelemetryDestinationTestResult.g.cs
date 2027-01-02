#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The outcome of a test: `success`, or `failure` with the reason.
    /// </summary>
    public readonly partial struct TelemetryDestinationTestResult : global::System.IEquatable<TelemetryDestinationTestResult>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationTestResultDiscriminatorType? Type { get; }

        /// <summary>
        /// The destination answered the test span with a 2xx status.<br/>
        /// Example: {"type":"success"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationTestSuccess? Success { get; init; }
#else
        public global::Anthropic.TelemetryDestinationTestSuccess? Success { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Success))]
#endif
        public bool IsSuccess => Success != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSuccess(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationTestSuccess? value)
        {
            value = Success;
            return IsSuccess;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationTestSuccess PickSuccess() => Success is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Success' but the value was {ToString()}.");

        /// <summary>
        /// The test span was not delivered.<br/>
        /// Example: {"type":"failure","error":"HTTP error (status 403)"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationTestFailure? Failure { get; init; }
#else
        public global::Anthropic.TelemetryDestinationTestFailure? Failure { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Failure))]
#endif
        public bool IsFailure => Failure != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFailure(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationTestFailure? value)
        {
            value = Failure;
            return IsFailure;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationTestFailure PickFailure() => Failure is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Failure' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationTestResult(global::Anthropic.TelemetryDestinationTestSuccess value) => new TelemetryDestinationTestResult((global::Anthropic.TelemetryDestinationTestSuccess?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationTestSuccess?(TelemetryDestinationTestResult @this) => @this.Success;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationTestResult(global::Anthropic.TelemetryDestinationTestSuccess? value)
        {
            Success = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationTestResult FromSuccess(global::Anthropic.TelemetryDestinationTestSuccess? value) => new TelemetryDestinationTestResult(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationTestResult(global::Anthropic.TelemetryDestinationTestFailure value) => new TelemetryDestinationTestResult((global::Anthropic.TelemetryDestinationTestFailure?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationTestFailure?(TelemetryDestinationTestResult @this) => @this.Failure;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationTestResult(global::Anthropic.TelemetryDestinationTestFailure? value)
        {
            Failure = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationTestResult FromFailure(global::Anthropic.TelemetryDestinationTestFailure? value) => new TelemetryDestinationTestResult(value);

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationTestResult(
            global::Anthropic.TelemetryDestinationTestResultDiscriminatorType? type,
            global::Anthropic.TelemetryDestinationTestSuccess? success,
            global::Anthropic.TelemetryDestinationTestFailure? failure
            )
        {
            Type = type;

            Success = success;
            Failure = failure;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Failure as object ??
            Success as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Success?.ToString() ??
            Failure?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSuccess && !IsFailure || !IsSuccess && IsFailure;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.TelemetryDestinationTestSuccess, TResult>? success = null,
            global::System.Func<global::Anthropic.TelemetryDestinationTestFailure, TResult>? failure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Success is { } __value0 && success != null)
            {
                return success(__value0);
            }
            else if (Failure is { } __value1 && failure != null)
            {
                return failure(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.TelemetryDestinationTestSuccess>? success = null,

            global::System.Action<global::Anthropic.TelemetryDestinationTestFailure>? failure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Success is { } __value0)
            {
                success?.Invoke(__value0);
            }
            else if (Failure is { } __value1)
            {
                failure?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.TelemetryDestinationTestSuccess>? success = null,
            global::System.Action<global::Anthropic.TelemetryDestinationTestFailure>? failure = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Success is { } __value0)
            {
                success?.Invoke(__value0);
            }
            else if (Failure is { } __value1)
            {
                failure?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Success,
                typeof(global::Anthropic.TelemetryDestinationTestSuccess),
                Failure,
                typeof(global::Anthropic.TelemetryDestinationTestFailure),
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
        public bool Equals(TelemetryDestinationTestResult other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationTestSuccess?>.Default.Equals(Success, other.Success) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationTestFailure?>.Default.Equals(Failure, other.Failure)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TelemetryDestinationTestResult obj1, TelemetryDestinationTestResult obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TelemetryDestinationTestResult>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TelemetryDestinationTestResult obj1, TelemetryDestinationTestResult obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TelemetryDestinationTestResult o && Equals(o);
        }
    }
}
