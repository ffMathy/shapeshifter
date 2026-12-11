# OfferedActions · plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin

✅ **Holds.** With Ctrl+V held and Right tapped, the picker shows the copied plain text "hello world". Its actions, top to bottom, are "Paste", "Paste as file", "Upload and paste link", "Search the web" and "Pin to clipboard": the order the scenario states.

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
- the plain text "hello world" copied to the clipboard

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “hello world” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “hello world” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Hold down”">

9. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.6 s after click “Hold down”">

10. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.1 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin: the final screen">
