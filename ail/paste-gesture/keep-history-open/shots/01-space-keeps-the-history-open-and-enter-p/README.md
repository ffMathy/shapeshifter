# KeepHistoryOpen · Space keeps the history open, and Enter pastes

✅ **Holds.** Letting go of V and then Ctrl after Space left the picker open, waiting for a choice. After Down, Down, 2 and Enter without Ctrl, the picker window is gone and the text box reads exactly "elm": one copy, with no space, no digit and no new line (the caret stays at the end of that single line).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Space keeps the history open, and Enter pastes
Given "oak", "elm" and "ash" were copied, in that order
When the user holds Ctrl and V, taps Space, and lets go of V and then of Ctrl
Then the picker stays open
When the user taps Down, Down, then 2, then Enter, without Ctrl
Then the picker closes and "elm" is pasted, once
And no space, digit or new line reaches the text box
```

**Test data**

- typed “oak” into “Text”
- typed “elm” into “Text”
- typed “ash” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “2” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- clipboard history: "oak", then "elm", then "ash" copied in that order

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “oak” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “oak” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “elm” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “elm” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ash” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ash” into “Text”">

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

12. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “space” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “v” into “Keys to hold, such as ctrl+v”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “down” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “2” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “2” into “Keys to hold, such as ctrl+v”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “enter” into “Keys to hold, such as ctrl+v”">

24. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.5 s after click “Tap”">

25. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1 s after click “Tap”">

26. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Tap”">

27. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Space keeps the history open, and Enter pastes: the final screen">
