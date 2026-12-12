# TextActions · a text with %-codes also offers Paste URL-decoded

✅ **Holds.** After copying "a%20b" and holding Ctrl+V, Shapeshifter's history shows the item "a%20b". Its Actions list is "Paste", "Paste as file", "Upload and paste link", "Paste URL-decoded", "Search the web", "Pin to clipboard", matching the scenario in content and order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text with %-codes also offers Paste URL-decoded
Given the text "a%20b" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste URL-decoded", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “a%20b” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “a%20b” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “a%20b” into “Text”">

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

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a text with %-codes also offers Paste URL-decoded: the final screen">
