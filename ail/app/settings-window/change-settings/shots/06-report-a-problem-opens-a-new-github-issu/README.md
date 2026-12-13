# ChangeSettings · Report a problem opens a new GitHub issue

✅ **Holds.** The settings window's "Report a problem" opened https://github.com/ffMathy/Shapeshifter/issues/new?labels=bug&amp;body=… with the environment line "Shapeshifter 7.1.0 · Ubuntu 24.04.5 LTS · X64 · X11". The tray menu's "Report a problem…" opened the identical URL. Both are listed in "Opened by the app".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Report a problem opens a new GitHub issue
When the user clicks "Report a problem"
Then the browser opens the same new issue as the tray menu's "Report a problem…"
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Report a problem”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Report a problem”">

4. after: click “Right-click the next click”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Right-click the next click”">

5. after: click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tray icon”">

**The screen it ended on**, after: click “Report a problem...”

<img src="final.png" width="512" alt="Report a problem opens a new GitHub issue: the final screen">
