# CopyNotification · with Copy notifications off, a copy shows nothing

✅ **Holds.** With "Copy notifications" off, copying "first quiet copy 7316" showed no notification in the 3 s watched. After turning it back on, copying the new "second loud copy 8421" showed the notification "Copied · 2 items in your history" at the bottom centre (watched screens 1–3).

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

- typed “first quiet copy 7316” into “Text”
- typed “second loud copy 8421” into “Text”
- copied "first quiet copy 7316" with Copy notifications off
- copied "second loud copy 8421" after turning Copy notifications back on

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Copy notifications”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Copy notifications”">

4. after: type “first quiet copy 7316” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “first quiet copy 7316” into “Text”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Run tool”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Copy notifications”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Copy notifications”">

13. after: type “second loud copy 8421” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “second loud copy 8421” into “Text”">

14. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Run tool”">

15. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Run tool”">

16. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Run tool”">

17. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Run tool”">

18. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.5 s after click “Run tool”">

19. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="with Copy notifications off, a copy shows nothing: the final screen">
