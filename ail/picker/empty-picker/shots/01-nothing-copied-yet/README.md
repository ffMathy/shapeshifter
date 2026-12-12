# EmptyPicker · nothing copied yet

✅ **Holds.** After a fresh start with nothing copied, holding Ctrl+V shows the Shapeshifter picker. It says "Nothing copied yet", then "Copy as usual, and Shapeshifter keeps everything you copy.", then the exact sentence from "To paste something you copied earlier, hold Ctrl+V until the history appears..." through "...then Enter to paste." The footer lists the full key hints: Ctrl Release to paste, Space Keep open, V ↑↓ Move, 1–9 Jump, ←→ Actions, S Search, Del Remove, Esc Cancel. A picker with items was not opened in this run to compare the footer against.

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
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- chose “Click the text editor's text box” in “Tool to run”
- Shapeshifter restarted fresh with no look, theme or language change, and nothing copied before holding Ctrl+V in the text editor

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

3. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Hold down”">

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

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 2 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 2 s">

14. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Click the text editor's text box” in “Tool to run”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Hold down”">

17. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Hold down”">

18. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Hold down”">

19. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Hold down”">

20. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.5 s after click “Hold down”">

21. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="nothing copied yet: the final screen">
