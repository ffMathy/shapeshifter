# NotificationCard · a tip on Linux

✅ **Holds.** After copying "a", then "b", then "a" again, the Shapeshifter notification window at the bottom centre shows the dark pill grown to a bold title, "Already in your history". Under it is the sentence "No need to copy it again: hold Ctrl+V to pick it from your history.", wrapped onto two lines. The card is about 333 points wide (x 345–678), so it is within 420. Its corners are square, as the spec expects on the test desktop with no compositor.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on Linux
Given no tip was shown in the last five minutes
And "a", then "b" were copied
When "a" is copied again, which shows the "Already in your history" tip (CoachingTips)
Then the same pill grows to a bold title over a wrapped sentence, at most 420 points wide
```

**Test data**

- typed “a” into “Text”
- typed “b” into “Text”
- clipboard copies in order: "a", "b", then "a" again, with no tip shown before

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “a” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “a” into “Text”">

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

8. 👁 watched, type “b” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, type “b” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.6 s after click “Run tool”">

11. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Run tool”">

12. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Run tool”">

13. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after click “Run tool”">

14. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.5 s after click “Run tool”">

15. 👁 watched, type “a” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, type “a” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Run tool”">

18. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Run tool”">

19. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Run tool”">

20. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Run tool”">

21. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.6 s after click “Run tool”">

22. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a tip on Linux: the final screen">
