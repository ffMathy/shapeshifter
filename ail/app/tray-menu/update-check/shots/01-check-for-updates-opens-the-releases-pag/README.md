# TrayUpdateCheck · Check for updates… opens the releases page when this copy cannot update itself

✅ **Holds.** After choosing "Check for updates…" in the tray menu of a copy that can't update itself, the desktop status shows "Opened by the app: https://github.com/ffMathy/Shapeshifter/releases" (the project's releases page). No settings window opened: only the E2E target editor is on screen.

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
- Shapeshifter restarted as a plain non-store copy (SHAPESHIFTER_LOOK=linux), which cannot update itself

**Steps** (11)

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

6. after: click “History”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “History”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Right-click the next click”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Right-click the next click”">

11. after: click “Tray icon”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tray icon”">

**The screen it ended on**, after: click “Check for updates...”

<img src="final.png" width="512" alt="Check for updates… opens the releases page when this copy cannot update itself: the final screen">
