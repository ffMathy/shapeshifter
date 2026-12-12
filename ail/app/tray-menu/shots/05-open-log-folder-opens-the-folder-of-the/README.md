# TrayMenu · Open log folder opens the folder of the logs

✅ **Holds.** After choosing "Open log folder" the tray menu closed and the desktop tools report "Opened by the app: /home/user/shapeshifter/.ail/desktop/2/state/home/logs". So the app handed the logs folder to the file manager to open.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open log folder opens the folder of the logs
When the user chooses "Open log folder"
Then the file manager opens the folder that holds the logs
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Right-click the next click”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Right-click the next click”">

3. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

4. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “right” into “Button: left (empty) or right”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. 👁 watched, 1 s after click “Open log folder”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Open log folder”">

7. 👁 watched, 2 s after click “Open log folder”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Open log folder”">

8. 👁 watched, 3.1 s after click “Open log folder”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after click “Open log folder”">

**The screen it ended on**, after: click “Open log folder”

<img src="final.png" width="512" alt="Open log folder opens the folder of the logs: the final screen">
