# The general actions

The actions of the catalog that have no node of their own: Paste, Paste as
file, Paste as plain text, Paste as compressed file, Open links and Pin. What
each one does when it runs.

```ail
node GeneralActions : fn   level: 3-system
  why   The actions every kind of item shares must do exactly the same on each
        platform, so what they write and paste is pinned here.   <- ActionCatalog
  what
    PasteAction, PasteAsFileAction, PastePlainTextAction, PasteAsZipAction, OpenLinksAction and TogglePinAction are IClipboardActions with Ids "paste", "paste-as-file", "paste-plain-text", "paste-as-zip", "open-links" and "toggle-pin", offered as ActionCatalog lists
    examples
      open-links.GetTitle(text "https://example.org") => "Open link";  with two links => "Open links"
      paste-as-file.GetDescription(JPEG image) => "Saves this image to a .jpg file and pastes the file."
      paste: ExecuteAsync(item) => WriteAndPasteAsync(item.Snapshot), then History.MoveToTop(item.Id) (no move for a pinned item)
      paste-plain-text: no plain text + HTML "<span>Hello <b>bold</b> <a href=\"x\">world</a></span>" => pastes { Text: "Hello bold world" }
      paste-as-file: text item captured 2026-11-20 12:57:21 local => <temp>/Text files/<id N>/Text 2026-11-20 12.57.21.txt, UTF-8 with a byte order mark, pasted as { Files: [that path] }
      paste-as-file: JPEG image => <temp>/Image files/<id N>/Image <time>.jpg
      toggle-pin, unpinned => PinnedItems.SaveAsync(item), then History.SetPinned(id, true)
      toggle-pin, pinned => History.SetPinned(id, false), then PinnedItems.DeleteAsync(id)
      paste-as-zip(["/a/x.txt", "/a/y.txt"]) => <temp>/Compressed files/<8 hex>/a.zip, pasted as { Files: [that path] } with WriteAndPasteAsync, not added to the history;  one file "/a/b.txt" => b.zip;  parents differ => Archive.zip
  uses      ClipboardAction, ClipboardItem, ActionContext, TempFolder, Localization
  sources
    src/Shapeshifter.Core/Actions/PasteActions.cs, FileActions.cs, LinkActions.cs, PinActions.cs
    driven on Linux 2026-11-20: the Text and Image files written on disk
```
