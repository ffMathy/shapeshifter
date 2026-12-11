# PasteGesture · holding Ctrl+V shows the history

✅ **Holds.** While Ctrl+V was held, the Shapeshifter picker appeared with "newest" chosen (highlighted at the top of History). After letting go of V and then Ctrl, the picker closed and the editor's text box shows "newest" exactly once.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: holding Ctrl+V shows the history
Given "first" and then "newest" were copied
When the user holds Ctrl and holds V for the show delay
Then the picker appears with "newest" chosen
When the user lets go of V and then of Ctrl
Then the picker closes and "newest" is pasted, once
```

**Test data**

- typed “first” into “Text”
- typed “newest” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "first" and then "newest" to the clipboard with the Copy text tool
- focused the Shapeshifter E2E Target text editor before the gesture

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “first” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “first” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “newest” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “newest” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click the text editor's text box” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.6 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “v” into “Keys to hold, such as ctrl+v”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Let go”">

18. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Let go”">

19. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="holding Ctrl+V shows the history: the final screen">
