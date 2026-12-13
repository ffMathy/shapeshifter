# CoachingTips · a second tip within five minutes is not shown

✅ **Holds.** A tip had just been shown when I copied "a" again (after "a", then "b"). Well within five minutes, I copied "b" again, which is in the history but not on the clipboard. The tool reported "Run 4, Copy text: done (OK)". On none of the six screens over the next 3 seconds, nor on the screen now, does a tip ("Already in your history") or the "Copied" notification appear. The desktop shows only the text editor window and the tools bar.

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
- copied "a", then "b", then "a" again, which showed a tip
- then copied "b" again within about a minute of that tip

**Steps** (21)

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

7. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Run tool”">

8. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Run tool”">

9. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Run tool”">

10. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Run tool”">

11. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after click “Run tool”">

12. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 6 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 6 s">

15. after: type “b” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “b” into “Text”">

16. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Run tool”">

17. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Run tool”">

18. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Run tool”">

19. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Run tool”">

20. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.5 s after click “Run tool”">

21. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a second tip within five minutes is not shown: the final screen">
