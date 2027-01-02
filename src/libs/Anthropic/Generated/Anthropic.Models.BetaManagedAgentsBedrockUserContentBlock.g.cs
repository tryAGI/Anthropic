#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Content block in a user message. Can be `text`, `image`, or `document`.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockUserContentBlock : global::System.IEquatable<BetaManagedAgentsBedrockUserContentBlock>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockUserContentBlockDiscriminatorType? Type { get; }

        /// <summary>
        /// Regular text content.<br/>
        /// Example: {"type":"text","text":"Where is my order #1234?"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsTextBlock? Text { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsTextBlock? Text { get; }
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
            out global::Anthropic.BetaManagedAgentsTextBlock? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsTextBlock PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        /// Image content, specified directly as base64 data. Amazon Bedrock does not take an image by URL or by file ID.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockImageBlock? Image { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockImageBlock? Image { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Image))]
#endif
        public bool IsImage => Image != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockImageBlock? value)
        {
            value = Image;
            return IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockImageBlock PickImage() => Image is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Image' but the value was {ToString()}.");

        /// <summary>
        /// Document content, specified directly as base64 data or as text. Amazon Bedrock does not take a document by URL or by file ID. A base64 document must be a PDF, with `media_type` set to `application/pdf`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockDocumentBlock? Document { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockDocumentBlock? Document { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Document))]
#endif
        public bool IsDocument => Document != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDocument(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockDocumentBlock? value)
        {
            value = Document;
            return IsDocument;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockDocumentBlock PickDocument() => Document is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Document' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockUserContentBlock(global::Anthropic.BetaManagedAgentsTextBlock value) => new BetaManagedAgentsBedrockUserContentBlock((global::Anthropic.BetaManagedAgentsTextBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsTextBlock?(BetaManagedAgentsBedrockUserContentBlock @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockUserContentBlock(global::Anthropic.BetaManagedAgentsTextBlock? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockUserContentBlock FromText(global::Anthropic.BetaManagedAgentsTextBlock? value) => new BetaManagedAgentsBedrockUserContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockUserContentBlock(global::Anthropic.BetaManagedAgentsBedrockImageBlock value) => new BetaManagedAgentsBedrockUserContentBlock((global::Anthropic.BetaManagedAgentsBedrockImageBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockImageBlock?(BetaManagedAgentsBedrockUserContentBlock @this) => @this.Image;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockUserContentBlock(global::Anthropic.BetaManagedAgentsBedrockImageBlock? value)
        {
            Image = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockUserContentBlock FromImage(global::Anthropic.BetaManagedAgentsBedrockImageBlock? value) => new BetaManagedAgentsBedrockUserContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockUserContentBlock(global::Anthropic.BetaManagedAgentsBedrockDocumentBlock value) => new BetaManagedAgentsBedrockUserContentBlock((global::Anthropic.BetaManagedAgentsBedrockDocumentBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockDocumentBlock?(BetaManagedAgentsBedrockUserContentBlock @this) => @this.Document;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockUserContentBlock(global::Anthropic.BetaManagedAgentsBedrockDocumentBlock? value)
        {
            Document = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockUserContentBlock FromDocument(global::Anthropic.BetaManagedAgentsBedrockDocumentBlock? value) => new BetaManagedAgentsBedrockUserContentBlock(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockUserContentBlock(
            global::Anthropic.BetaManagedAgentsBedrockUserContentBlockDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsTextBlock? text,
            global::Anthropic.BetaManagedAgentsBedrockImageBlock? image,
            global::Anthropic.BetaManagedAgentsBedrockDocumentBlock? document
            )
        {
            Type = type;

            Text = text;
            Image = image;
            Document = document;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Document as object ??
            Image as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            Image?.ToString() ??
            Document?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsImage && !IsDocument || !IsText && IsImage && !IsDocument || !IsText && !IsImage && IsDocument;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsTextBlock, TResult>? text = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockImageBlock, TResult>? image = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockDocumentBlock, TResult>? document = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0 && text != null)
            {
                return text(__value0);
            }
            else if (Image is { } __value1 && image != null)
            {
                return image(__value1);
            }
            else if (Document is { } __value2 && document != null)
            {
                return document(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsTextBlock>? text = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockImageBlock>? image = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockDocumentBlock>? document = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
            else if (Document is { } __value2)
            {
                document?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsTextBlock>? text = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockImageBlock>? image = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockDocumentBlock>? document = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Text is { } __value0)
            {
                text?.Invoke(__value0);
            }
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
            else if (Document is { } __value2)
            {
                document?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::Anthropic.BetaManagedAgentsTextBlock),
                Image,
                typeof(global::Anthropic.BetaManagedAgentsBedrockImageBlock),
                Document,
                typeof(global::Anthropic.BetaManagedAgentsBedrockDocumentBlock),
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
        public bool Equals(BetaManagedAgentsBedrockUserContentBlock other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsTextBlock?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockImageBlock?>.Default.Equals(Image, other.Image) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockDocumentBlock?>.Default.Equals(Document, other.Document)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockUserContentBlock obj1, BetaManagedAgentsBedrockUserContentBlock obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockUserContentBlock>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockUserContentBlock obj1, BetaManagedAgentsBedrockUserContentBlock obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockUserContentBlock o && Equals(o);
        }
    }
}
