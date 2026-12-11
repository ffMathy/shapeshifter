# CoachingTips · copying the same thing twice in a row shows no tip

✅ **Holds.** After "double" was copied once, the second copy of "double" (status "Run 2, Copy text: done (OK)") showed neither a tip nor a "Copied" notification in any of the 8 screens watched over 4 seconds; the desktop showed only the target window and the tools bar.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copying the same thing twice in a row shows no tip
Given "double" was just copied
When "double" is copied again
Then neither a tip nor the "Copied" notification appears
```

**Test data**

- typed “double” into “Text”

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “double” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “double” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.5 s after click “Run tool”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.5 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.5 s after click “Run tool”">

9. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after click “Run tool”">

10. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.5 s after click “Run tool”">

11. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 4 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copying the same thing twice in a row shows no tip: the final screen">
