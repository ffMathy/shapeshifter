# KeepHistoryOpen · Space keeps the history open, and Enter pastes

✅ **Holds.** After letting go of V and then Ctrl, the picker stayed open. After tapping Down, Down, 2 and Enter without Ctrl, the picker closed. The app's text box holds exactly "elm", pasted once, with the cursor still on the first line. No space, digit or new line reached the text box: its accessible value is "elm".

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “2” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- three clipboard copies made with the Copy text tool, in order: "oak", "elm", "ash"

**Steps** (26)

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

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “space” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “v” into “Keys to hold, such as ctrl+v”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “down” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: type “2” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “2” into “Keys to hold, such as ctrl+v”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “enter” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.6 s after click “Tap”">

24. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after click “Tap”">

25. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.6 s after click “Tap”">

26. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Space keeps the history open, and Enter pastes: the final screen">
