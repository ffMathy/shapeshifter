# TextActions · text with spaces or blank lines around it also offers Paste trimmed

✅ **Holds.** Holding Ctrl+V opened the history with the copied item "  padded \n" selected (preview: "2 lines · 10 characters"). Its Actions panel lists "Paste", "Paste as file", "Paste trimmed", "Upload and paste link", "Search the web" and "Pin to clipboard": exactly the six actions the scenario names, in that order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: text with spaces or blank lines around it also offers Paste trimmed
Given the text "  padded \n" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Paste trimmed", "Upload and paste link", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “  padded 
” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the clipboard history holds one copied text, "  padded \n"

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “  padded 
” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “  padded 
” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Text field of Avalonia Application”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text with spaces or blank lines around it also offers Paste trimmed: the final screen">
