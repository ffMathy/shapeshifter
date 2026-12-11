# PreviewCard · code

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code
Given "dotnet run --project src/App" was copied
When the user holds Ctrl+V until the picker appears
Then the card shows "dotnet run --project src/App" in a monospaced font, and the strip says "28 characters"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="code: the final screen">
