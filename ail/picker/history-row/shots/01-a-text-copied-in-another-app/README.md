# HistoryRow · a text copied in another app

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text copied in another app
Given "focus 7svfio" was copied in the window "Shapeshifter E2E Target"
When the user holds Ctrl+V until the picker appears
Then its row shows a page icon, "focus 7svfio" and, below it, that window's icon and "Shapeshifter E2E Target", and "Just now" at the end
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="a text copied in another app: the final screen">
