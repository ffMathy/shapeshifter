# NotificationCard · a copy on Linux

✅ **Holds.** On watched screen 3, after the copy, a dark pill appeared reading "Copied · 1 item in your history" in one line of white text. It spans about x 418–606, so it is centred on the 1024-wide screen (centre 512). Its bottom edge is at about y 606, roughly 8 points above the top of the xfce panel at y 614, which is the bottom of the usable screen. Its corners are square because this test desktop has no compositor; the spec's look says that is expected there ("the pill fills its window, with square corners and no shadow"). The pill had gone again by the final screen.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy on Linux
When something new is copied
Then a dark, rounded pill with one line of white text appears at the bottom centre, 8 points above the usable screen's bottom edge
```

**Test data**

- typed “Hello pill test 4711” into “Text”

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello pill test 4711” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello pill test 4711” into “Text”">

3. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.6 s after click “Run tool”">

4. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.1 s after click “Run tool”">

5. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.6 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.6 s after click “Run tool”">

8. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after click “Run tool”">

9. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.6 s after click “Run tool”">

10. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copy on Linux: the final screen">
