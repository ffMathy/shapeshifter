# OfferedActions · an image offers Paste, Paste as file, Upload and paste link, and Pin

✅ **Holds.** With the copied image ("Image · 4 × 3") selected and Right tapped while Ctrl+V was held, the Actions list shows exactly "Paste", "Paste as file", "Upload and paste link", "Pin to clipboard", in that order. No other actions are shown.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an image offers Paste, Paste as file, Upload and paste link, and Pin
Given an image was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Pin to clipboard"
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a 4 × 3 picture copied with the desktop tool "Copy a picture", shown in History as "Image · 4 × 3"

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Copy a picture” in “Tool to run”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: click<br>
   <img src="step-03.png" width="320" alt="step 3: before: click">

4. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. before: click “Hold down”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Hold down”">

6. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 0.6 s after click “Hold down”">

7. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.1 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2.1 s after click “Hold down”">

10. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 2.6 s after click “Hold down”">

11. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

12. before: click “Tap”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Tap”">

**The screen it ended on**

<img src="final.png" width="480" alt="an image offers Paste, Paste as file, Upload and paste link, and Pin: the final screen">
