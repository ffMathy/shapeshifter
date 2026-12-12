# HistoryRow · a colour code

✅ **Holds.** With Ctrl+V held, the picker shows the history row for the copied colour code. Its tile at the start is filled with the blue #2c5497, and its title says "#2c5497". Its second line reads "Shapeshifter E2E Target", with "Just now" at the end.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a colour code
Given "#2c5497" was copied
Then its tile is filled with that blue and the row says "#2c5497"
```

**Test data**

- typed “#2c5497” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "#2c5497" copied in the window "Shapeshifter E2E Target" with the Copy text tool

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “#2c5497” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “#2c5497” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Hold down”">

10. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a colour code: the final screen">
