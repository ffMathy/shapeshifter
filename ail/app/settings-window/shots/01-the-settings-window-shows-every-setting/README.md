# SettingsWindow · the settings window shows every setting with its current value

✅ **Holds.** The settings window on Linux shows the delay 300 and items to remember 50. "Remember history after restart" is off, Copy notifications and Tips are on, and Start at login is off, as it is. The Automatic updates switch is on (pressed) and greyed: this copy cannot update itself ("Updates are turned off (SHAPESHIFTER_NO_UPDATE)"), and the spec's 'disabled' look allows this as long as it still shows its saved state. The History group has only the delay, items to remember and remember history rows, with no "Shortcut" row.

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
