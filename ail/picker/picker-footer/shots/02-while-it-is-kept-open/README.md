# PickerFooter · while it is kept open

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while it is kept open
When the user taps Space
Then the footer shows "Enter" "Paste", "V" "↑↓" "Move", "1–9" "Jump", "←→" "Actions", "S" "Search", "Del" "Remove", "Esc" "Close"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="while it is kept open: the final screen">
