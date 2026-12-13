# HistoryRow · an image

✅ **Holds.** In the open picker the image row's tile is a thumbnail of the copied picture (the red-to-blue gradient also shown in the preview), and the row says "Image · 320 × 200". The copy came from the named window "Shapeshifter E2E Target", so the row has a second line naming that window, as the spec says when a window is known. The 'no second line' case applies only when no window was named. The desktop tools offer no way to copy a picture with no window active, so that case was not tried.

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
- a 320 × 200 picture copied with the desktop tool "Copy a picture" while the window "Shapeshifter E2E Target" was active

**Steps** (12)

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

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Hold down”">

11. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after click “Hold down”">

12. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an image: the final screen">
