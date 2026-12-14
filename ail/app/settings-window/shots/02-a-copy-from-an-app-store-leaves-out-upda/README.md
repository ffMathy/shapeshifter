# SettingsWindow · a copy from an app store leaves out updating

✅ **Holds.** After restarting Shapeshifter as a Microsoft Store copy (SHAPESHIFTER_STORE_COPY=1, Windows look) and opening settings from the tray icon, the Behaviour card ends with Copy notifications, Tips and Start at login. There is no "Automatic updates" row. The button row holds only "Clear history" and "Open log folder", with no "Check for updates". The "Start at login" row is shown as in any copy: its switch is greyed, as the spec's look describes when the platform has none.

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
- Shapeshifter restarted as a Microsoft Store copy in the Windows look

**Steps** (6)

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

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

**The screen it ended on**, after: click “Page down”

<img src="final.png" width="512" alt="a copy from an app store leaves out updating: the final screen">
