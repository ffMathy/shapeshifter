# PreviewCard · one file, on Linux

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: one file, on Linux
Given only "notes.txt" was copied, from the folder "/tmp/files"
Then the card shows its icon and "notes.txt", and the strip shows a folder icon and "/tmp/files"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="one file, on Linux: the final screen">
