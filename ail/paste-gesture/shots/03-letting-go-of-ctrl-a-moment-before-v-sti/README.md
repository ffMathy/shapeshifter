# PasteGesture · letting go of Ctrl a moment before V still pastes

✅ **Holds.** After playing ctrl down, wait 30, v down, wait 60, ctrl up, wait 40, v up (Ctrl let go before V) into the emptied editor, the text box shows exactly "rolling": pasted once, with no stray "v". It stayed so on every watched screen and now.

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
- chose “Empty the text editor” in “Tool to run”
- chose “Click the text editor's text box” in “Tool to run”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, wait 30, v down, wait 60, ct…” into “Steps, such as: ctrl down, v down, wait…”
- copied "rolling" with the Copy text tool, then emptied the text editor

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “rolling” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “rolling” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Empty the text editor” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click the text editor's text box” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Play a timed key sequence” in “Tool to run”">

9. after: type “ctrl down, wait 30, v down, wait 60, ct…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl down, wait 30, v down, wait 60, ct…” into “Steps, such as: ctrl down, v down, wait…”">

10. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Run tool”">

11. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Run tool”">

12. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Run tool”">

13. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="letting go of Ctrl a moment before V still pastes: the final screen">
