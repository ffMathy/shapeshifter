# OfferedActions · plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin

✅ **Holds.** After holding Ctrl+V until the picker appeared and tapping Right, the Actions list for the copied text "hello world" reads, top to bottom: "Paste", "Paste as file", "Upload and paste link", "Search the web", "Pin to clipboard", which is the order the scenario asks for.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin
Given a plain text was copied
When the user holds Ctrl+V until the picker appears and taps Right
Then the actions are "Paste", "Paste as file", "Upload and paste link", "Search the web", "Pin to clipboard", in that order
```

**Test data**

- typed “hello world” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- copied the plain text "hello world" with the Copy text tool

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “hello world” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “hello world” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.6 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Hold down”">

9. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Hold down”">

10. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Hold down”">

11. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin: the final screen">
