// ail-derived-from: DecodeBase64@205dd58ada813627
using System.Threading.Tasks;
using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Tests.Actions;
using Xunit;

namespace Shapeshifter.Core.Ail.Tests;

/// <summary>Derived checks for the DecodeBase64 node, one per example in its spec.</summary>
public sealed class DecodeBase64Tests
{
    /// <summary>Example 1: standard Base64 with padding decodes to its text.</summary>
    [Fact(DisplayName = "example 1: TryDecode(\"aGVsbG8gd29ybGQ=\") => \"hello world\"")]
    public void Example01()
    {
        Assert.Equal("hello world", DecodeBase64Action.TryDecode("aGVsbG8gd29ybGQ="));
    }

    /// <summary>Example 2: the missing padding is added.</summary>
    [Fact(DisplayName = "example 2: TryDecode(\"aGVsbG8gd29ybGQ\") => \"hello world\"; the missing padding is added")]
    public void Example02()
    {
        Assert.Equal("hello world", DecodeBase64Action.TryDecode("aGVsbG8gd29ybGQ"));
    }

    /// <summary>Example 3: line breaks and surrounding white space are skipped.</summary>
    [Fact(DisplayName = "example 3: TryDecode(\"  aGVsbG8g\\nd29ybGQ=\\n\") => \"hello world\"; line breaks, as in e-mail, are skipped")]
    public void Example03()
    {
        Assert.Equal("hello world", DecodeBase64Action.TryDecode("  aGVsbG8g\nd29ybGQ=\n"));
    }

    /// <summary>Example 4: the URL-safe alphabet is accepted.</summary>
    [Fact(DisplayName = "example 4: TryDecode(\"PDw_Pz4-\") => \"<<??>>\"; the URL-safe alphabet")]
    public void Example04()
    {
        Assert.Equal("<<??>>", DecodeBase64Action.TryDecode("PDw_Pz4-"));
    }

    /// <summary>Example 5: multi-byte UTF-8 decodes to its characters.</summary>
    [Fact(DisplayName = "example 5: TryDecode(\"w6bDuMOl\") => \"æøå\"")]
    public void Example05()
    {
        Assert.Equal("æøå", DecodeBase64Action.TryDecode("w6bDuMOl"));
    }

    /// <summary>Example 6: double padding decodes.</summary>
    [Fact(DisplayName = "example 6: TryDecode(\"dGVzdA==\") => \"test\"")]
    public void Example06()
    {
        Assert.Equal("test", DecodeBase64Action.TryDecode("dGVzdA=="));
    }

    /// <summary>Example 7: texts shorter than 8 characters give nothing.</summary>
    [Fact(DisplayName = "example 7: TryDecode(\"dGVzdA\") => nothing; shorter than 8 characters")]
    public void Example07()
    {
        Assert.Null(DecodeBase64Action.TryDecode("dGVzdA"));
    }

    /// <summary>Example 8: a space is not Base64.</summary>
    [Fact(DisplayName = "example 8: TryDecode(\"hello world\") => nothing; a space is not Base64")]
    public void Example08()
    {
        Assert.Null(DecodeBase64Action.TryDecode("hello world"));
    }

    /// <summary>Example 9: a word that decodes, but not to UTF-8, gives nothing.</summary>
    [Fact(DisplayName = "example 9: TryDecode(\"username\") => nothing; it decodes, but not to UTF-8")]
    public void Example09()
    {
        Assert.Null(DecodeBase64Action.TryDecode("username"));
    }

    /// <summary>Example 10: a Unix time whose padded form is not valid Base64 gives nothing.</summary>
    [Fact(DisplayName = "example 10: TryDecode(\"1795703400\") => nothing; a Unix time, whose padded form is not valid Base64")]
    public void Example10()
    {
        Assert.Null(DecodeBase64Action.TryDecode("1795703400"));
    }

    /// <summary>Example 11: control characters in the result give nothing.</summary>
    [Fact(DisplayName = "example 11: TryDecode(\"AAECAwQF\") => nothing; bytes 0 to 5 are control characters")]
    public void Example11()
    {
        Assert.Null(DecodeBase64Action.TryDecode("AAECAwQF"));
    }

    /// <summary>Example 12: = anywhere but the end gives nothing.</summary>
    [Fact(DisplayName = "example 12: TryDecode(\"aGVsbG8=d29y\") => nothing; = only at the end")]
    public void Example12()
    {
        Assert.Null(DecodeBase64Action.TryDecode("aGVsbG8=d29y"));
    }

    /// <summary>Example 13: no text gives nothing.</summary>
    [Fact(DisplayName = "example 13: TryDecode(nothing) => nothing")]
    public void Example13()
    {
        Assert.Null(DecodeBase64Action.TryDecode(null));
    }

    /// <summary>Example 14: the action is offered for a Base64 text item.</summary>
    [Fact(DisplayName = "example 14: CanExecute(text \"aGVsbG8gd29ybGQ=\") => true")]
    public void Example14()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "aGVsbG8gd29ybGQ=" });
        var action = new DecodeBase64Action();

        Assert.True(action.CanExecute(item));
    }

    /// <summary>Example 15: the action is not offered for an image item.</summary>
    [Fact(DisplayName = "example 15: CanExecute(PNG image) => false")]
    public void Example15()
    {
        using var harness = new ActionTestHarness();
        byte[] png =
        [
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
            0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
            0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
            0x08, 0x06, 0x00, 0x00, 0x00, 0x1F, 0x15, 0xC4, 0x89,
        ];
        var item = harness.AddToHistory(new ClipboardSnapshot { Image = png });
        var action = new DecodeBase64Action();

        Assert.False(action.CanExecute(item));
    }

    /// <summary>Example 16: executing pastes the decoded text and leaves the history unchanged.</summary>
    [Fact(DisplayName = "example 16: ExecuteAsync(text \"aGVsbG8gd29ybGQ=\") => pastes { Text: \"hello world\" }; the history is unchanged")]
    public async Task Example16()
    {
        using var harness = new ActionTestHarness();
        var item = harness.AddToHistory(new ClipboardSnapshot { Text = "aGVsbG8gd29ybGQ=" });
        var historyCountBefore = harness.History.Items.Count;
        var action = new DecodeBase64Action();

        await action.ExecuteAsync(item, harness.Context, ActionTestHarness.Ct);

        Assert.Single(harness.Backend.Writes);
        Assert.Equal("hello world", harness.Backend.Writes[0].Text);
        Assert.Equal(1, harness.Paste.Calls);
        Assert.Equal(historyCountBefore, harness.History.Items.Count);
        Assert.Equal(item.Id, harness.History.Items[0].Id);
    }
}
