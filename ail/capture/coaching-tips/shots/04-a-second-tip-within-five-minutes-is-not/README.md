# CoachingTips · a second tip within five minutes is not shown

✅ **Holds.** A tip ("Already in your history") had just been shown for copying "a" again. Then "b", which is in the history but not on the clipboard, was copied again. Over the 8 seconds watched after that copy, no new tip and no "Copied" notification appeared: only the target window and the desktop tools show. The tool status reads "Run 4, Copy text: done (OK)", so the copy went through.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a second tip within five minutes is not shown
Given a tip was shown less than five minutes ago
When the user copies something from the history again
Then neither a tip nor the "Copied" notification appears
```

**Test data**

- typed “a” into “Text”
- typed “b” into “Text”
- copied "a", then "b", then "a" again (showing the tip), then "b" again within a minute of that tip

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “a” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “a” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “b” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “b” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “a” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a” into “Text”">

7. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, type “b” into “Text”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, type “b” into “Text”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Run tool”">

12. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after click “Run tool”">

13. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3.1 s after click “Run tool”">

14. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4 s after click “Run tool”">

15. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 5.1 s after click “Run tool”">

16. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 6.1 s after click “Run tool”">

17. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 7 s after click “Run tool”">

18. 👁 watched, 8.1 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 8.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a second tip within five minutes is not shown: the final screen">
