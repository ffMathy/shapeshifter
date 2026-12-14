# TrayMenu · clicking the tray icon opens the settings

✅ **Holds.** After the desktop tool left-clicked Shapeshifter's tray icon (status: "clicked the tray icon at 1263,784 with the left button"), the "Shapeshifter Settings" window opened. It shows "Shapeshifter", "Version 7.1.0" and the History and Behaviour settings.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: clicking the tray icon opens the settings
Given Shapeshifter runs and its icon is in the tray
When the user clicks the icon
Then the settings window opens
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

3. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1 s after click “Run tool”">

4. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 2.1 s after click “Run tool”">

5. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 3.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="clicking the tray icon opens the settings: the final screen">
