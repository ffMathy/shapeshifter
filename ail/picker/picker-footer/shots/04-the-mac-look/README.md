# PickerFooter · the Mac look

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Mac look
Given the Mac look with the paste shortcut on Cmd
Then the first key cap is "⌘", and the header says "Release ⌘ to paste", or "Press Enter to paste" once kept open
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="384" alt="the Mac look: the final screen">
