# ChangeSettings · Check for updates opens the releases page when this copy cannot update itself

❌ **Does not hold.** This copy cannot update itself: "Automatic updates" is disabled and the window says "Updates are turned off (SHAPESHIFTER_NO_UPDATE)". I pressed "Check for updates" twice, the second time after scrolling it into view. Each time, "List what the app opened" then reported "the app has opened nothing yet". The scenario says the browser opens the project's releases page.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Check for updates opens the releases page when this copy cannot update itself
Given this copy cannot update itself, as a build from source or a copy with updates turned off ("Updates are turned off") cannot
When the user presses "Check for updates"
Then the browser opens the project's releases page
```

**Test data**

- chose “List what the app opened” in “Tool to run”

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Check for updates”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Check for updates”">

4. after: choose “List what the app opened” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “List what the app opened” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, scroll to “Check for updates”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, scroll to “Check for updates”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Check for updates”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Check for updates”">

11. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Run tool”">

12. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Run tool”">

13. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after click “Run tool”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Run tool”">

16. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.1 s after click “Run tool”">

17. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Check for updates opens the releases page when this copy cannot update itself: the final screen">
