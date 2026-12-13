# TrayMenu · Settings… opens the settings, and only once

✅ **Holds.** After the first "Settings…" the "Shapeshifter Settings" window opened. After choosing "Settings…" again, the desktop still holds exactly one "Window: Shapeshifter Settings" region. It shows the name, Version 7.1.0 and the settings, and it is in front, drawn over the E2E target window. No second settings window opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Settings… opens the settings, and only once
When the user chooses "Settings…" in the tray menu
Then the settings window opens
When the user chooses "Settings…" again
Then the same window comes forward and no second one opens
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Right-click the next click”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Right-click the next click”">

3. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Settings...”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Settings...”">

6. after: click “Right-click the next click”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Right-click the next click”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

**The screen it ended on**, after: click “Settings...”

<img src="final.png" width="512" alt="Settings… opens the settings, and only once: the final screen">
