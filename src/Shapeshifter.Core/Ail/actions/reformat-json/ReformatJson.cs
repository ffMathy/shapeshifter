using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that pastes copied JSON in the other shape: formatted when it is on one line, minified when it spans several.
/// </summary>
public sealed class ReformatJsonAction : IClipboardAction
{
    /// <summary>
    /// The longest text, in characters, that is looked at; longer texts are not offered this action.
    /// </summary>
    public const int MaxLength = 1048576;

    private const string HexDigits = "0123456789ABCDEF";

    /// <summary>
    /// The unique id of this action.
    /// </summary>
    public string Id => "reformat-json";

    /// <summary>
    /// The position of this action among the actions an item offers.
    /// </summary>
    public int Order => 40;

    /// <summary>
    /// Tells whether the text is at most <see cref="MaxLength"/> characters long and, without the white space at its start and end, is one strict JSON object or array.
    /// </summary>
    /// <param name="text">The text to look at, or null.</param>
    /// <returns>True when the text is such JSON; otherwise false.</returns>
    public static bool Parse(string? text)
    {
        if (text is null || text.Length > MaxLength)
        {
            return false;
        }

        return Reshape(text, null, false);
    }

    /// <summary>
    /// Writes the JSON with every object member and array element on its own line, indented by two spaces per level.
    /// </summary>
    /// <param name="text">The JSON to format.</param>
    /// <returns>The formatted JSON.</returns>
    public static string Format(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var output = new StringBuilder(text.Length * 2);
        if (!Reshape(text, output, true))
        {
            throw new FormatException("The text is not a strict JSON object or array.");
        }

        return output.ToString();
    }

    /// <summary>
    /// Writes the JSON with no white space between its values.
    /// </summary>
    /// <param name="text">The JSON to minify.</param>
    /// <returns>The minified JSON.</returns>
    public static string Minify(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var output = new StringBuilder(text.Length);
        if (!Reshape(text, output, false))
        {
            throw new FormatException("The text is not a strict JSON object or array.");
        }

        return output.ToString();
    }

