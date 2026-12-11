# Capture · copying something again moves it to the top instead of adding it twice

✅ **Holds.** With Ctrl+V held, the History panel shows 3 items in this order: "again" (Just now), "between" (Just now), "before" (1 min ago). "again" is listed once, at the top.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copying something again moves it to the top instead of adding it twice
Given "before", "again", "between" and "again" were copied, in that order
Then the history starts "again", "between", "before"
And "again" is in it only once
```

**Test data**

- typed “before” into “Text”
- typed “again” into “Text”
- typed “between” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied the texts "before", "again", "between" and "again" in that order with the desktop's Copy text tool

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “before” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “before” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “again” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “again” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “between” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “between” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “again” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “again” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="copying something again moves it to the top instead of adding it twice: the final screen">
