# ChangeSettings · Project page opens the project on GitHub

✅ **Holds.** After clicking "Project page" in the settings window, the desktop tools report "Opened by the app: https://github.com/ffMathy/Shapeshifter", which is the project's GitHub page.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Project page opens the project on GitHub
When the user clicks "Project page"
Then the browser opens the project's GitHub page
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

**The screen it ended on**, after: click “Project page”

<img src="final.png" width="512" alt="Project page opens the project on GitHub: the final screen">
