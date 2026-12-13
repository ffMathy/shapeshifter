# TextActions · text with links also offers the link actions

✅ **Holds.** With the copied text "see https://example.com/a.png and https://example.org" selected in the history, the Actions panel lists "Paste", "Paste as file", "Upload and paste link", "Copy image from link", "Open links", "Search the web", "Pin to clipboard". These are exactly the scenario's actions, in its order.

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
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied the text "see https://example.com/a.png and https://example.org" from the E2E target window

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “see https://example.com/a.png and https…” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “see https://example.com/a.png and https…” into “Text”">

3. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1.1 s after click “Run tool”">

4. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 2.1 s after click “Run tool”">

5. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 3 s after click “Run tool”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Text field of Avalonia Application”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Hold down”">

12. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Hold down”">

13. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text with links also offers the link actions: the final screen">
