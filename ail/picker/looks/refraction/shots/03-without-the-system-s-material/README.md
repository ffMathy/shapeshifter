# Refraction · without the system's material

✅ **Holds.** With the macos look started on this XFCE desktop, which has no compositor, holding Ctrl+V opened the Refraction picker. It shows the accent capsule row with a chevron, the action cards and the "Default" pill. Its sheet has square corners, no shadow and no room around it, and fills its whole window. The fill is an opaque pale grey that matches #F5F5F8 by eye, and the black desktop does not show through. I could not measure the exact colour value from the screenshot.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: without the system's material
Given a desktop without a compositor
Then the sheet is square and opaque, #F5F5F8, filling its window
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “macos” into “Look: linux, windows or macos (empty: l…”
- chose “Copy text” in “Tool to run”
- typed “hello refraction” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- restarted Shapeshifter with the macos look
- copied the text "hello refraction" from the Shapeshifter E2E Target window

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “macos” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “macos” into “Look: linux, windows or macos (empty: l…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 2 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 2 s">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “hello refraction” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “hello refraction” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Hold down”">

13. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="without the system's material: the final screen">
