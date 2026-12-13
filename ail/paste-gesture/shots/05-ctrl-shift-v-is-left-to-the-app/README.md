# PasteGesture · Ctrl+Shift+V is left to the app

✅ **Holds.** Ctrl+Shift+V was held for more than 1.2 s, beyond the 300 ms default show delay. On all five screens watched during the hold, and on the two after "Let go", only the "Shapeshifter E2E Target" window and the desktop tools show. No Shapeshifter picker or "Release to paste" footer ever appeared.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Shift+V is left to the app
When the user holds Ctrl and Shift and holds V for longer than the show delay
Then the picker never appears
```

**Test data**

- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Text field of Avalonia Application”">

3. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

4. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.3 s after click “Hold down”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.9 s after click “Hold down”">

7. 👁 watched, 1.2 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.2 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Let go”">

11. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Ctrl+Shift+V is left to the app: the final screen">
