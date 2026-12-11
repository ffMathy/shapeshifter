# ActionsList · the heading in the Windows look

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the heading in the Windows look
Given the Windows look and a text chosen
Then the heading says "Actions for this text", and "Default" is written at the end of "Paste"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="403" alt="the heading in the Windows look: the final screen">
