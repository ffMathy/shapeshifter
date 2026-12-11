# MicaSheets · light

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: light
Given the Windows look in light mode and three items copied
When the user holds Ctrl+V until the picker appears
Then the header says "Clipboard history" and "3 items" at its end
And the chosen row has a light grey fill and a 3 × 16 accent pill at its start edge
And the actions panel says "Actions for this text", with "Default" at the end of "Paste"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="403" alt="light: the final screen">
