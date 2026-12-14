# CopyNotification · with Copy notifications off, a copy shows nothing

✅ **Holds.** With "Copy notifications" turned off, copying "quiet copy 1" brought no toast in the screens watched after it. Turned back on (the toggle shows pressed), copying "loud copy 2" showed "Copied · 2 items in your history" at the bottom of the screen from 0.8 s to 1.7 s, and it was gone by 2.1 s.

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

- typed “quiet copy 1” into “Text”
- typed “loud copy 2” into “Text”
- copied "quiet copy 1" with Copy notifications off, then "loud copy 2" with it back on

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Copy notifications”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Copy notifications”">

4. after: wait 1 s<br>
   <img src="step-04.png" width="512" alt="step 4: after: wait 1 s">

5. after: click “Copy notifications”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Copy notifications”">

6. after: type “quiet copy 1” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “quiet copy 1” into “Text”">

7. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Run tool”">

8. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Run tool”">

9. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Run tool”">

10. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Run tool”">

11. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.6 s after click “Run tool”">

12. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: click “Copy notifications”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Copy notifications”">

15. after: type “loud copy 2” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “loud copy 2” into “Text”">

16. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Run tool”">

17. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.8 s after click “Run tool”">

18. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.3 s after click “Run tool”">

19. 👁 watched, 1.7 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.7 s after click “Run tool”">

20. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Run tool”">

21. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="with Copy notifications off, a copy shows nothing: the final screen">
