# TextActions · an e-mail address also offers Write email

✅ **Holds.** With "anna@example.com" copied and its actions opened from the history (Ctrl+V held, then →), the Actions list reads exactly "Paste", "Paste as file", "Upload and paste link", "Write email" (Opens a new email to anna@example.com.), "Search the web", "Pin to clipboard", in that order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an e-mail address also offers Write email
Given the text "anna@example.com" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Write email", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “anna@example.com” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “anna@example.com” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “anna@example.com” into “Text”">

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

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="an e-mail address also offers Write email: the final screen">
