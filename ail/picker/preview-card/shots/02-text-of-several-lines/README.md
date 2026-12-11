# PreviewCard · text of several lines

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: text of several lines
Given "line one of three", "line two of three" and "line three of three" were copied as one text on three lines
Then the card shows the three lines as three lines, and the strip says "3 lines · 55 characters"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="text of several lines: the final screen">
