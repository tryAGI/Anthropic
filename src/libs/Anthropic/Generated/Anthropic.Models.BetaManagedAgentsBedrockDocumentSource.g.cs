#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Union type for document source variants on Amazon Bedrock.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockDocumentSource : global::System.IEquatable<BetaManagedAgentsBedrockDocumentSource>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockDocumentSourceDiscriminatorType? Type { get; }

        /// <summary>
        /// Base64-encoded document data.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBase64DocumentSource? Base64 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBase64DocumentSource? Base64 { get; }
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
            out global::Anthropic.BetaManagedAgentsBase64DocumentSource? value)
        {
            value = Base64;
            return IsBase64;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBase64DocumentSource PickBase64() => Base64 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base64' but the value was {ToString()}.");

        /// <summary>
        /// Plain text document content.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsPlainTextDocumentSource? Text { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsPlainTextDocumentSource? Text { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Text))]
#endif
        public bool IsText => Text != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsPlainTextDocumentSource? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsPlainTextDocumentSource PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockDocumentSource(global::Anthropic.BetaManagedAgentsBase64DocumentSource value) => new BetaManagedAgentsBedrockDocumentSource((global::Anthropic.BetaManagedAgentsBase64DocumentSource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBase64DocumentSource?(BetaManagedAgentsBedrockDocumentSource @this) => @this.Base64;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockDocumentSource(global::Anthropic.BetaManagedAgentsBase64DocumentSource? value)
        {
            Base64 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockDocumentSource FromBase64(global::Anthropic.BetaManagedAgentsBase64DocumentSource? value) => new BetaManagedAgentsBedrockDocumentSource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockDocumentSource(global::Anthropic.BetaManagedAgentsPlainTextDocumentSource value) => new BetaManagedAgentsBedrockDocumentSource((global::Anthropic.BetaManagedAgentsPlainTextDocumentSource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsPlainTextDocumentSource?(BetaManagedAgentsBedrockDocumentSource @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockDocumentSource(global::Anthropic.BetaManagedAgentsPlainTextDocumentSource? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockDocumentSource FromText(global::Anthropic.BetaManagedAgentsPlainTextDocumentSource? value) => new BetaManagedAgentsBedrockDocumentSource(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockDocumentSource(
            global::Anthropic.BetaManagedAgentsBedrockDocumentSourceDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsBase64DocumentSource? base64,
            global::Anthropic.BetaManagedAgentsPlainTextDocumentSource? text
            )
        {
            Type = type;

            Base64 = base64;
            Text = text;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Text as object ??
            Base64 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base64?.ToString() ??
            Text?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase64 && !IsText || !IsBase64 && IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsBase64DocumentSource, TResult>? base64 = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsPlainTextDocumentSource, TResult>? text = null,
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
            else if (Text is { } __value1 && text != null)
            {
                return text(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsBase64DocumentSource>? base64 = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsPlainTextDocumentSource>? text = null,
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
            else if (Text is { } __value1)
            {
                text?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsBase64DocumentSource>? base64 = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsPlainTextDocumentSource>? text = null,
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
            else if (Text is { } __value1)
            {
                text?.Invoke(__value1);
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
                typeof(global::Anthropic.BetaManagedAgentsBase64DocumentSource),
                Text,
                typeof(global::Anthropic.BetaManagedAgentsPlainTextDocumentSource),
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
        public bool Equals(BetaManagedAgentsBedrockDocumentSource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBase64DocumentSource?>.Default.Equals(Base64, other.Base64) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsPlainTextDocumentSource?>.Default.Equals(Text, other.Text)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockDocumentSource obj1, BetaManagedAgentsBedrockDocumentSource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockDocumentSource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockDocumentSource obj1, BetaManagedAgentsBedrockDocumentSource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockDocumentSource o && Equals(o);
        }
    }
}
