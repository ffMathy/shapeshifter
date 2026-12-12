# Capture · pasting from the history adds nothing to it

✅ **Holds.** After picking "picked" and letting go of Ctrl+V, the target window's text field shows "picked". No notification appeared in the screens watched after the paste. Reopening the history shows exactly 2 items: "picked" first, then "last". The paste added nothing to the history.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pasting from the history adds nothing to it
Given "picked" and then "last" were copied
When the user picks "picked" from the history and pastes it
Then no notification appears
And the history starts "picked", "last"
```

**Test data**

- typed “picked” into “Text”
- typed “last” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied "picked" and then "last" with the Copy text tool into the Shapeshifter E2E Target app

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “picked” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “picked” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “last” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “last” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. after: click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Hold down”">

8. after: click “picked”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “picked”">

9. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Let go”">

10. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Let go”">

11. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Let go”">

12. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Let go”">

13. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.5 s after click “Let go”">

14. 👁 watched, click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, click “Hold down”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="pasting from the history adds nothing to it: the final screen">
