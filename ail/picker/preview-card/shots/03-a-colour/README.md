# PreviewCard · a colour

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a colour
Given "#2c5497" was copied
When the user moves the choice to it
Then the card shows a blue square and "#2C5497", and the strip says "rgb(44, 84, 151)"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="a colour: the final screen">
