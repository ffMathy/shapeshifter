# SettingsWindow · a copy from an app store leaves out updating

✅ **Holds.** In the Settings window of the copy restarted as a store copy (Windows look), the Behaviour card ends with "Start at login" and has no "Automatic updates" row. The buttons row shows only "Clear history" and "Open log folder", with no "Check for updates". The Start at login row is present with its title, description and switch, greyed as the platform allows; the other two buttons are shown normally.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy from an app store leaves out updating
Given Shapeshifter was installed from the Microsoft Store
When the settings window opens
Then there is no "Automatic updates" row and no "Check for updates" button
And start at login, clear history and open log folder are shown as in any copy
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- typed “yes” into “Installed from an app store: yes or no …”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- Shapeshifter restarted in the Windows look as a copy installed from an app store (store=yes)

**Steps** (9)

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

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: scroll to “Open log folder”<br>
   <img src="step-09.png" width="512" alt="step 9: after: scroll to “Open log folder”">

**The screen it ended on**, after: click “Page down”

<img src="final.png" width="512" alt="a copy from an app store leaves out updating: the final screen">
