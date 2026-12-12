# Refraction · the Mac picker

✅ **Holds.** With the keys held, the picker shows the Mac look. The header reads "Clipboard", then "5 items" in a small rounded pill, then "Release ⌘ to paste" at its right end. The chosen row "Fifth item" is a capsule filled with the blue accent, with white text and a white chevron at its end. The desktop is Linux, so ctrl+v was held; Shapeshifter was restarted showing the paste shortcut as Cmd.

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
- typed “First item” into “Text”
- typed “Second item” into “Text”
- typed “Third item” into “Text”
- typed “Fourth item” into “Text”
- typed “Fifth item” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with the macos look and the paste shortcut shown as cmd
- five texts copied in order: First item, Second item, Third item, Fourth item, Fifth item

**Steps** (23)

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

7. after: type “First item” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “First item” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Second item” into “Text”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Second item” into “Text”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Third item” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Third item” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “Fourth item” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Fourth item” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Fifth item” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Fifth item” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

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

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the Mac picker: the final screen">
