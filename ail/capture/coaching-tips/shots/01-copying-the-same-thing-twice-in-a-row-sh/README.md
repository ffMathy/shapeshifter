# CoachingTips · copying the same thing twice in a row shows no tip

✅ **Holds.** The status reads "Run 2, Copy text: done (OK)", so "double" was copied a second time right after the first. In all 16 screens watched over 8 seconds after that copy, the desktop shows only the editor window and the tools bar. No tip (such as "Already in your history") and no "Copied" notification appeared.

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
- "double" copied twice in a row with the desktop tool "Copy text"

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “double” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “double” into “Text”">

3. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Run tool”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.5 s after click “Run tool”">

8. 👁 watched, click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, click “Run tool”">

9. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Run tool”">

10. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Run tool”">

11. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Run tool”">

12. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Run tool”">

13. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.5 s after click “Run tool”">

14. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after click “Run tool”">

15. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3.5 s after click “Run tool”">

16. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 4 s after click “Run tool”">

17. 👁 watched, 4.5 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 4.5 s after click “Run tool”">

18. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 5 s after click “Run tool”">

19. 👁 watched, 5.5 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 5.5 s after click “Run tool”">

20. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 6 s after click “Run tool”">

21. 👁 watched, 6.5 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 6.5 s after click “Run tool”">

22. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 7 s after click “Run tool”">

23. 👁 watched, 7.5 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 7.5 s after click “Run tool”">

24. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 8 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copying the same thing twice in a row shows no tip: the final screen">
