# TrayUpdateCheck · a copy from an app store offers no update check

✅ **Holds.** Started as a store copy (SHAPESHIFTER_STORE_COPY=1, Windows look), the tray menu has no "Check for updates…" item. It shows Settings..., Open log folder, Clear history, a separator, Report a problem..., About Shapeshifter 7.1.0, a separator and Quit Shapeshifter. That is the same as any copy's menu, minus the update item.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy from an app store offers no update check
Given Shapeshifter was installed from the Microsoft Store
When the user opens the tray menu
Then there is no "Check for updates…" item
And the other items are as in any copy
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “yes” into “Installed from an app store: yes or no …”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- Shapeshifter restarted as an app-store copy with the Windows look, through the desktop tool

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “yes” into “Installed from an app store: yes or no …”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “yes” into “Installed from an app store: yes or no …”">

4. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Right-click the next click”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Right-click the next click”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="a copy from an app store offers no update check: the final screen">
