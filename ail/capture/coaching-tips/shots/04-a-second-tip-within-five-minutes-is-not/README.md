# CoachingTips · a second tip within five minutes is not shown

✅ **Holds.** A tip was shown less than five minutes earlier, when "alpha one" was copied again (run 3). I then copied "beta two" again, which is also already in the history. The tool reports "Run 4, Copy text: done (OK)". On all eight screens watched over the next 4 seconds, and on the screen now, there is no tip and no "Copied" notification: only the target window with its text cursor blinking.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a second tip within five minutes is not shown
Given a tip was shown less than five minutes ago
When the user copies something from the history again
Then neither a tip nor the "Copied" notification appears
```

**Test data**

- typed “alpha one” into “Text”
- typed “beta two” into “Text”
- copied "alpha one", then "beta two", then "alpha one" again (this showed the first tip), then "beta two" again within five minutes

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “alpha one” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “alpha one” into “Text”">

3. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Run tool”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “beta two” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “beta two” into “Text”">

9. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Run tool”">

10. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Run tool”">

11. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Run tool”">

12. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “alpha one” into “Text”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “alpha one” into “Text”">

15. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Run tool”">

16. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Run tool”">

17. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Run tool”">

18. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Run tool”">

19. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after click “Run tool”">

20. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “Run tool”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: type “beta two” into “Text”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “beta two” into “Text”">

23. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Run tool”">

24. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after click “Run tool”">

25. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Run tool”">

26. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Run tool”">

27. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.5 s after click “Run tool”">

28. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after click “Run tool”">

29. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 3.5 s after click “Run tool”">

30. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 4 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a second tip within five minutes is not shown: the final screen">
