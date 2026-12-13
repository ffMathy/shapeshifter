# TrayMenu · About Shapeshifter opens the settings

✅ **Holds.** After choosing "About Shapeshifter 7.1.0" in the tray menu, the Shapeshifter Settings window is open and its header shows the name "Shapeshifter" and "Version 7.1.0".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: About Shapeshifter opens the settings
When the user chooses "About Shapeshifter" and the version in the tray menu
Then the settings window opens, showing the name and the version
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

3. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “right” into “Button: left (empty) or right”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

**The screen it ended on**, after: click “About Shapeshifter 7.1.0”

<img src="final.png" width="512" alt="About Shapeshifter opens the settings: the final screen">
