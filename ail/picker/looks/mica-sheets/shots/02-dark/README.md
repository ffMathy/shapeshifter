# MicaSheets · dark

✅ **Holds.** Started with Look=windows and Theme=dark, copied 3 items, held Ctrl+V. The picker is a square, shadowless, opaque dark grey (#202020-like) flyout with white text. The chosen row "Third copied item" has a faint white fill, with a short light-blue pill (lighter accent shade) at its start edge.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: dark
Given the Windows look with SHAPESHIFTER_THEME set to "dark"
Then the flyout is #202020 without a compositor, the text white, the chosen row a faint white fill, and the pill a lighter shade of the accent
```

**Test data**

- typed “First copied item” into “Text”
- chose “Start Shapeshifter again” in “Tool to run”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- typed “dark” into “Theme of the Windows look: light or dar…”
- chose “Copy text” in “Tool to run”
- typed “Second copied item” into “Text”
- typed “Third copied item” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with the Windows look and SHAPESHIFTER_THEME dark
- three texts copied: "First copied item", "Second copied item", "Third copied item"

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “First copied item” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “First copied item” into “Text”">

3. after: choose “Start Shapeshifter again” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Start Shapeshifter again” in “Tool to run”">

4. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

5. after: type “dark” into “Theme of the Windows look: light or dar…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “dark” into “Theme of the Windows look: light or dar…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 3 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 3 s">

8. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Copy text” in “Tool to run”">

9. after: type “First copied item” into “Text”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “First copied item” into “Text”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Second copied item” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Second copied item” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “Third copied item” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Third copied item” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: click “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Avalonia Application”">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Hold down”">

18. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Hold down”">

19. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="dark: the final screen">
