#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Union type for image source variants on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockImageSource : global::System.IEquatable<BetaManagedAgentsBedrockImageSource>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockImageSourceDiscriminatorType? Type { get; }

        /// <summary>
        /// Base64-encoded image data.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBase64ImageSource? Base64 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBase64ImageSource? Base64 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Base64))]
#endif
        public bool IsBase64 => Base64 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBase64(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBase64ImageSource? value)
        {
            value = Base64;
            return IsBase64;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBase64ImageSource PickBase64() => Base64 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base64' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockImageSource(global::Anthropic.BetaManagedAgentsBase64ImageSource value) => new BetaManagedAgentsBedrockImageSource((global::Anthropic.BetaManagedAgentsBase64ImageSource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBase64ImageSource?(BetaManagedAgentsBedrockImageSource @this) => @this.Base64;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockImageSource(global::Anthropic.BetaManagedAgentsBase64ImageSource? value)
        {
            Base64 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockImageSource FromBase64(global::Anthropic.BetaManagedAgentsBase64ImageSource? value) => new BetaManagedAgentsBedrockImageSource(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockImageSource(
            global::Anthropic.BetaManagedAgentsBedrockImageSourceDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBase64ImageSource? base64
            )
        {
            Type = type;

            Base64 = base64;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Base64 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base64?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase64;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBase64ImageSource, TResult>? base64 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base64 is { } __value0 && base64 != null)
            {
                return base64(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBase64ImageSource>? base64 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base64 is { } __value0)
            {
                base64?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBase64ImageSource>? base64 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base64 is { } __value0)
            {
                base64?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Base64,
                typeof(global::Anthropic.BetaManagedAgentsBase64ImageSource),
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
        public bool Equals(BetaManagedAgentsBedrockImageSource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBase64ImageSource?>.Default.Equals(Base64, other.Base64)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockImageSource obj1, BetaManagedAgentsBedrockImageSource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockImageSource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockImageSource obj1, BetaManagedAgentsBedrockImageSource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockImageSource o && Equals(o);
        }
    }
}
