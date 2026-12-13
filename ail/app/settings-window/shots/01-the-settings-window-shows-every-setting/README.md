# SettingsWindow · the settings window shows every setting with its current value

✅ **Holds.** In the Linux settings window opened from the tray icon: "Delay before the history appears" shows 300 and "Items to remember" shows 50. "Remember history after restart" is off, "Copy notifications" and "Tips" are on, and "Start at login" is off as it is. "Automatic updates" is on: the switch is pressed, greyed with the note 'Updates are turned off (SHAPESHIFTER_NO_UPDATE)', which the look allows for this copy. The History card holds only the delay, items and remember rows, with no "Shortcut" row.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the settings window shows every setting with its current value
Given the settings were never changed, on Linux
When the settings window opens
Then it shows the delay 300, items to remember 50, "Remember history after restart" off,
copy notifications on, tips on, start at login as it is, and automatic updates on
And there is no "Shortcut" row, as Linux offers no other shortcut
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the settings window shows every setting with its current value: the final screen">
