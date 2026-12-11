# PasteGesture · a quick Ctrl+V pastes what was copied last

✅ **Holds.** After copying "alpha", focusing the target app's text box, holding Ctrl, tapping V and letting go of Ctrl, the text box shows exactly "alpha" (pasted once, not twice). The desktop shows only the "Shapeshifter E2E Target" window and the panel. No picker window appeared in any of the screens watched after letting go, nor on the current one.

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
- "alpha" copied to the clipboard with the Copy text tool

**Steps** (12)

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

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Let go”">

11. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Let go”">

12. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="a quick Ctrl+V pastes what was copied last: the final screen">
