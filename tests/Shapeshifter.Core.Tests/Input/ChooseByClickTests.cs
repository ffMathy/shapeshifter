using Shapeshifter.Core.Clipboard;
using Shapeshifter.Core.Input;
using Shapeshifter.Core.Platform;

namespace Shapeshifter.Core.Tests.Input;

/// <summary>A click on an item or an action in the picker chooses it, as the keys would.</summary>
public sealed class ChooseByClickTests
{
    private static Guid Id(int index) => GestureHarness.IdFor(index);

    private static PickerSelection SingleUpdate(GestureResult result) =>
        Assert.IsType<UpdatePicker>(Assert.Single(result.Effects)).Selection;

    [Fact]
    public void ClickingAnItem_ChoosesIt_AndReleasingTheModifierPastesIt()
    {
        var h = GestureHarness.WithItems(3);
        h.StartAndShow();

        var selection = SingleUpdate(h.Machine.ChooseItem(2));

        Assert.Equal(2, selection.SelectedIndex);
        Assert.Equal(PickerPane.Items, selection.Pane);
        var effects = h.Up(GestureKey.Modifier).Effects;
        Assert.IsType<HidePicker>(effects[0]);
        Assert.Equal(new PerformAction(Id(2), 0), effects[1]);
    }

    [Fact]
    public void ClickingTheDefaultItem_AfterMovingAway_PastesIt()
    {
        var h = GestureHarness.WithItems(3);
        h.StartAndShow();
        h.Press(GestureKey.Down);

        h.Machine.ChooseItem(0);

        Assert.Equal(new PerformAction(Id(0), 0), h.Up(GestureKey.Modifier).Effects[1]);
    }

    [Fact]
    public void ClickingAnAction_ChoosesIt_AndEnterPerformsIt()
    {
        var h = GestureHarness.WithItems(3, actionCount: 4);
        h.StartAndShow();
        h.Machine.ChooseItem(1);

        var selection = SingleUpdate(h.Machine.ChooseAction(2));

        Assert.Equal(PickerPane.Actions, selection.Pane);
        Assert.Equal(2, selection.SelectedActionIndex);
        Assert.Equal(new PerformAction(Id(1), 2), h.Press(GestureKey.Enter).Effects[1]);
    }

    [Fact]
    public void ClickingAnotherItem_StartsAgainAtItsFirstAction()
    {
        var h = GestureHarness.WithItems(3);
        h.StartAndShow();
        h.Machine.ChooseAction(1);

        var selection = SingleUpdate(h.Machine.ChooseItem(2));

        Assert.Equal(0, selection.SelectedActionIndex);
    }

    [Fact]
    public void Clicks_OutsideAGesture_OrPastTheEnd_DoNothing()
    {
        var h = GestureHarness.WithItems(3, actionCount: 2);
        Assert.Equal(GestureResult.PassThrough, h.Machine.ChooseItem(0));

        h.Start();
        Assert.Equal(GestureResult.PassThrough, h.Machine.ChooseItem(1));

        h.Advance(h.Machine.ShowDelay);
        Assert.Equal(GestureResult.PassThrough, h.Machine.ChooseItem(3));
        Assert.Equal(GestureResult.PassThrough, h.Machine.ChooseItem(-1));
        Assert.Equal(GestureResult.PassThrough, h.Machine.ChooseAction(2));
        Assert.Equal(new PasteCurrentClipboard(), h.Up(GestureKey.Modifier).Effects[1]);
    }

    [Fact]
    public void ClickingAResult_WhileSearching_SelectsIt_AndEnterPerformsIt()
    {
        var search = new PickerSearch(new[] { "apple", "banana", "cherry" }
            .Select((text, i) => new SearchableItem(new GestureItem(Id(i), 3), HistorySearch.Normalize(text))).ToArray());

        Assert.Equal(2, SingleUpdate(search.ChooseItem(2)).SelectedIndex);
        var actions = SingleUpdate(search.ChooseAction(1));
        Assert.Equal(PickerPane.Actions, actions.Pane);
        Assert.Equal(1, actions.SelectedActionIndex);
        Assert.Equal(GestureResult.PassThrough, search.ChooseItem(3));

        var effects = search.Handle(new PickerSearchInput(PickerSearchKey.Enter)).Effects;
        Assert.Equal(new PerformAction(Id(2), 1), effects[^1]);
    }
}
