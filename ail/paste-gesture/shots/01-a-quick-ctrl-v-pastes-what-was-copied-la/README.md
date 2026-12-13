# PasteGesture · a quick Ctrl+V pastes what was copied last

✅ **Holds.** After pressing Ctrl, tapping V and letting go of Ctrl, the target app's text box shows "alpha" exactly once. No picker window appeared on any screen watched after the tap or after letting go of Ctrl. Only the target window is on the desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a quick Ctrl+V pastes what was copied last
Given "alpha" was copied
And a text box in another app has the focus
When the user presses Ctrl, taps V and lets go of Ctrl
Then "alpha" is pasted, once
And the picker never appears
```

**Test data**

- typed “alpha” into “Text”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- "alpha" copied to the clipboard with the Copy text desktop tool

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “alpha” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “alpha” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.3 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.3 s after click “Tap”">

9. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Tap”">

10. 👁 watched, 0.9 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.9 s after click “Tap”">

11. 👁 watched, 1.3 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.3 s after click “Tap”">

12. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Tap”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Let go”">

16. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Let go”">

17. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="a quick Ctrl+V pastes what was copied last: the final screen">
