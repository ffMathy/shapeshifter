# ChangeSettings · Check for updates opens the releases page when this copy cannot update itself

✅ **Holds.** The settings show "Updates are turned off (SHAPESHIFTER_NO_UPDATE)", with the Automatic updates switch disabled, so this copy cannot update itself. After one press of "Check for updates", the desktop status reads "Opened by the app: https://github.com/ffMathy/Shapeshifter/releases", which is the project's releases page.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Check for updates opens the releases page when this copy cannot update itself
Given this copy cannot update itself, as a build from source or a copy with updates turned off ("Updates are turned off") cannot
When the user presses "Check for updates"
Then the browser opens the project's releases page
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (3)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Page down”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Page down”">

**The screen it ended on**, after: click “Check for updates”

<img src="final.png" width="512" alt="Check for updates opens the releases page when this copy cannot update itself: the final screen">
