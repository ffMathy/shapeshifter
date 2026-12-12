# TrayUpdateCheck · a copy from an app store offers no update check

✅ **Holds.** After restarting Shapeshifter as a store copy (Windows look, "Installed from an app store: yes") and right-clicking its tray icon, the menu lists Settings..., Open log folder, Clear history, a separator, Report a problem..., About Shapeshifter 7.1.0, Quit Shapeshifter. There is no "Check for updates…" item, and the other items are in the order any copy shows them.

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
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- typed “yes” into “Installed from an app store: yes or no …”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- Shapeshifter restarted as a Microsoft Store copy with the Windows look

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

4. after: type “yes” into “Installed from an app store: yes or no …”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “yes” into “Installed from an app store: yes or no …”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “right” into “Button: left (empty) or right”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Run tool”">

11. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Run tool”">

12. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Run tool”">

13. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copy from an app store offers no update check: the final screen">
