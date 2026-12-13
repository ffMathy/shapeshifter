# NotificationCard · a copy on Linux

✅ **Holds.** Right after the new copy a dark pill with one line of white text, "Copied · 1 item in your history", appeared. It is centred horizontally (about x 418–606 on a 1024-wide screen) and its bottom is about 8 points above the top of the bottom panel (y≈606 vs 614). It has no icon, app name or preview. Its corners are square, which the spec's no-compositor look allows on the test desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy on Linux
When something new is copied
Then a dark, rounded pill with one line of white text appears at the bottom centre, 8 points above the usable screen's bottom edge
```

**Test data**

- typed “Fresh clip for the notification test 7f…” into “Text”
- a new clipboard text "Fresh clip for the notification test 7f3a", copied with the desktop's Copy text tool

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Fresh clip for the notification test 7f…” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Fresh clip for the notification test 7f…” into “Text”">

3. 👁 watched, 0.4 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.4 s after click “Run tool”">

4. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.8 s after click “Run tool”">

5. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.3 s after click “Run tool”">

6. 👁 watched, 1.7 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.7 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.4 s after click “Run tool”">

9. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.9 s after click “Run tool”">

10. 👁 watched, 3.3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.3 s after click “Run tool”">

11. 👁 watched, 3.7 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.7 s after click “Run tool”">

12. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 4.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copy on Linux: the final screen">
