# PickerFooter · while searching

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while searching
When the user taps S
Then the footer shows "Enter" "Paste", "↑↓" "Move", "←→" "Actions", "Esc" "Cancel"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="while searching: the final screen">
