# ChangeSettings · turning off copy notifications hides the Copied notification

✅ **Holds.** With "Copy notifications" off, copying "quiet copy one" showed no notification on any watched screen. After turning the switch back on, it shows pressed. Copying "loud copy two" then showed "Copied · 2 items in your history" near the bottom of the screen (watched screens 2–4). The count of 2 shows the first, silent copy was still kept.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: turning off copy notifications hides the Copied notification
Given the user turns off "Copy notifications"
When the user copies something
Then no notification appears
When the user turns "Copy notifications" back on and copies something else
Then the "Copied" notification appears
```

**Test data**

- typed “quiet copy one” into “Text”
- typed “loud copy two” into “Text”
- copied "quiet copy one" with Copy notifications off
- copied "loud copy two" after turning Copy notifications back on

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Copy notifications”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Copy notifications”">

4. after: type “quiet copy one” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “quiet copy one” into “Text”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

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

13. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “Run tool”">

14. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Run tool”">

15. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after click “Run tool”">

16. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.1 s after click “Run tool”">

17. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.6 s after click “Run tool”">

18. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="turning off copy notifications hides the Copied notification: the final screen">
