# Picker · the parts of the picker

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the parts of the picker
Given "alpha", "bravo" and "dotnet run --project src/App" were copied, in that order
When the user holds Ctrl+V until the picker appears
Then the header says "Shapeshifter"
And the history is titled "History" with "3 items" beside it
And the row "dotnet run --project src/App" is chosen, its preview shows the same text and its actions are listed under "Actions"
And the footer shows the keys
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="the parts of the picker: the final screen">
