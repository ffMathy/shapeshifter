# PickerFooter · the Mac look

✅ **Holds.** In the Mac look with the shortcut on Cmd, holding the paste shortcut opened the picker with "⌘" as the footer's first key cap and the header "Release ⌘ to paste". After tapping Space to keep it open, the header says "Press Enter to paste" and the footer begins "Enter" "Paste".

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
- typed “Hello from the Mac look” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted in the macos look with the paste shortcut shown as cmd
- the text "Hello from the Mac look" copied from the Shapeshifter E2E Target window

**Steps** (18)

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

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Hello from the Mac look” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Hello from the Mac look” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Hold down”">

12. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Hold down”">

13. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Hold down”">

14. 👁 watched, type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, type “space” into “Keys to hold, such as ctrl+v”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Tap”">

17. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Tap”">

18. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the Mac look: the final screen">
