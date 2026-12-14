# TrayUpdateCheck · a copy from an app store offers no update check

✅ **Holds.** After restarting Shapeshifter as a store copy (Windows look) and right-clicking the tray icon, the menu (watched screen 1) lists Settings…, Open log folder, Clear history, a separator, Report a problem…, About Shapeshifter 7.1.0 and Quit Shapeshifter. There is no "Check for updates…" item; the other items are in the order the spec gives. The separator between About and Quit is hard to make out at this size.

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
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- Shapeshifter restarted as an app-store copy with the Windows look

**Steps** (21)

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

6. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Run tool”">

9. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Run tool”">

10. 👁 watched, type “right” into “Button: left (empty) or right”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, type “right” into “Button: left (empty) or right”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Run tool”">

13. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Run tool”">

14. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Run tool”">

15. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Run tool”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: click “Right-click the next click”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Right-click the next click”">

18. 👁 watched, 0.6 s after click “Tray icon”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Tray icon”">

19. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Tray icon”">

20. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Tray icon”">

21. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after click “Tray icon”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="a copy from an app store offers no update check: the final screen">
