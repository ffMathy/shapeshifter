# MicaSheets · dark

✅ **Holds.** With SHAPESHIFTER_THEME=dark and the Windows look, the picker that opened on holding Ctrl+V is an opaque, square flyout in near-black #202020 with no shadow (no compositor). The text ("Clipboard history", "Hello from the dark theme") is white. The chosen row has a faint white fill, and the short pill at its start edge is a light blue, a lighter shade of the accent.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: dark
Given the Windows look with SHAPESHIFTER_THEME set to "dark"
Then the flyout is #202020 without a compositor, the text white, the chosen row a faint white fill, and the pill a lighter shade of the accent
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- typed “dark” into “Theme of the Windows look: light or dar…”
- chose “Copy text” in “Tool to run”
- typed “Hello from the dark theme” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with look "windows" and theme "dark"
- one text copied: "Hello from the dark theme"

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

4. after: type “dark” into “Theme of the Windows look: light or dar…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “dark” into “Theme of the Windows look: light or dar…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy text” in “Tool to run”">

8. after: type “Hello from the dark theme” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Hello from the dark theme” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Hold down”">

12. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Hold down”">

13. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="dark: the final screen">
