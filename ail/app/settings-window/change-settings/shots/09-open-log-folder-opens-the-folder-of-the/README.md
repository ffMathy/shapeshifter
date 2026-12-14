# ChangeSettings · Open log folder opens the folder of the logs

✅ **Holds.** After pressing "Open log folder" in the tray menu, the desktop tools' status reads "Opened by the app: /home/user/shapeshifter/.ail/desktop/0/state/home/logs", so the app asked the system's file manager to open the folder that holds the logs.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open log folder opens the folder of the logs
When the user presses "Open log folder"
Then the file manager opens the folder that holds the logs
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: scroll to “Automatic updates”<br>
   <img src="step-03.png" width="512" alt="step 3: after: scroll to “Automatic updates”">

4. after: click “Right-click the next click”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Right-click the next click”">

5. after: click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tray icon”">

**The screen it ended on**, after: click “Open log folder”

<img src="final.png" width="512" alt="Open log folder opens the folder of the logs: the final screen">
