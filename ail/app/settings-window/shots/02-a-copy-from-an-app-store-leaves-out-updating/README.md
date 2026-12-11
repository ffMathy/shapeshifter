# SettingsWindow · a copy from an app store leaves out updating

✅ **Holds.** it held when it was last performed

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

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="330" alt="a copy from an app store leaves out updating: the final screen">
