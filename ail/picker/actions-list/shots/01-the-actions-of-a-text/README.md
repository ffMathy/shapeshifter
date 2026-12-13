# ActionsList · the actions of a text

✅ **Holds.** With "dotnet run --project src/App" chosen, the actions list shows, in order: "Paste" ("Pastes clipboard contents as-is."), "Paste as file" ("Saves this text to a .txt file and pastes the file."), "Upload and paste link" ("Uploads this text to Catbox and pastes a public link to it."), "Search the web" ("Searches DuckDuckGo for this text in your browser.") and "Pin to clipboard" ("Keeps this item at the top, saved for next time."). "Paste" has a blue check mark at its end, and its title and clipboard icon are in the blue accent colour.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the actions of a text
Given "dotnet run --project src/App" is chosen
Then the actions are, in this order, "Paste" with "Pastes clipboard contents as-is.", "Paste as file" with "Saves this text to a .txt file and pastes the file.", "Upload and paste link", "Search the web" and "Pin to clipboard", each with its description
And "Paste" is marked as the default with a check mark, its title and icon in the accent colour
```

**Test data**

- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "dotnet run --project src/App" copied from the Shapeshifter E2E Target window, so it is the only history item

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “dotnet run --project src/App” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: click “Let go”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Let go”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the actions of a text: the final screen">
