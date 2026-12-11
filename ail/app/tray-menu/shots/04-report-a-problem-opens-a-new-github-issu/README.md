# TrayMenu · Report a problem… opens a new GitHub issue with the version filled in

✅ **Holds.** Choosing "Report a problem…" made the app open https://github.com/ffMathy/Shapeshifter/issues/new?labels=bug&amp;body=…, a new issue on the project's GitHub page labelled as a bug. The decoded body asks "What happened?", "What did you expect to happen?" and "Steps to reproduce". Its Environment line reads "Shapeshifter 7.1.0 · Ubuntu 24.04.5 LTS · X64 · X11": version, system, processor and X11. In the screens watched over 4 s after the click, and the screen now, only the target window is shown and no settings window opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Report a problem… opens a new GitHub issue with the version filled in
When the user chooses "Report a problem…"
Then the browser opens a new issue on the project's GitHub page, labelled as a bug
And its text asks what happened, what was expected and how to reproduce it
And it names the version, the system, the processor and, on Linux, X11 or Wayland
And the settings window does not open
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Right-click the next click”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Right-click the next click”">

3. after: click “Tray icon”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Tray icon”">

4. 👁 watched, 1.1 s after click “Report a problem...”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.1 s after click “Report a problem...”">

5. 👁 watched, 2.1 s after click “Report a problem...”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after click “Report a problem...”">

6. 👁 watched, 3.1 s after click “Report a problem...”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3.1 s after click “Report a problem...”">

7. 👁 watched, 4.1 s after click “Report a problem...”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4.1 s after click “Report a problem...”">

**The screen it ended on**, after: click “Report a problem...”

<img src="final.png" width="512" alt="Report a problem… opens a new GitHub issue with the version filled in: the final screen">
