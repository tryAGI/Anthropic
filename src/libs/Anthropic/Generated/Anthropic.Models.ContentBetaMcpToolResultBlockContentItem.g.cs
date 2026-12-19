#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ContentBetaMcpToolResultBlockContentItem : global::System.IEquatable<ContentBetaMcpToolResultBlockContentItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseTextBlock? Text { get; init; }
#else
        public global::Anthropic.BetaResponseTextBlock? Text { get; }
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
            out global::Anthropic.BetaResponseTextBlock? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseTextBlock PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        /// An image that an MCP tool returned. A `text` block takes the place of an image that is left out.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaResponseMCPImageBlock? Image { get; init; }
#else
        public global::Anthropic.BetaResponseMCPImageBlock? Image { get; }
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
            out global::Anthropic.BetaResponseMCPImageBlock? value)
        {
            value = Image;
            return IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaResponseMCPImageBlock PickImage() => Image is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Image' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentBetaMcpToolResultBlockContentItem(global::Anthropic.BetaResponseTextBlock value) => new ContentBetaMcpToolResultBlockContentItem((global::Anthropic.BetaResponseTextBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseTextBlock?(ContentBetaMcpToolResultBlockContentItem @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public ContentBetaMcpToolResultBlockContentItem(global::Anthropic.BetaResponseTextBlock? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentBetaMcpToolResultBlockContentItem FromText(global::Anthropic.BetaResponseTextBlock? value) => new ContentBetaMcpToolResultBlockContentItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentBetaMcpToolResultBlockContentItem(global::Anthropic.BetaResponseMCPImageBlock value) => new ContentBetaMcpToolResultBlockContentItem((global::Anthropic.BetaResponseMCPImageBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaResponseMCPImageBlock?(ContentBetaMcpToolResultBlockContentItem @this) => @this.Image;

        /// <summary>
        ///
        /// </summary>
        public ContentBetaMcpToolResultBlockContentItem(global::Anthropic.BetaResponseMCPImageBlock? value)
        {
            Image = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentBetaMcpToolResultBlockContentItem FromImage(global::Anthropic.BetaResponseMCPImageBlock? value) => new ContentBetaMcpToolResultBlockContentItem(value);

        /// <summary>
        ///
        /// </summary>
        public ContentBetaMcpToolResultBlockContentItem(
            global::Anthropic.BetaResponseMCPToolResultBlockContentBetaMcpToolResultBlockContentItemDiscriminatorType? type,
            global::Anthropic.BetaResponseTextBlock? text,
            global::Anthropic.BetaResponseMCPImageBlock? image
            )
        {
            Type = type;

            Text = text;
            Image = image;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Image as object ??
            Text as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Text?.ToString() ??
            Image?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsText && !IsImage || !IsText && IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaResponseTextBlock, TResult>? text = null,
            global::System.Func<global::Anthropic.BetaResponseMCPImageBlock, TResult>? image = null,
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

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaResponseTextBlock>? text = null,

            global::System.Action<global::Anthropic.BetaResponseMCPImageBlock>? image = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaResponseTextBlock>? text = null,
            global::System.Action<global::Anthropic.BetaResponseMCPImageBlock>? image = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Text,
                typeof(global::Anthropic.BetaResponseTextBlock),
                Image,
                typeof(global::Anthropic.BetaResponseMCPImageBlock),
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
        public bool Equals(ContentBetaMcpToolResultBlockContentItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseTextBlock?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaResponseMCPImageBlock?>.Default.Equals(Image, other.Image)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ContentBetaMcpToolResultBlockContentItem obj1, ContentBetaMcpToolResultBlockContentItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ContentBetaMcpToolResultBlockContentItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ContentBetaMcpToolResultBlockContentItem obj1, ContentBetaMcpToolResultBlockContentItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ContentBetaMcpToolResultBlockContentItem o && Equals(o);
        }
    }
}
