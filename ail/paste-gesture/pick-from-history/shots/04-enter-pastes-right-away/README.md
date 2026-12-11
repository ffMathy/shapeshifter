# PickFromHistory · Enter pastes right away

❌ **Does not hold.** After holding Ctrl+V, tapping Down and then Enter, the picker closed. Ctrl was still held (the tools show "Held: ctrl+v"). For the 3 s I watched, the target text box stayed empty with only the cursor blinking, and its tree entry has no text. The spec says "early" is pasted at once while Ctrl is still held, and nothing was pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter pastes right away
Given "early" and then "late" were copied
When the user holds Ctrl+V until the picker appears, taps Down and taps Enter
Then the picker closes and "early" is pasted while Ctrl is still held
And letting go of Ctrl pastes nothing more
```

**Test data**

- typed “early” into “Text”
- typed “late” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied "early" and then "late" with the Copy text tool

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “early” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “early” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “late” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “late” into “Text”">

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

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Hold down”">

12. 👁 watched, type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, type “down” into “Keys to hold, such as ctrl+v”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “enter” into “Keys to hold, such as ctrl+v”">

16. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Tap”">

17. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Tap”">

18. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Tap”">

19. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Tap”">

20. 👁 watched, 2.6 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.6 s after click “Tap”">

21. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Enter pastes right away: the final screen">
