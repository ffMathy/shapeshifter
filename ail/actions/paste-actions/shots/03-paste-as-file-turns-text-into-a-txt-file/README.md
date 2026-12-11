# PasteActions · Paste as file turns text into a .txt file

✅ **Holds.** After choosing "Paste as file" and letting go of Ctrl, the clipboard offers only TARGETS/MULTIPLE/text/uri-list with one file, "Text 2026-12-11 21.17.17.txt", whose contents read "First line · Second line", the two copied lines. The file is 25 bytes against 22 characters of text; the reader doesn't show what the extra 3 bytes are (perhaps an encoding marker or line endings). The target app's text box is still empty, so it received nothing.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Paste as file turns text into a .txt file
Given a text of two lines was copied
When the user opens its actions, chooses "Paste as file" and lets go of Ctrl
Then the clipboard holds one file, "Text <date> <time>.txt", with exactly that text
And a text box, which takes no files, receives nothing
```

**Test data**

- typed “First line
Second line” into “Text”
- chose “Read the clipboard” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “Right” into “Keys to hold, such as ctrl+v”
- typed “Down” into “Keys to hold, such as ctrl+v”
- a two-line text "First line" / "Second line" copied to the clipboard

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “First line
Second line” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “First line
Second line” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Read the clipboard” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “Down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Down” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Let go”">

16. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Let go”">

17. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Let go”">

18. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Let go”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.8 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.8 s after click “Let go”">

22. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Let go”">

23. 👁 watched, 2.3 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.3 s after click “Let go”">

24. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3 s after click “Let go”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as file turns text into a .txt file: the final screen">
