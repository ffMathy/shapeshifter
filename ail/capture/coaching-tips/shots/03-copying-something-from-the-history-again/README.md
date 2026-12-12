# CoachingTips · copying something from the history again shows a tip

✅ **Holds.** After copying "a", then "b", then "a" again, a tip appeared in the notification's place with the title "Already in your history" and the text "No need to copy it again: hold Ctrl+V to pick it from your history." No "Copied" notification showed. The tip was on screen from 1 s through 7 s after the copy and was gone at 8 s, so it stayed about seven seconds. These were the first copies of this session (runs 1–3), so no tip had been shown before.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copying something from the history again shows a tip
Given no tip was shown in the last five minutes
And "a", then "b" were copied
When "a" is copied again
Then a tip appears in the notification's place: "Already in your history", "No need to copy it again: hold Ctrl+V to pick it from your history."
And it stays for about seven seconds
```

**Test data**

- typed “a” into “Text”
- typed “b” into “Text”
- copied "a", then "b", then "a" again with the desktop's Copy text tool

**Steps** (15)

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

7. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after click “Run tool”">

10. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4 s after click “Run tool”">

11. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 5 s after click “Run tool”">

12. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 6 s after click “Run tool”">

13. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 7 s after click “Run tool”">

14. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 8 s after click “Run tool”">

15. 👁 watched, 9 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 9 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copying something from the history again shows a tip: the final screen">
