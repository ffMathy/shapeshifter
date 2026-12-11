# NotificationCard · a copy on Linux

✅ **Holds.** Within about 1.6 s of copying, a dark pill reading "Copied · 1 item in your history" in one line of white text appeared. It spans x≈418–606 on the 1024-wide screen, so it is centred at 512. Its bottom edge is at y≈606, 8 points above the xfce4-panel strip at y≈614, which is where the usable screen ends. The corners are square because the test desktop has no compositor, which the spec's "Linux, no compositor" look allows.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy on Linux
When something new is copied
Then a dark, rounded pill with one line of white text appears at the bottom centre, 8 points above the usable screen's bottom edge
```

**Test data**

- typed “Hello from the notification test” into “Text”
- copied the text "Hello from the notification test" with the desktop's Copy text tool

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello from the notification test” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello from the notification test” into “Text”">

3. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Run tool”">

4. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.8 s after click “Run tool”">

5. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.2 s after click “Run tool”">

6. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.6 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.4 s after click “Run tool”">

9. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.9 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copy on Linux: the final screen">