    /// <summary>
    /// Tells whether the item is text holding a strict JSON object or array.
    /// </summary>
    /// <param name="item">The item to look at.</param>
    /// <returns>True when this action can reshape the item.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && Parse(item.Snapshot.Text);
    }

    /// <summary>
    /// Gets the title of this action for the item: format for JSON on one line, minify for JSON over several.
    /// </summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return IsOneLine(item) ? Strings.ActionFormatJson : Strings.ActionMinifyJson;
    }

    /// <summary>
    /// Gets the description of this action for the item, following its title.
    /// </summary>
    /// <param name="item">The item the action is offered for.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return IsOneLine(item) ? Strings.ActionFormatJsonDescription : Strings.ActionMinifyJsonDescription;
    }

    /// <summary>
    /// Pastes the item's JSON in the other shape, without adding it to the history.
    /// </summary>
    /// <param name="item">The item holding the JSON.</param>
    /// <param name="context">The context to paste through.</param>
    /// <param name="cancellationToken">Cancels the paste.</param>
    /// <returns>A task that completes once the JSON is pasted.</returns>
    public Task ExecuteAsync(ClipboardItem item, ActionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(context);
        string text = item.Snapshot.Text ?? string.Empty;
        string reshaped = IsOneLine(item) ? Format(text) : Minify(text);
        return context.WriteAndPasteAsync(new ClipboardSnapshot { Text = reshaped }, cancellationToken);
    }

    private static bool IsOneLine(ClipboardItem item)
    {
        string trimmed = (item.Snapshot.Text ?? string.Empty).Trim();
        return !trimmed.Contains('\n') && !trimmed.Contains('\r');
    }

    private static bool Reshape(string text, StringBuilder? output, bool indented)
    {
        return new Reshaper(text.Trim(), output, indented).Run();
    }

    private sealed class Reshaper(string text, StringBuilder? output, bool indented)
    {
        private readonly Stack<bool> containers = new();
        private int position;

        public bool Run()
        {
            SkipWhiteSpace();
            if (position >= text.Length || (text[position] != '{' && text[position] != '['))
            {
                return false;
            }

            while (true)
            {
                if (!ReadValue(out bool opened))
                {
                    return false;
                }

                if (opened)
                {
                    continue;
                }

                while (true)
                {
                    SkipWhiteSpace();
                    if (containers.Count == 0)
                    {
                        return position == text.Length;
                    }

                    if (position >= text.Length)
                    {
                        return false;
                    }

                    bool inObject = containers.Peek();
                    char c = text[position];
                    if (c == ',')
                    {
                        position++;
                        output?.Append(',');
                        NewLine();
                        if (inObject && !ReadName())
                        {
                            return false;
                        }

                        break;
                    }

                    if (c == (inObject ? '}' : ']'))
                    {
                        position++;
                        containers.Pop();
                        NewLine();
                        output?.Append(c);
                        continue;
                    }

                    return false;
                }
            }
        }

        private bool ReadValue(out bool opened)
        {
            opened = false;
            SkipWhiteSpace();
            if (position >= text.Length)
            {
                return false;
            }

            char c = text[position];
            if (c == '{' || c == '[')
            {
                bool isObject = c == '{';
                char close = isObject ? '}' : ']';
                position++;
                SkipWhiteSpace();
                if (position < text.Length && text[position] == close)
                {
                    position++;
                    output?.Append(c).Append(close);
                    return true;
                }

                containers.Push(isObject);
                output?.Append(c);
                NewLine();
                opened = true;
                return !isObject || ReadName();
            }

            if (c == '"')
            {
                return ReadString();
            }

            if (c == '-' || IsDigit(c))
            {
                return ReadNumber();
            }

            return ReadLiteral("true") || ReadLiteral("false") || ReadLiteral("null");
        }

        private bool ReadName()
        {
            SkipWhiteSpace();
            if (position >= text.Length || text[position] != '"' || !ReadString())
            {
                return false;
            }

            SkipWhiteSpace();
            if (position >= text.Length || text[position] != ':')
            {
                return false;
            }

            position++;
            output?.Append(':');
            if (indented)
            {
                output?.Append(' ');
            }

            return true;
        }

        private bool ReadString()
        {
            position++;
            output?.Append('"');
            while (position < text.Length)
            {
                char c = text[position++];
                if (c == '"')
                {
                    output?.Append('"');
                    return true;
                }

                if (c < ' ')
                {
                    return false;
                }

                if (c == '\\')
                {
                    if (position >= text.Length)
                    {
                        return false;
                    }

                    char escape = text[position++];
                    switch (escape)
                    {
                        case '"':
                            c = '"';
                            break;
                        case '\\':
                            c = '\\';
                            break;
                        case '/':
                            c = '/';
                            break;
                        case 'b':
                            c = '\b';
                            break;
                        case 'f':
                            c = '\f';
                            break;
                        case 'n':
                            c = '\n';
                            break;
                        case 'r':
                            c = '\r';
                            break;
                        case 't':
                            c = '\t';
                            break;
                        case 'u':
                            if (position + 4 > text.Length)
                            {
                                return false;
                            }

                            int value = 0;
                            for (int i = 0; i < 4; i++)
                            {
                                int digit = HexValue(text[position + i]);
                                if (digit < 0)
                                {
                                    return false;
                                }

                                value = (value * 16) + digit;
                            }

                            position += 4;
                            c = (char)value;
                            break;
                        default:
                            return false;
                    }
                }

                WriteChar(c);
            }

            return false;
        }

        private void WriteChar(char c)
        {
            if (output is null)
            {
                return;
            }

            switch (c)
            {
                case '"':
                    output.Append("\\\"");
                    break;
                case '\\':
                    output.Append("\\\\");
                    break;
                case '\n':
                    output.Append("\\n");
                    break;
                case '\r':
                    output.Append("\\r");
                    break;
                case '\t':
                    output.Append("\\t");
                    break;
                default:
                    if (c < ' ')
                    {
                        output.Append("\\u00").Append(HexDigits[c >> 4]).Append(HexDigits[c & 0xF]);
                    }
                    else
                    {
                        output.Append(c);
                    }

                    break;
            }
        }

        private bool ReadNumber()
        {
            int start = position;
            if (text[position] == '-')
            {
                position++;
            }

            if (position >= text.Length)
            {
                return false;
            }

            if (text[position] == '0')
            {
                position++;
            }
            else if (!ReadDigits())
            {
                return false;
            }

            if (position < text.Length && text[position] == '.')
            {
                position++;
                if (!ReadDigits())
                {
                    return false;
                }
            }

            if (position < text.Length && (text[position] == 'e' || text[position] == 'E'))
            {
                position++;
                if (position < text.Length && (text[position] == '+' || text[position] == '-'))
                {
                    position++;
                }

                if (!ReadDigits())
                {
                    return false;
                }
            }

            output?.Append(text, start, position - start);
            return true;
        }

        private bool ReadDigits()
        {
            int start = position;
            while (position < text.Length && IsDigit(text[position]))
            {
                position++;
            }

            return position > start;
        }

        private bool ReadLiteral(string word)
        {
            if (!text.AsSpan(position).StartsWith(word.AsSpan()))
            {
                return false;
            }

            position += word.Length;
            output?.Append(word);
            return true;
        }

        private void SkipWhiteSpace()
        {
            while (position < text.Length && text[position] is ' ' or '\t' or '\n' or '\r')
            {
                position++;
            }
        }

        private void NewLine()
        {
            if (indented)
            {
                output?.Append('\n').Append(' ', containers.Count * 2);
            }
        }

        private static bool IsDigit(char c)
        {
            return c is >= '0' and <= '9';
        }

        private static int HexValue(char c)
        {
            return c switch
            {
                >= '0' and <= '9' => c - '0',
                >= 'a' and <= 'f' => c - 'a' + 10,
                >= 'A' and <= 'F' => c - 'A' + 10,
                _ => -1,
            };
        }
    }
}
