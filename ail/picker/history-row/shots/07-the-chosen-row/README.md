# HistoryRow · the chosen row

✅ **Holds.** With the picker up and the second row ("alpha first") chosen, that row is tinted light blue and ringed in the blue accent (the history has the keyboard). Its tile is white with a blue page icon, unlike the first row's grey tile with a dark icon.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Given the picker is up with the second row chosen
Then that row is tinted with the accent colour and, while the history has the keyboard, ringed in it; its tile turns white and its icon takes the accent
```

**Test data**

- typed “alpha first” into “Text”
- typed “beta second” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied "alpha first" then "beta second" from the window "Shapeshifter E2E Target"

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “alpha first” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “alpha first” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “beta second” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “beta second” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

**The screen it ended on**, after: press ArrowDown

<img src="final.png" width="512" alt="the chosen row: the final screen">
