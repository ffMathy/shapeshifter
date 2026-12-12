# PasteGesture · Ctrl+Shift+V is left to the app

✅ **Holds.** I held Ctrl+Shift+V (the status said "Holding ctrl+shift+v") and watched for about 1.5 s, well past the 300 ms show delay. Only the "Shapeshifter E2E Target" window was on the desktop the whole time. I watched again after letting go (status "Let go of ctrl+shift+v", "No keys held") and still saw no picker. The picker never appears.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Shift+V is left to the app
When the user holds Ctrl and Shift and holds V for longer than the show delay
Then the picker never appears
```

**Test data**

- typed “plain” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- "plain" copied to the clipboard with the Copy text tool before the gesture

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “plain” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “plain” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.3 s after click “Hold down”">

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.9 s after click “Hold down”">

9. 👁 watched, 1.2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.2 s after click “Hold down”">

10. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. 👁 watched, 0.3 s after click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.3 s after click “Let go”">

13. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “Let go”">

14. 👁 watched, 0.9 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.9 s after click “Let go”">

15. 👁 watched, 1.2 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.2 s after click “Let go”">

16. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Ctrl+Shift+V is left to the app: the final screen">
