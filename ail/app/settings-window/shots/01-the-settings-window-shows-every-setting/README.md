# SettingsWindow · the settings window shows every setting with its current value

✅ **Holds.** I opened the settings window from the tray icon on Linux.
- "Delay before the history appears" shows 300 and "Items to remember" shows 50.
- The "Remember history after restart" switch is off.
- "Copy notifications" and "Tips" are on.
- "Start at login" is shown as it is (off).
- "Automatic updates" is on: the switch is pressed, though greyed because of SHAPESHIFTER_NO_UPDATE, still showing its saved state.
- The History card holds only the delay, items to remember and remember history rows, with no "Shortcut" row.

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

- nothing typed or made beyond what the steps below show

**Steps** (1)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="the settings window shows every setting with its current value: the final screen">
