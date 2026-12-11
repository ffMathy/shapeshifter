using Shapeshifter.Core.Actions;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Localization;

namespace Shapeshifter.Core.Ail;

/// <summary>
/// An action that looks up a short copied text with a web search in the user's browser.
/// </summary>
public sealed class SearchWebAction : IClipboardAction
{
    /// <summary>
    /// The name of the search engine the text is sent to.
    /// </summary>
    public const string EngineName = "DuckDuckGo";

    /// <summary>
    /// The most characters a text may have, once trimmed, to be searched.
    /// </summary>
    public const int MaxLength = 200;

    private const string SearchPrefix = "https://duckduckgo.com/?q=";

    /// <summary>
    /// The unique id of this action.
    /// </summary>
    public string Id => "search-web";

    /// <summary>
    /// The position of this action among the actions.
    /// </summary>
    public int Order => 220;

    /// <summary>
    /// Gives the search link for a text, or null when the text is not something to search for.
    /// </summary>
    /// <param name="text">The copied text, or null.</param>
    /// <returns>The absolute search link, or null.</returns>
    public static System.Uri? SearchUrl(string? text)
    {
        if (text is null)
        {
            return null;
        }

        string trimmed = text.Trim();
        if (trimmed.Length == 0 || trimmed.Length > MaxLength)
        {
            return null;
        }

        bool hasLetterOrDigit = false;
        foreach (char c in trimmed)
        {
            if (c == '\n' || c == '\r')
            {
                return null;
            }

            if (char.IsLetterOrDigit(c))
            {
                hasLetterOrDigit = true;
            }
        }

        if (!hasLetterOrDigit || IsLinkOnItsOwn(trimmed))
        {
            return null;
        }

        return new System.Uri(SearchPrefix + System.Uri.EscapeDataString(trimmed), System.UriKind.Absolute);
    }

    /// <summary>
    /// Tells whether the item is a text that can be searched for.
    /// </summary>
    /// <param name="item">The item to check.</param>
    /// <returns>True when the item's text gives a search link.</returns>
    public bool CanExecute(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return item.Kind == ClipboardContentKind.Text && SearchUrl(item.Snapshot.Text) is not null;
    }

    /// <summary>
    /// Gives the title of this action.
    /// </summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized title.</returns>
    public string GetTitle(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return Strings.ActionSearchWeb;
    }

    /// <summary>
    /// Gives the description of this action, naming the search engine the text is sent to.
    /// </summary>
    /// <param name="item">The item the action is for.</param>
    /// <returns>The localized description.</returns>
    public string GetDescription(ClipboardItem item)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        return Localizer.Format(Strings.ActionSearchWebDescription, EngineName);
    }

    /// <summary>
    /// Opens the web search for the item's text in the browser; nothing is pasted.
    /// </summary>
    /// <param name="item">The item whose text is searched for.</param>
    /// <param name="context">The context that gives the launcher.</param>
    /// <param name="cancellationToken">The token to cancel with.</param>
    /// <returns>A task that completes once the link is handed to the launcher.</returns>
    public System.Threading.Tasks.Task ExecuteAsync(ClipboardItem item, ActionContext context, System.Threading.CancellationToken cancellationToken = default)
    {
        System.ArgumentNullException.ThrowIfNull(item);
        System.ArgumentNullException.ThrowIfNull(context);

        System.Uri? url = SearchUrl(item.Snapshot.Text);
        if (url is not null)
        {
            context.Launcher.OpenUrl(url);
        }

        return System.Threading.Tasks.Task.CompletedTask;
    }

    private static bool IsLinkOnItsOwn(string text)
    {
        string rest;
        if (text.StartsWith("http://", System.StringComparison.OrdinalIgnoreCase))
        {
            rest = text.Substring("http://".Length);
        }
        else if (text.StartsWith("https://", System.StringComparison.OrdinalIgnoreCase))
        {
            rest = text.Substring("https://".Length);
        }
        else
        {
            return false;
        }

        foreach (char c in rest)
        {
            if (char.IsWhiteSpace(c))
            {
                return false;
            }
        }

        return true;
    }
}
