# ActionsList · the actions of a text

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the actions of a text
Given "dotnet run --project src/App" is chosen
Then the actions are, in this order, "Paste" with "Pastes clipboard contents as-is.", "Paste as file" with "Saves this text to a .txt file and pastes the file.", "Upload and paste link", "Search the web" and "Pin to clipboard", each with its description
And "Paste" is marked as the default with a check mark, its title and icon in the accent colour
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="the actions of a text: the final screen">
