# Refraction · the Mac picker

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Mac picker
Given the Mac look, the paste shortcut on Cmd and five items copied
When the user holds Cmd+V until the picker appears
Then the header says "Clipboard", "5 items" in a pill, and "Release ⌘ to paste" at its end
And the chosen row is an accent capsule with a chevron at its end
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="384" alt="the Mac picker: the final screen">
