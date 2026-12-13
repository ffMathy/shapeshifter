# MicaSheets · dark

✅ **Holds.** With the Windows look and the dark theme, holding Ctrl+V opened the picker as an opaque, square near-black flyout (about #202020; no compositor, so no material). Its text is white: "Clipboard history", "First copied text", "Actions for this text". The chosen row "First copied text" has a faint white fill, and a short light-blue pill (a lighter shade of the accent) sits at its start edge.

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
- typed “First copied text” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- one copied text, "First copied text", from the Shapeshifter E2E Target window
- Shapeshifter restarted with the windows look and the dark theme

**Steps** (15)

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

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “First copied text” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “First copied text” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Click the text editor's text box” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Hold down”">

15. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="dark: the final screen">
