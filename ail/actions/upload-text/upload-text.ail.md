# Upload text and paste link

"Upload and paste link" on a text uploads it to Catbox as a .txt file and
pastes a public link to it. Catbox's link is the file itself, so whoever opens
it sees the raw text, with nothing around it. Like UploadImage it sends what
was copied off the computer, so no check runs it.

```ail
node UploadText : fn   level: 3-system
  why   Sharing a log, a snippet of code or a long message in a chat, a ticket
        or a form that cuts long text needs a link to the text itself, and
        getting one meant opening a pastebin and pasting it there first
        (#56 "Pastebin / github gists integration").   <- Actions
  what
    UploadTextAction is an IClipboardAction with Id "upload-text" and Order 35:
      CanExecute(item) is true when item.Kind is Text and item.Snapshot.Text holds something other than whitespace
      GetTitle(item) gives "Upload and paste link", the same title as UploadImage
      GetDescription(item) gives "Uploads this text to Catbox and pastes a public link to it."
      GetTitle(item) is Strings.ActionUploadText; GetDescription(item) is Localizer.Format(Strings.ActionUploadTextDescription, Catbox.Name)
    UploadTextAction.MediaType: text = "text/plain; charset=utf-8"
    ExecuteAsync uploads with Catbox.UploadAsync(context.Http, the file, "Text <yyyy-MM-dd HH.mm.ss>.txt", MediaType), the time being CapturedAt in local time
      the file holds the UTF-8 byte order mark EF BB BF, then the text in UTF-8
      then pastes a snapshot holding only the link's text with context.WriteAndPasteAsync, then adds that snapshot with context.History.Add
      and logs "Uploaded a text to {Service}" with Catbox.Name
    ExecuteAsync for an item it already uploaded (the same item.Id) uploads nothing: it pastes the remembered link, adds its snapshot to the history and logs, just as the first time
      the links are remembered by the UploadTextAction instance, keyed by item.Id; the app keeps one instance while it runs
    examples
      ExecuteAsync(text "héllo wörld" captured 2026-11-20 13:05:09 local) => uploads "Text 2026-11-20 13.05.09.txt" as text/plain; charset=utf-8, holding EF BB BF then "héllo wörld" in UTF-8
      Catbox answers 200 "https://files.catbox.moe/abc123.txt" => pastes the text "https://files.catbox.moe/abc123.txt", and adds it to the history as its newest item
      ExecuteAsync(the same item again) => no second upload; the link remembered for that item is pasted again
      Catbox answers 412 "Invalid uploader" => HttpRequestException; nothing pasted, nothing added to the history
      CanExecute(text "   ") => false
      CanExecute(raw "text/html" only, no plain text) => false
      CanExecute(text "caption" + image, as office suites copy) => true; the text is uploaded, not the image
  how
    decide Catbox, the host UploadImage already uses
      because the owner chose it over paste.gg and paste.rs for #56: one host for every upload, anonymous and without an account
      rejected paste.gg, the first choice, because the owner preferred Catbox; it also deletes anonymous pastes after 7 days
      rejected GitHub Gist and Pastebin because both need an account or a key
    decide the link pasted is Catbox's own link to the file
      because it already is the raw text: there is no page around it to strip
    decide a byte order mark comes first
      because Catbox may announce no character set, and with the mark a browser still reads the text as UTF-8; paste-as-file writes its .txt the same way
    decide the same title as UploadImage, with its own description
      because an item is either a text or an image, so the two never appear in one list, and the description says which is uploaded
    decide text that is only whitespace offers no upload
      because a link to nothing visible is of no use to anyone
    decide formatted text uploads its plain text only
      because a .txt file shows the words; the formatting would show as markup
    decide each item is uploaded at most once while Shapeshifter runs, a failure is logged and nothing is pasted, and an upload cannot be deleted
      because UploadImage does the same, for the reasons it records
  uses      Catbox, ClipboardAction, ClipboardItem, ActionContext, Localization
  sources
    GitHub issue #56 and its comments; the owner's answer in this change: Catbox, not paste.gg
    src/Shapeshifter.Core/Actions/UploadActions.cs, UploadTextAction
    not driven: an upload sends the text to a public host; from this change's sandbox Catbox answered "Invalid uploader" to every upload, images too
```
