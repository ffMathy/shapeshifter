# BoxedSheet · the Linux picker

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Linux picker
Given "dotnet run --project src/App" and six other items were copied
When the user holds Ctrl+V until the picker appears
Then the header shows the clipboard icon and "Shapeshifter" centred
And "History" is written above the history's card with "7 items" at the card's end
And the chosen row is tinted pale blue and ringed in blue, its tile white with a blue icon
And "Actions" and "→ to choose" head the actions' card, and "Paste" is blue with a blue check mark at its end
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="the Linux picker: the final screen">
