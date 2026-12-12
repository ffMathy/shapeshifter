# HistoryRow · a text copied in another app

✅ **Holds.** With Ctrl+V held the picker appeared. Its history row shows a page icon in the tile and "focus 7svfio". Below that is the window's icon with "Shapeshifter E2E Target", and "Just now" is at the end.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text copied in another app
Given "focus 7svfio" was copied in the window "Shapeshifter E2E Target"
When the user holds Ctrl+V until the picker appears
Then its row shows a page icon, "focus 7svfio" and, below it, that window's icon and "Shapeshifter E2E Target", and "Just now" at the end
```

**Test data**

- typed “focus 7svfio” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "focus 7svfio" copied in the window "Shapeshifter E2E Target" with the Copy text tool

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “focus 7svfio” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “focus 7svfio” into “Text”">

3. after: click “Text field of Avalonia Application”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Text field of Avalonia Application”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Hold down”">

10. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Hold down”">

11. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a text copied in another app: the final screen">
