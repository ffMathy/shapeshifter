# CopyNotification · with Copy notifications off, a copy shows nothing

✅ **Holds.** With "Copy notifications" off, copying "quiet copy one" showed no notification on any of the 6 watched screens. After turning "Copy notifications" back on (now shown pressed), copying "loud copy two" brought up "Copied · 2 items in your history" at the bottom centre, from about 0.3–0.6 s. It was gone by 2.2 s. The count of 2 also shows the quiet copy was still recorded.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: with Copy notifications off, a copy shows nothing
Given "Copy notifications" is turned off in the settings
When something new is copied
Then no notification appears
When "Copy notifications" is turned back on and something new is copied
Then the notification appears again
```

**Test data**

- typed “quiet copy one” into “Text”
- typed “loud copy two” into “Text”
- copied "quiet copy one" with Copy notifications off, then "loud copy two" with it back on

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Copy notifications”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Copy notifications”">

4. after: type “quiet copy one” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “quiet copy one” into “Text”">

5. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.6 s after click “Run tool”">

10. 👁 watched, click “Copy notifications”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Copy notifications”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “loud copy two” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “loud copy two” into “Text”">

13. 👁 watched, 0.3 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.3 s after click “Run tool”">

14. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Run tool”">

15. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Run tool”">

16. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.2 s after click “Run tool”">

17. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Run tool”">

18. 👁 watched, 1.9 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.9 s after click “Run tool”">

19. 👁 watched, 2.2 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.2 s after click “Run tool”">

20. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.4 s after click “Run tool”">

21. 👁 watched, 2.7 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.7 s after click “Run tool”">

22. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="with Copy notifications off, a copy shows nothing: the final screen">
