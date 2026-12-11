# NotificationCard · a copy on Linux

✅ **Holds.** 1.6 s after the copy, a dark pill with one line of white text, "Copied · 1 item in your history", appeared. It spans about x 418–606, so it is centred on the 1024-wide screen. Its bottom edge is at about y 606, 8 points above the top of the xfce4-panel at y 614, which is the bottom of the usable screen. Its corners are square, but the spec's "Linux, no compositor" look says that is expected on the test desktop. The pill was gone again by about 3 s.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy on Linux
When something new is copied
Then a dark, rounded pill with one line of white text appears at the bottom centre, 8 points above the usable screen's bottom edge
```

**Test data**

- typed “Hello from the copy test” into “Text”
- copied the text "Hello from the copy test" with the Copy text tool

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello from the copy test” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello from the copy test” into “Text”">

3. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Run tool”">

4. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.1 s after click “Run tool”">

5. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.6 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.6 s after click “Run tool”">

8. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copy on Linux: the final screen">
