# Refraction · the Mac picker

✅ **Holds.** With the Mac look started and the paste shortcut shown as Cmd, holding the paste keys brought up the picker. Its header shows the icon, "Clipboard", "5 items" in a small round pill, and "Release ⌘ to paste" at its right end. The chosen row "Fifth copied item" is a capsule filled with the blue accent, with white text and a white chevron at its end. Holding "cmd+v" did not open the picker: it was sent as Super+V and only typed v's into the text editor. The picker came up when I held Ctrl+V, the physical paste key on this Linux desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Mac picker
Given the Mac look, the paste shortcut on Cmd and five items copied
When the user holds Cmd+V until the picker appears
Then the header says "Clipboard", "5 items" in a pill, and "Release ⌘ to paste" at its end
And the chosen row is an accent capsule with a chevron at its end
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “macos” into “Look: linux, windows or macos (empty: l…”
- typed “cmd” into “Paste shortcut shown as: ctrl or cmd (e…”
- chose “Copy text” in “Tool to run”
- typed “First copied item” into “Text”
- typed “Second copied item” into “Text”
- typed “Third copied item” into “Text”
- typed “Fourth copied item” into “Text”
- typed “Fifth copied item” into “Text”
- typed “cmd+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with the macos look and the paste shortcut shown as cmd
- five texts copied from the target window: "First copied item" through "Fifth copied item"

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “macos” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “macos” into “Look: linux, windows or macos (empty: l…”">

4. after: type “cmd” into “Paste shortcut shown as: ctrl or cmd (e…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “cmd” into “Paste shortcut shown as: ctrl or cmd (e…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “First copied item” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “First copied item” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Second copied item” into “Text”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Second copied item” into “Text”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Third copied item” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Third copied item” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “Fourth copied item” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Fourth copied item” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Fifth copied item” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Fifth copied item” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: type “cmd+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “cmd+v” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.5 s after click “Hold down”">

19. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Hold down”">

20. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Hold down”">

21. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after click “Hold down”">

22. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.5 s after click “Hold down”">

23. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3 s after click “Hold down”">

24. after: click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Hold down”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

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

<img src="final.png" width="512" alt="the Mac picker: the final screen">
