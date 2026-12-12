# MicaSheets · light

✅ **Holds.** While Ctrl+V is held the picker shows the header "Clipboard history" with "3 items" at its right end. The chosen row, "Third copied text", has a light grey fill and a short blue accent pill (about 3 × 16) at its left edge. The actions panel beside it says "Actions for this text", and its first entry "Paste" has "Default" at its end.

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
- typed “First copied text” into “Text”
- typed “Second copied text” into “Text”
- typed “Third copied text” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Click the text editor's text box” in “Tool to run”
- Shapeshifter restarted with the windows look and the light theme
- three texts copied in order: "First copied text", "Second copied text", "Third copied text"

**Steps** (32)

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

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “First copied text” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “First copied text” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Second copied text” into “Text”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Second copied text” into “Text”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Third copied text” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Third copied text” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Hold down”">

15. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Hold down”">

16. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Hold down”">

17. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Hold down”">

18. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.5 s after click “Hold down”">

19. 👁 watched, wait 0.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, wait 0.5 s">

20. 👁 watched, 1 s after wait 0.5 s<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after wait 0.5 s">

21. 👁 watched, 2 s after wait 0.5 s<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after wait 0.5 s">

22. 👁 watched, 3 s after wait 0.5 s<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after wait 0.5 s">

23. 👁 watched, click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, click “Let go”">

24. after: click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Hold down”">

25. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-25.png" width="512" alt="step 25: after: choose “Click the text editor's text box” in “Tool to run”">

26. after: click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Run tool”">

27. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after click “Hold down”">

28. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1 s after click “Hold down”">

29. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.5 s after click “Hold down”">

30. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2 s after click “Hold down”">

31. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.5 s after click “Hold down”">

32. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="light: the final screen">
