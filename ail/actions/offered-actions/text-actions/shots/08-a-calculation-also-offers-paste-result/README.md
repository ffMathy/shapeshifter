# TextActions · a calculation also offers Paste result

✅ **Holds.** With "12*7+3" copied and the history open, the item's actions panel lists, in order: "Paste", "Paste as file", "Upload and paste link", "Paste result" ("Calculates this and pastes 87."), "Search the web", "Pin to clipboard". That matches the scenario exactly.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a calculation also offers Paste result
Given the text "12*7+3" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste result", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “12*7+3” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "12*7+3" copied from the E2E target window

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “12*7+3” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “12*7+3” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Hold down”">

10. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a calculation also offers Paste result: the final screen">
