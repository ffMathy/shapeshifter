# MicaSheets · light

✅ **Holds.** The Clipboard history picker opened while Ctrl+V was held. Its header reads "Clipboard history" with "3 items" at the right end. The chosen row "Third copied item" has a light grey fill and a short blue accent pill at its left edge; its size looks like 3 × 16 but was not measured. The actions panel is headed "Actions for this text" and its first entry "Paste" has "Default" at its right end.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: light
Given the Windows look in light mode and three items copied
When the user holds Ctrl+V until the picker appears
Then the header says "Clipboard history" and "3 items" at its end
And the chosen row has a light grey fill and a 3 × 16 accent pill at its start edge
And the actions panel says "Actions for this text", with "Default" at the end of "Paste"
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- typed “light” into “Theme of the Windows look: light or dar…”
- chose “Copy text” in “Tool to run”
- typed “First copied item” into “Text”
- typed “Second copied item” into “Text”
- typed “Third copied item” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- three texts copied in order: "First copied item", "Second copied item", "Third copied item"
- Shapeshifter restarted with the windows look and light theme

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

4. after: type “light” into “Theme of the Windows look: light or dar…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “light” into “Theme of the Windows look: light or dar…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy text” in “Tool to run”">

8. after: type “First copied item” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “First copied item” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Second copied item” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Second copied item” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “Third copied item” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Third copied item” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Hold down”">

16. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Hold down”">

17. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Hold down”">

18. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Hold down”">

19. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.6 s after click “Hold down”">

20. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="light: the final screen">
