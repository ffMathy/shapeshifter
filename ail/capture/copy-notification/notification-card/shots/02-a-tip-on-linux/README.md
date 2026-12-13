# NotificationCard · a tip on Linux

✅ **Holds.** After copying "a", then "b", then "a" again, the dark pill at the bottom centre shows the bold title "Already in your history" over the sentence "No need to copy it again: hold Ctrl+V to pick it from your history.", wrapped onto two lines. The pill is about 333 px wide (x 345 to 678), within 420.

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
- copied the texts "a", then "b", then "a" again with the desktop's Copy text tool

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

8. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after click “Run tool”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “b” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “b” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “a” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “a” into “Text”">

13. 👁 watched, 0.4 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.4 s after click “Run tool”">

14. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.8 s after click “Run tool”">

15. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.2 s after click “Run tool”">

16. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Run tool”">

17. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Run tool”">

18. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.4 s after click “Run tool”">

19. 👁 watched, 2.8 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.8 s after click “Run tool”">

20. 👁 watched, 3.2 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.2 s after click “Run tool”">

21. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3.6 s after click “Run tool”">

22. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 4 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a tip on Linux: the final screen">
