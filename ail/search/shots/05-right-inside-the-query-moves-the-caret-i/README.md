# SearchHistory · Right inside the query moves the caret instead

✅ **Holds.** After searching 'note' and tapping Left, Right and Enter, the picker closed and the target app's text field ('Text field of Avalonia Application') shows "note". It was pasted as text, so Right moved the caret and did not open the actions.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Right inside the query moves the caret instead
Given "note" was copied
When the user searches for "note", taps Left, then Right, then Enter
Then "note" is pasted as text
```

**Test data**

- typed “note” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “note” into “Text field of Shapeshifter”
- typed “left” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied the text "note" with the desktop tool 'Copy text'

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “note” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “note” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “s” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: type “note” into “Text field of Shapeshifter”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “note” into “Text field of Shapeshifter”">

12. after: type “left” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “left” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “right” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “enter” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Tap”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Tap”">

20. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Right inside the query moves the caret instead: the final screen">
