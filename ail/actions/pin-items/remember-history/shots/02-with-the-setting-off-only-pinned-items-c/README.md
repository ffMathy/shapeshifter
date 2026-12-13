# RememberHistory · with the setting off, only pinned items come back

✅ **Holds.** After quitting through the tray menu and restarting, holding Ctrl+V opened a picker that listed "current" but not "lost" (step 11). The data folder listing shows only ./config/, ./data/instance.json, ./data/instance.lock, ./logs/… and ./temp/. It has no History folder and no order.json, so no history was saved.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: with the setting off, only pinned items come back
Given the setting was never turned on, and "lost" and then "current" were copied
When the user quits Shapeshifter and starts it again
Then the history shows "current", which is still on the clipboard, but not "lost"
And no saved history is in Shapeshifter's data folder
```

**Test data**

- typed “lost” into “Text”
- typed “current” into “Text”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “List Shapeshifter's data folder” in “Tool to run”
- copied "lost" and then "current" with the Copy text tool; the remember-history setting was left off

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “lost” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “lost” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “current” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “current” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Right-click the next click”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Right-click the next click”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Quit Shapeshifter”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Quit Shapeshifter”">

9. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “List Shapeshifter's data folder” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="with the setting off, only pinned items come back: the final screen">
