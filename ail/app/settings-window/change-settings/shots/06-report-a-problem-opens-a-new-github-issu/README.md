# ChangeSettings · Report a problem opens a new GitHub issue

✅ **Holds.** Clicking "Report a problem" in the settings window opened https://github.com/ffMathy/Shapeshifter/issues/new?labels=bug&amp;body=… with the Environment line "Shapeshifter 7.1.0 · Ubuntu 24.04.5 LTS · X64 · X11". The tray menu's "Report a problem…" then opened exactly the same URL. "Opened by the app" lists both, and they are identical.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Report a problem opens a new GitHub issue
When the user clicks "Report a problem"
Then the browser opens the same new issue as the tray menu's "Report a problem…"
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Report a problem”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Report a problem”">

4. after: click “Right-click the next click”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Right-click the next click”">

5. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

6. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “right” into “Button: left (empty) or right”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Right-click the next click”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Right-click the next click”">

**The screen it ended on**, after: click “Report a problem...”

<img src="final.png" width="512" alt="Report a problem opens a new GitHub issue: the final screen">
