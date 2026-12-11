# PasteGesture · letting go of Ctrl a moment before V still pastes

✅ **Holds.** After pressing Ctrl and V, then letting go of Ctrl before V, the target text box shows "rolling" exactly once and no "v" was typed. The desktop tools report no keys held. Caveat: my hold ran longer than the 300 ms show delay, so the picker showed briefly before Ctrl came up. The paste still landed once with no stray "v".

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
- "rolling" copied to the clipboard with the Copy text tool

**Steps** (7)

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

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="letting go of Ctrl a moment before V still pastes: the final screen">
