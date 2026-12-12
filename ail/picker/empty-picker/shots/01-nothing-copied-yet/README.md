# EmptyPicker · nothing copied yet

✅ **Holds.** While Ctrl+V was held the Shapeshifter picker appeared. It shows the bold title "Nothing copied yet". Below it is "Copy as usual, and Shapeshifter keeps everything you copy." Then comes "To paste something you copied earlier, hold Ctrl+V until the history appears. Keep holding Ctrl, press V or the arrow keys to choose, and release Ctrl to paste. Press Space to keep the history open without holding the key, then Enter to paste." There is no list, preview or actions. The footer shows the full set of picker key hints: Ctrl Release to paste, Space Keep open, V ↑↓ Move, 1–9 Jump, ←→ Actions, S Search, Del Remove, Esc Cancel.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: nothing copied yet
Given Shapeshifter has just started and nothing was copied
When the user holds Ctrl+V until the picker appears
Then the picker shows "Nothing copied yet" and below it "Copy as usual, and Shapeshifter keeps everything you copy."
And then "To paste something you copied earlier, hold Ctrl+V until the history appears. Keep holding Ctrl, press V or the arrow keys to choose, and release Ctrl to paste. Press Space to keep the history open without holding the key, then Enter to paste."
And the footer shows the keys as for a picker with items
```

**Test data**

- typed “ctrl+v” into “Keys to hold, such as ctrl+v”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

3. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.6 s after click “Hold down”">

4. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Hold down”">

5. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Hold down”">

6. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Hold down”">

7. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.5 s after click “Hold down”">

8. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="nothing copied yet: the final screen">
