# Clipboard action

```ail
node ClipboardAction : data   level: 3-system   @existing
  why   The picker lists actions by one interface, whoever wrote them.   <- Foundation
  what
    type IClipboardAction = { Id: text, Order: integer, GetTitle(item: ClipboardItem) -> text, GetDescription(item: ClipboardItem) -> text, CanExecute(item: ClipboardItem) -> boolean, ExecuteAsync(item: ClipboardItem, context: ActionContext, cancellationToken) -> later nothing }
      ExecuteAsync's cancellationToken is optional, and defaults to none
  uses  ClipboardItem, ActionContext
  sources
    src/Shapeshifter.Core/Actions/IClipboardAction.cs
```
