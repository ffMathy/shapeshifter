# WhatSearchFinds · a search that finds nothing says so

✅ **Holds.** With "walnut" copied, searching "walnut pecan" made the picker show "No matches" and "Nothing you copied contains “walnut pecan”." After tapping Enter, the picker stayed open on top with "walnut pecan" in its search box and the same message. The search box's caret shows after Enter (watched screen 1). Nothing was pasted: the E2E Target text box stayed empty. Caveat: the target's text box also shows a blinking caret, alternating with the search box's, so the screens don't settle which window has the keyboard focus.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search that finds nothing says so
Given "walnut" was copied
When the user searches for "walnut pecan"
Then the picker shows "No matches" and "Nothing you copied contains “walnut pecan”."
When the user taps Enter
Then nothing happens: the picker stays open and keeps the focus
```

**Test data**

- typed “walnut” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “walnut pecan” into “Text field of Shapeshifter”
- typed “w” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied the text "walnut" with the Copy text tool

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “walnut” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “walnut” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Text field of Avalonia Application”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “space” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “s” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “walnut pecan” into “Text field of Shapeshifter”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “walnut pecan” into “Text field of Shapeshifter”">

17. after: click “Search everything you copied”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Search everything you copied”">

18. after: type “walnut pecan” into “Text field of Shapeshifter”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “walnut pecan” into “Text field of Shapeshifter”">

19. after: type “w” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “w” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

22. after: click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Let go”">

23. after: type “walnut pecan” into “Text field of Shapeshifter”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “walnut pecan” into “Text field of Shapeshifter”">

24. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “enter” into “Keys to hold, such as ctrl+v”">

25. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Tap”">

26. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after click “Tap”">

27. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a search that finds nothing says so: the final screen">
