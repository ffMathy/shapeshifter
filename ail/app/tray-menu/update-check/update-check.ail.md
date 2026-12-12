# Check for updates… in the tray menu

What the tray menu's update item does, which depends on how this copy was
installed.

```ail
node TrayUpdateCheck : flow   level: 2-experience   @existing
  why   People who wonder whether they run the latest version look in the tray
        menu first; the item must do what this copy can.   <- TrayMenu
  what
    A copy that can update itself checks right away on "Check for updates…" and shows the settings window,
      whose "Automatic updates" row says how the check goes.
    Scenario: Check for updates… opens the releases page when this copy cannot update itself
      Given this copy cannot update itself, as a build from source cannot
      When the user chooses "Check for updates…"
      Then the browser opens the project's releases page
      And the settings window does not open
    Scenario: a copy from an app store offers no update check
      Given Shapeshifter was installed from the Microsoft Store
      When the user opens the tray menu
      Then there is no "Check for updates…" item
      And the other items are as in any copy
  how
    decide a copy from an app store leaves "Check for updates…" out of the menu
      because the store updates that copy, and the item could only open the GitHub releases page
      rejected opening the store's page instead, because the store already shows and installs updates by itself
  copy
    tray.updates      "Check for updates…"
  uses      AutoUpdate
  sources
    driven on Linux (Xvfb, openbox, xfce4-panel tray) 2026-11-20: "Check for updates…" in a build from source opened the releases page
    src/Shapeshifter.Desktop/App.axaml.cs, CheckForUpdates; the tray menu built without the item for a store copy
```
