# TrayUpdateCheck · Check for updates… opens the releases page when this copy cannot update itself

✅ **Holds.** After choosing "Check for updates…", the desktop tools report "Opened by the app: https://github.com/ffMathy/Shapeshifter/releases", which is the project's releases page. No Shapeshifter settings window opened: the four watched screens and the screen now show only the E2E target window and the panel.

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

**Steps** (15)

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

7. after: click “Delay before the history appears”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Delay before the history appears”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: press Alt+F4 on “Text field of Shapeshifter”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Alt+F4 on “Text field of Shapeshifter”">

10. after: click “Right-click the next click”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Right-click the next click”">

11. after: click “Tray icon”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tray icon”">

12. 👁 watched, 1 s after click “Check for updates...”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Check for updates...”">

13. 👁 watched, 2 s after click “Check for updates...”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Check for updates...”">

14. 👁 watched, 3 s after click “Check for updates...”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after click “Check for updates...”">

15. 👁 watched, 4 s after click “Check for updates...”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 4 s after click “Check for updates...”">

**The screen it ended on**, after: click “Check for updates...”

<img src="final.png" width="512" alt="Check for updates… opens the releases page when this copy cannot update itself: the final screen">
