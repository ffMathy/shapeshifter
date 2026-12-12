# CopyNotification · copying the same thing twice in a row shows it only once

✅ **Holds.** After copying "twice" a second time (status "Run 2, Copy text: done (OK)"), none of the screens watched over 3 seconds shows a notification. The desktop shows only the target window, the panel and the tools bar, so no "Copied · N items in your history" notification appeared.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copying the same thing twice in a row shows it only once
Given "twice" was copied and its notification has gone
When "twice" is copied again
Then no notification appears
```

**Test data**

- typed “twice” into “Text”
- the text "twice" copied twice in a row from the desktop tools, the first time letting its notification go before the second

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “twice” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “twice” into “Text”">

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

10. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Run tool”">

11. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Run tool”">

12. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Run tool”">

13. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Run tool”">

14. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.5 s after click “Run tool”">

15. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copying the same thing twice in a row shows it only once: the final screen">
