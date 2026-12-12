# HistoryRow · an image

✅ **Holds.** The history row's tile is a thumbnail of the copied image itself (the same red-to-blue gradient as the preview), and the row says "Image · 320 × 200". A window was named here, so the second line correctly shows "Shapeshifter E2E Target". The tools have no 'copy a picture with no window active' option, so the no-window case was not shown.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an image
Given a 320 × 200 image was copied
Then its tile is the image itself and its row says "Image · 320 × 200", with no second line when no window was named
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “320” into “Width in pixels (empty: 4)”
- typed “200” into “Height in pixels (empty: 3)”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a 320 × 200 red-to-blue gradient picture copied with the desktop tool 'Copy a picture', with the window 'Shapeshifter E2E Target' active

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: type “320” into “Width in pixels (empty: 4)”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “320” into “Width in pixels (empty: 4)”">

4. after: type “200” into “Height in pixels (empty: 3)”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “200” into “Height in pixels (empty: 3)”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an image: the final screen">
