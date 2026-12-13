# ChangeSettings · Copy version puts the version and the system on the clipboard

✅ **Holds.** After clicking "Copy version" once, reading the clipboard shows the text "Shapeshifter 7.1.0 · Ubuntu 24.04.5 LTS · X64 · X11". This is the name, version, system, processor and X11, joined by " · ", as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Copy version puts the version and the system on the clipboard
When the user clicks "Copy version"
Then the clipboard holds the name, the version, the system and the processor, with X11 or Wayland on Linux,
joined by " · ", for example "Shapeshifter 7.1.0 · Ubuntu 24.04.5 LTS · X64 · X11"
```

**Test data**

- chose “Read the clipboard” in “Tool to run”

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Copy version”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Copy version”">

4. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Copy version puts the version and the system on the clipboard: the final screen">
