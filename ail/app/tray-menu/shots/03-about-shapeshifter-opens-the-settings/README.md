# TrayMenu · About Shapeshifter opens the settings

✅ **Holds.** After choosing "About Shapeshifter 7.1.0" in the tray menu (opened by right-clicking the tray icon), the "Shapeshifter Settings" window is open. It shows the name "Shapeshifter" and "Version 7.1.0".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: About Shapeshifter opens the settings
When the user chooses "About Shapeshifter" and the version in the tray menu
Then the settings window opens, showing the name and the version
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (3)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Right-click the next click”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Right-click the next click”">

3. after: click “Tray icon”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Tray icon”">

**The screen it ended on**, after: click “About Shapeshifter 7.1.0”

<img src="final.png" width="512" alt="About Shapeshifter opens the settings: the final screen">
