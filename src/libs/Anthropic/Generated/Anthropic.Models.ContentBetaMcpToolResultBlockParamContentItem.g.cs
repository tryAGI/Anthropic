#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ContentBetaMcpToolResultBlockParamContentItem : global::System.IEquatable<ContentBetaMcpToolResultBlockParamContentItem>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestTextBlock? Text { get; init; }
#else
        public global::Anthropic.BetaRequestTextBlock? Text { get; }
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
            out global::Anthropic.BetaRequestTextBlock? value)
        {
            value = Text;
            return IsText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestTextBlock PickText() => Text is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Text' but the value was {ToString()}.");

        /// <summary>
        /// An image from an MCP tool's result, sent back from an earlier response.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaRequestMCPImageBlock? Image { get; init; }
#else
        public global::Anthropic.BetaRequestMCPImageBlock? Image { get; }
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
            out global::Anthropic.BetaRequestMCPImageBlock? value)
        {
            value = Image;
            return IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaRequestMCPImageBlock PickImage() => Image is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Image' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentBetaMcpToolResultBlockParamContentItem(global::Anthropic.BetaRequestTextBlock value) => new ContentBetaMcpToolResultBlockParamContentItem((global::Anthropic.BetaRequestTextBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestTextBlock?(ContentBetaMcpToolResultBlockParamContentItem @this) => @this.Text;

        /// <summary>
        ///
        /// </summary>
        public ContentBetaMcpToolResultBlockParamContentItem(global::Anthropic.BetaRequestTextBlock? value)
        {
            Text = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentBetaMcpToolResultBlockParamContentItem FromText(global::Anthropic.BetaRequestTextBlock? value) => new ContentBetaMcpToolResultBlockParamContentItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ContentBetaMcpToolResultBlockParamContentItem(global::Anthropic.BetaRequestMCPImageBlock value) => new ContentBetaMcpToolResultBlockParamContentItem((global::Anthropic.BetaRequestMCPImageBlock?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaRequestMCPImageBlock?(ContentBetaMcpToolResultBlockParamContentItem @this) => @this.Image;

        /// <summary>
        ///
        /// </summary>
        public ContentBetaMcpToolResultBlockParamContentItem(global::Anthropic.BetaRequestMCPImageBlock? value)
        {
            Image = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ContentBetaMcpToolResultBlockParamContentItem FromImage(global::Anthropic.BetaRequestMCPImageBlock? value) => new ContentBetaMcpToolResultBlockParamContentItem(value);

        /// <summary>
        ///
        /// </summary>
        public ContentBetaMcpToolResultBlockParamContentItem(
            global::Anthropic.BetaRequestMCPToolResultBlockContentBetaMcpToolResultBlockParamContentItemDiscriminatorType? type,
            global::Anthropic.BetaRequestTextBlock? text,
            global::Anthropic.BetaRequestMCPImageBlock? image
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
            global::System.Func<global::Anthropic.BetaRequestTextBlock, TResult>? text = null,
            global::System.Func<global::Anthropic.BetaRequestMCPImageBlock, TResult>? image = null,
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
            global::System.Action<global::Anthropic.BetaRequestTextBlock>? text = null,

            global::System.Action<global::Anthropic.BetaRequestMCPImageBlock>? image = null,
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
            global::System.Action<global::Anthropic.BetaRequestTextBlock>? text = null,
            global::System.Action<global::Anthropic.BetaRequestMCPImageBlock>? image = null,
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
                typeof(global::Anthropic.BetaRequestTextBlock),
                Image,
                typeof(global::Anthropic.BetaRequestMCPImageBlock),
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
        public bool Equals(ContentBetaMcpToolResultBlockParamContentItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestTextBlock?>.Default.Equals(Text, other.Text) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaRequestMCPImageBlock?>.Default.Equals(Image, other.Image)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ContentBetaMcpToolResultBlockParamContentItem obj1, ContentBetaMcpToolResultBlockParamContentItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ContentBetaMcpToolResultBlockParamContentItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ContentBetaMcpToolResultBlockParamContentItem obj1, ContentBetaMcpToolResultBlockParamContentItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ContentBetaMcpToolResultBlockParamContentItem o && Equals(o);
        }
    }
}
