# PickerFooter · the Mac look

✅ **Holds.** In the Mac look with the shortcut on Cmd, holding Ctrl+V showed the footer's first key cap as "⌘" ("⌘ Release to paste") and the header "Release ⌘ to paste" (watched screen 1). Tapping Space kept the picker open, and the header changed to "Press Enter to paste" (current screen).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Mac look
Given the Mac look with the paste shortcut on Cmd
Then the first key cap is "⌘", and the header says "Release ⌘ to paste", or "Press Enter to paste" once kept open
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “macos” into “Look: linux, windows or macos (empty: l…”
- typed “cmd” into “Paste shortcut shown as: ctrl or cmd (e…”
- chose “Copy text” in “Tool to run”
- typed “Hello from the Mac look test” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with look "macos" and paste shortcut shown as "cmd"
- copied the text "Hello from the Mac look test"

**Steps** (22)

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

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy text” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Hello from the Mac look test” into “Text”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Hello from the Mac look test” into “Text”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Hold down”">

13. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Hold down”">

14. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Hold down”">

15. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.1 s after click “Hold down”">

16. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.5 s after click “Hold down”">

17. 👁 watched, type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, type “space” into “Keys to hold, such as ctrl+v”">

18. after: click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Hold down”">

19. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Tap”">

20. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Tap”">

21. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Tap”">

22. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the Mac look: the final screen">
