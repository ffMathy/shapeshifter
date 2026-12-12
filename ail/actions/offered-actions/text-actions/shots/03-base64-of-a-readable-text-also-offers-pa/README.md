# TextActions · Base64 of a readable text also offers Paste decoded Base64

✅ **Holds.** With the copied item "aGVsbG8gd29ybGQ=" selected in the history, the Actions list shows, in order: "Paste", "Paste as file", "Upload and paste link", "Paste decoded Base64", "Search the web", "Pin to clipboard". That matches the scenario exactly.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Base64 of a readable text also offers Paste decoded Base64
Given the Base64 of a readable text, such as "aGVsbG8gd29ybGQ=", was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste decoded Base64", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “aGVsbG8gd29ybGQ=” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "aGVsbG8gd29ybGQ=" copied from the E2E target window, as the only history item

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “aGVsbG8gd29ybGQ=” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “aGVsbG8gd29ybGQ=” into “Text”">

3. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1 s after click “Run tool”">

4. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 2 s after click “Run tool”">

5. 👁 watched, click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, click “Tray icon”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: click “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Text field of Avalonia Application”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="Base64 of a readable text also offers Paste decoded Base64: the final screen">
