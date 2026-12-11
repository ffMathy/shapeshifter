# TextActions · text with links also offers the link actions

✅ **Holds.** With the copied text "see https://example.com/a.png and https://example.org" selected in the history, the Actions panel lists, in order: "Paste", "Paste as file", "Upload and paste link", "Copy image from link", "Open links", "Search the web", "Pin to clipboard". This matches the scenario exactly.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: text with links also offers the link actions
Given the text "see https://example.com/a.png and https://example.org" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Copy image from link", "Open links", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “see https://example.com/a.png and https…” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "see https://example.com/a.png and https://example.org" copied from the E2E target window

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “see https://example.com/a.png and https…” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “see https://example.com/a.png and https…” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Text field of Avalonia Application”">

6. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click the text editor's text box” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text with links also offers the link actions: the final screen">
