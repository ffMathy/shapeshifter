# TrayUpdateCheck · Check for updates… opens the releases page when this copy cannot update itself

✅ **Holds.** After choosing "Check for updates..." from the tray menu, the desktop tools report "Opened by the app: https://github.com/ffMathy/Shapeshifter/releases", which is the project's releases page. The desktop shows only the E2E target window and the panel, so the settings window did not open. Earlier, the Settings window's "Automatic updates" row said updates were off (SHAPESHIFTER_NO_UPDATE), so this copy cannot update itself. I had closed that window before opening the tray menu.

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

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- typed “alt+f4” into “Keys to hold, such as ctrl+v”
- this copy runs with automatic updates off (SHAPESHIFTER_NO_UPDATE), so it cannot update itself

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “right” into “Button: left (empty) or right”">

5. after: type “alt+f4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “alt+f4” into “Keys to hold, such as ctrl+v”">

6. after: click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tap”">

7. after: click “Delay before the history appears”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Delay before the history appears”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: press Alt+F4 on “Text field of Shapeshifter”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Alt+F4 on “Text field of Shapeshifter”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

**The screen it ended on**, after: click “Check for updates...”

<img src="final.png" width="512" alt="Check for updates… opens the releases page when this copy cannot update itself: the final screen">
