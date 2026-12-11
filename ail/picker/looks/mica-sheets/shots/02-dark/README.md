# MicaSheets · dark

✅ **Holds.** With the Windows look and theme 'dark', holding Ctrl+V opened the picker as an opaque, square, dark-grey (#202020-like) window with a lighter (#454545-like) border and no shadow, so no compositor is in use. Its header, row and action text is white, with secondary text in light grey. The chosen row 'Second copied line' has a faint white fill, and its pill at the start edge is a light blue, a lighter shade of the accent.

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
- typed “First copied line” into “Text”
- typed “Second copied line” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Click the text editor's text box” in “Tool to run”
- Shapeshifter restarted with look=windows and theme=dark
- two texts copied: "First copied line" and "Second copied line" (plus an image already in the history)

**Steps** (25)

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

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy text” in “Tool to run”">

8. after: type “First copied line” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “First copied line” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Second copied line” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Second copied line” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Hold down”">

14. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Hold down”">

15. 👁 watched, wait 2 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, wait 2 s">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Click the text editor's text box” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Hold down”">

21. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Hold down”">

22. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Hold down”">

23. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.1 s after click “Hold down”">

24. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.5 s after click “Hold down”">

25. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="dark: the final screen">
