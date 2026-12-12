# TextActions · a colour also offers it in the other notations

✅ **Holds.** With the copied "#3584e4" selected in the Shapeshifter history, its Actions list shows exactly "Paste", "Paste as file", "Upload and paste link", "Paste as RGB colour" (rgb(53, 132, 228)), "Paste as HSL colour" (hsl(213, 76%, 55%)), "Search the web", "Pin to clipboard", in the order the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a colour also offers it in the other notations
Given the text "#3584e4" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste as RGB colour", "Paste as HSL colour", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “#3584e4” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "#3584e4" copied with the Copy text tool

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “#3584e4” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “#3584e4” into “Text”">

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

<img src="final.png" width="512" alt="a colour also offers it in the other notations: the final screen">
