# The settings window

One window with every setting, how to use the gesture, the version, and links
to report a problem.

```ail
node SettingsWindow : view   level: 2-experience
  why   People need one place that explains the gesture and holds every choice,
        and that names the version when something goes wrong.   <- App
  what
    It opens from the tray icon, from "Settings…" and "About" in the tray menu, by itself at start when the
      platform limits Shapeshifter, and on "Check for updates…" in a copy that can update itself.
    Only one settings window is ever open; opening it again brings it forward.
    Every change is saved and takes effect as it is made; there is no Save or OK button.
    The usage text and the delay's description name the gesture's key, and follow the Shortcut setting at once.
    Scenario: the settings window shows every setting with its current value
      Given the settings were never changed, on Linux
      When the settings window opens
      Then it shows the delay 300, items to remember 50, "Remember history after restart" off,
        copy notifications on, tips on, start at login as it is, and automatic updates on
      And there is no "Shortcut" row, as Linux offers no other shortcut
    Scenario: a copy from an app store leaves out updating
      Given Shapeshifter was installed from the Microsoft Store
      When the settings window opens
      Then there is no "Automatic updates" row and no "Check for updates" button
      And start at login, clear history and open log folder are shown as in any copy
  look
    window      titled with the "title" copy, 540 wide (660 in the Windows look), as tall as its content but never taller than the screen's free area (past that its content scrolls), not resizable, centred on the screen and kept above its panels
    hero        the app icon, the app's name in bold and under it the version with three links: copy version,
                report a problem, project page
    usage       the usage text in dim text: centred in the Linux look, from the start edge in the Windows and Mac looks
    warning     only when the platform limits the app: a yellow card with each limit, a blank line between them
    groups      a "History" heading over a card of rows: Shortcut (when running on Windows or a Mac, whatever the look: never on Linux), the delay, items to remember,
                remember history; a "Behaviour" heading over: copy notifications, tips, start at login, automatic updates
    row         a title, a smaller dim description under it, and its control on the right: a number box (with − and +
                buttons in the Linux look, the platform's up and down arrows in the Windows and Mac looks), a switch or a
                drop-down; rows are split by hairlines
    buttons     a wrapping row of rounded buttons with an icon: clear history, check for updates, open log folder
    disabled    the start-at-login switch is greyed when the platform has none; the updates switch is greyed, still showing
                its saved state, when this copy cannot update itself, and its description then says why
    store copy  in a copy an app store installed (the Microsoft Store or the Mac App Store), the "Automatic updates" row,
                its hairline and the "Check for updates" button are left out: the store updates that copy
    each look   Windows, Mac and Linux style the same layout their own way (on Linux: the GNOME settings dialog, no row icons)
  copy
    title                "Shapeshifter Settings"
    version              "Version {version}"
    copyVersion          "Copy version"           reads "Copied" for 2 seconds after a click
    report               "Report a problem"
    project              "Project page"
    usage                "Copy as usual. To paste an older item, hold {key}+V until the history appears, then keep {key} held: press V again (or ↑/↓, or 1–9) to pick an item, → to choose what to do with it, Delete to remove it and Esc to cancel. Release {key} to paste. To look through the history without holding {key}, press Space: it stays open until you press Enter to paste or Esc."
    group.history        "History"
    shortcut             "Shortcut"   with "Win+V replaces the Windows clipboard history, so Ctrl+V pastes as usual" on Windows, "Ctrl+V leaves Cmd+V free to paste as usual" on a Mac
    delay                "Delay before the history appears"   with "How long to hold {key}+V before the history appears"
    items                "Items to remember"                   with "Pinned items are kept in addition"
    remember             "Remember history after restart"      with "Keeps the history on this computer's disk, not just pinned items"
    group.behaviour      "Behaviour"
    notifications        "Copy notifications"                  with "Show a notification each time something is copied"
    tips                 "Tips"                                with "Suggest when the history could have saved you a copy"
    login                "Start at login"                      with "Shapeshifter waits in the background after you sign in"
    updates              "Automatic updates"                   with the update status, see AutoUpdate
    clear                "Clear history"
    check                "Check for updates"
    logs                 "Open log folder"
  how
    decide the version and the "Copy version" link sit at the top of the settings
      because people could not find the version to report a bug (#342)
    decide a store copy's settings leave out the update row and "Check for updates"
      because the store updates that copy, so both could only ever say it cannot update itself
      rejected showing them greyed, as for a build from source, because store customers never update by hand
    decide the window is as tall as its content up to the screen's free area, and scrolls past that
      because on a screen lower than about 860 pixels (driven at 1280×800) the bottom row of buttons was cut off and "Open log folder" could not be clicked
    decide the buttons wrap onto a second row
      because translated labels can be much longer than the English ones
    decide Esc does not close the window; the window manager's close does
      because "unknown, confirm with the owner: keep this?"
  uses      ChangeSettings, Preferences, ShortcutChoice, AutoUpdate, PlatformRequirements, ProblemReport
  children  ChangeSettings, Preferences, ShortcutChoice
  sources
    issue #342; commits 741b0e5, 8bded19, b3f57d8, 4d44595
    driven on Linux (Xvfb 1280×800, openbox) 2026-11-20: screenshots of the window, its lower half, and the Wayland warning card
    src/Shapeshifter.Desktop/Views/SettingsWindow.axaml and SettingsWindow.axaml.cs
    src/Shapeshifter.Desktop/ViewModels/SettingsViewModel.cs
    src/Shapeshifter.Desktop/Styles/Linux.axaml, the settings part ("Boxed Sheet")
    src/Shapeshifter.Core/Localization/Strings.resx, Settings*
```
