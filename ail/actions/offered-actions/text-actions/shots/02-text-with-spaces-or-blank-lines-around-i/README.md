# TextActions · text with spaces or blank lines around it also offers Paste trimmed

✅ **Holds.** With the history open on the copied "  padded " item, its Actions list shows "Paste", "Paste as file", "Paste trimmed", "Upload and paste link", "Search the web", "Pin to clipboard", exactly as the scenario states. The detail panel counts 9 characters, so the trailing newline may not have survived the copy, but the leading spaces still make Paste trimmed apply.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: text with spaces or blank lines around it also offers Paste trimmed
Given the text "  padded \n" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Paste trimmed", "Upload and paste link", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “  padded \n” into “Text”
- chose “Read the clipboard” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied the text "  padded \n" with the desktop Copy text tool, then held Ctrl+V in the E2E Target window to open the history

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “  padded \n” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “  padded \n” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Read the clipboard” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: click “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Text field of Avalonia Application”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text with spaces or blank lines around it also offers Paste trimmed: the final screen">
