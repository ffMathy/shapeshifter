# TextActions · a colour also offers it in the other notations

✅ **Holds.** With "#3584e4" copied and the history opened by holding Ctrl+V, the Actions panel for that item lists, in order: "Paste", "Paste as file", "Upload and paste link", "Paste as RGB colour" (rgb(53, 132, 228)), "Paste as HSL colour" (hsl(213, 76%, 55%)), "Search the web", "Pin to clipboard". This matches the scenario exactly.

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "#3584e4" copied from the E2E Target window

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “#3584e4” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “#3584e4” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Text field of Avalonia Application”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a colour also offers it in the other notations: the final screen">
