# Capture · pasting from the history adds nothing to it

✅ **Holds.** After picking "picked" and letting go of Ctrl+V, the editor shows "picked" and no notification appeared. The reopened history says "2 items" and starts "picked", "last", so nothing was added by the paste.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pasting from the history adds nothing to it
Given "picked" and then "last" were copied
When the user picks "picked" from the history and pastes it
Then no notification appears
And the history starts "picked", "last"
```

**Test data**

- typed “picked” into “Text”
- typed “last” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied "picked" and then "last" with the desktop tool "Copy text"

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “picked” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “picked” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “last” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “last” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Hold down”">

10. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Hold down”">

11. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. 👁 watched, 0.6 s after click “picked”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “picked”">

14. 👁 watched, 1 s after click “picked”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “picked”">

15. 👁 watched, 1.5 s after click “picked”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “picked”">

16. 👁 watched, click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, click “Let go”">

17. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Let go”">

18. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Let go”">

19. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Let go”">

20. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Let go”">

21. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after click “Let go”">

22. 👁 watched, click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, click “Hold down”">

23. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Hold down”">

24. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after click “Hold down”">

25. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Hold down”">

26. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “picked”

<img src="final.png" width="512" alt="pasting from the history adds nothing to it: the final screen">
