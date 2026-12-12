# CopyNotification · copying the same thing twice in a row shows it only once

✅ **Holds.** After the first copy of "twice" its notification came and went. After the second copy (status "Run 2, Copy text: done (OK)"), no "Copied · …" notification appeared at the bottom centre in any screen watched over about 2.8 s; the screen shows only the target window and the panel.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copying the same thing twice in a row shows it only once
Given "twice" was copied and its notification has gone
When "twice" is copied again
Then no notification appears
```

**Test data**

- typed “twice” into “Text”
- copied the text "twice" two times in a row with the Copy text tool

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “twice” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “twice” into “Text”">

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

9. 👁 watched, 2.8 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.8 s after click “Run tool”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Run tool”">

12. 👁 watched, 0.9 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.9 s after click “Run tool”">

13. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.2 s after click “Run tool”">

14. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Run tool”">

15. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Run tool”">

16. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.4 s after click “Run tool”">

17. 👁 watched, 2.8 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.8 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copying the same thing twice in a row shows it only once: the final screen">
