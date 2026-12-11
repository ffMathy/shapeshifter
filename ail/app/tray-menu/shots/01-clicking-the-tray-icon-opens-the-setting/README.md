# TrayMenu · clicking the tray icon opens the settings

✅ **Holds.** After one click on the tray icon ("Tray icon" in the xfce4-panel), the "Shapeshifter Settings" window is open. It shows the name, Version 7.1.0, and the History and Behaviour settings, so the settings window opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: clicking the tray icon opens the settings
Given Shapeshifter runs and its icon is in the tray
When the user clicks the icon
Then the settings window opens
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (1)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="clicking the tray icon opens the settings: the final screen">
