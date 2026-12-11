# WhatSearchFinds · a search that finds nothing says so

✅ **Holds.** Searching "walnut pecan" made the picker show "No matches" and "Nothing you copied contains “walnut pecan”." After Enter was tapped (status "Tapped Return"), over 1.5 s the picker stayed open with "walnut pecan" in its search box and both messages still shown. Its search box still shows the text caret. Nothing was pasted: the target text field stayed empty.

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
- typed “walnut pecan” into “Search everything you copied”
- typed “walnut pecan” into “Text field of Shapeshifter”
- typed “enter” into “Keys to hold, such as ctrl+v”
- "walnut" copied with the desktop Copy text tool

**Steps** (23)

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

7. 👁 watched, 0.7 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.7 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “space” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “s” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “walnut pecan” into “Search everything you copied”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “walnut pecan” into “Search everything you copied”">

19. after: type “walnut pecan” into “Text field of Shapeshifter”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “walnut pecan” into “Text field of Shapeshifter”">

20. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “enter” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Tap”">

22. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Tap”">

23. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a search that finds nothing says so: the final screen">
