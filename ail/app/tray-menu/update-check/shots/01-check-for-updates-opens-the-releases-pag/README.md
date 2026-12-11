# TrayUpdateCheck · Check for updates… opens the releases page when this copy cannot update itself

✅ **Holds.** After choosing "Check for updates…" on a copy that cannot update itself (restarted as a non-store Linux copy, updates off), the desktop tools report "Opened by the app: https://github.com/ffMathy/Shapeshifter/releases", which is the project's releases page. Over 6 s of watching, the desktop shows only the E2E target window and the panel; no Shapeshifter Settings window opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Check for updates… opens the releases page when this copy cannot update itself
Given this copy cannot update itself, as a build from source cannot
When the user chooses "Check for updates…"
Then the browser opens the project's releases page
And the settings window does not open
```

**Test data**

- typed “alt+f4” into “Keys to hold, such as ctrl+v”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Right-click the next click”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Right-click the next click”">

4. after: type “alt+f4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “alt+f4” into “Keys to hold, such as ctrl+v”">

5. after: click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tap”">

6. after: click “Right-click the next click”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Right-click the next click”">

7. after: click “Version 7.1.0”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Version 7.1.0”">

8. after: click “Text field of Shapeshifter”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Shapeshifter”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: click “Shapeshifter Settings”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Shapeshifter Settings”">

11. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: click “Right-click the next click”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Right-click the next click”">

14. after: click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tray icon”">

15. 👁 watched, 1.1 s after click “Check for updates...”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Check for updates...”">

16. 👁 watched, 2 s after click “Check for updates...”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after click “Check for updates...”">

17. 👁 watched, 3 s after click “Check for updates...”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3 s after click “Check for updates...”">

18. 👁 watched, 4.1 s after click “Check for updates...”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 4.1 s after click “Check for updates...”">

19. 👁 watched, 5 s after click “Check for updates...”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 5 s after click “Check for updates...”">

20. 👁 watched, 6 s after click “Check for updates...”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 6 s after click “Check for updates...”">

**The screen it ended on**, after: click “Check for updates...”

<img src="final.png" width="512" alt="Check for updates… opens the releases page when this copy cannot update itself: the final screen">
