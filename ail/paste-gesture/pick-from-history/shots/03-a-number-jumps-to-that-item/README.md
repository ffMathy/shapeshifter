# PickFromHistory · a number jumps to that item

✅ **Holds.** Ctrl+V was held, 3 was tapped, then V and Ctrl were let go. The text editor's text box now reads just "first", the third item from the top, with no "3" typed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a number jumps to that item
Given "first", "second" and "third" were copied, in that order
When the user holds Ctrl and V, taps 3 and lets go of V and Ctrl
Then "first" is pasted, and no "3" is typed
```

**Test data**

- typed “first” into “Text”
- typed “second” into “Text”
- typed “third” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “3” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "first", then "second", then "third" with the Copy text tool

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “first” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “first” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “second” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “second” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “third” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “third” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Click the text editor's text box” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: type “3” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “3” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “v” into “Keys to hold, such as ctrl+v”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="a number jumps to that item: the final screen">
