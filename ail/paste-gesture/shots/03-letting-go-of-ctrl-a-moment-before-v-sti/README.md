# PasteGesture · letting go of Ctrl a moment before V still pastes

✅ **Holds.** After emptying the editor and playing ctrl down, v down, wait 60, ctrl up, wait 30, v up (Ctrl let go before V), the text box shows "rolling" exactly once and no stray "v" was typed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: letting go of Ctrl a moment before V still pastes
Given "rolling" was copied
When the user presses Ctrl and V, then lets go of Ctrl before V
Then "rolling" is pasted, once, and no stray "v" is typed
```

**Test data**

- typed “rolling” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- chose “Empty the text editor” in “Tool to run”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 60, ctrl up, wa…” into “Steps, such as: ctrl down, v down, wait…”
- "rolling" copied to the clipboard with the Copy text tool

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “rolling” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “rolling” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. after: click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Let go”">

10. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Empty the text editor” in “Tool to run”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Text field of Avalonia Application”">

13. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Play a timed key sequence” in “Tool to run”">

14. after: type “ctrl down, v down, wait 60, ctrl up, wa…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl down, v down, wait 60, ctrl up, wa…” into “Steps, such as: ctrl down, v down, wait…”">

15. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Run tool”">

16. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Run tool”">

17. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="letting go of Ctrl a moment before V still pastes: the final screen">
