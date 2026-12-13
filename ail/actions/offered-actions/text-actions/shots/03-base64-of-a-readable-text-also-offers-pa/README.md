# TextActions · Base64 of a readable text also offers Paste decoded Base64

✅ **Holds.** After copying "aGVsbG8gd29ybGQ=" and holding Ctrl+V, the history shows that item selected. Its Actions panel lists "Paste", "Paste as file", "Upload and paste link", "Paste decoded Base64", "Search the web", "Pin to clipboard", exactly the scenario's list in its order.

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
- copied the text "aGVsbG8gd29ybGQ=" (Base64 of "hello world") with the Copy text tool

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “aGVsbG8gd29ybGQ=” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “aGVsbG8gd29ybGQ=” into “Text”">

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

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="Base64 of a readable text also offers Paste decoded Base64: the final screen">
