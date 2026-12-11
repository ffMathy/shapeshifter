# NotificationCard · a copy on Linux

✅ **Holds.** 1.3 s after the copy, a dark pill (#2E2E33-like) with one line of white text, "Copied · 1 item in your history", appeared. It is centred horizontally (x≈394–630 on a 1024-wide screen) and its bottom edge sits about 8 px above the top of the xfce panel, the usable screen's bottom. Corners are square, which the spec's 'Linux, no compositor' look allows on the test desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy on Linux
When something new is copied
Then a dark, rounded pill with one line of white text appears at the bottom centre, 8 points above the usable screen's bottom edge
```

**Test data**

- typed “Hello from the notification test” into “Text”
- copied the text "Hello from the notification test" with the Copy text tool

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello from the notification test” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello from the notification test” into “Text”">

3. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Run tool”">

4. 👁 watched, 0.9 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.9 s after click “Run tool”">

5. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.3 s after click “Run tool”">

6. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.6 s after click “Run tool”">

7. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after click “Run tool”">

8. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.5 s after click “Run tool”">

9. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.9 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copy on Linux: the final screen">
