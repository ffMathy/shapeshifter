# PasteActions · Paste as file turns text into a .txt file

✅ **Holds.** Reading the clipboard shows only one file (formats TARGETS, MULTIPLE, text/uri-list): "Text 2026-12-12 05.50.15.txt", with contents "First line · Second line", which is the copied two-line text. The file is 25 bytes where the two lines are 22, so it may carry a byte-order mark or different line endings; the text read back is the same. The target window's text box stayed empty after Ctrl was let go with "Paste as file" chosen.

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Click the text editor's text box” in “Tool to run”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- a two-line text "First line" / "Second line" copied with the Copy text tool

**Steps** (38)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “First line
Second line” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “First line
Second line” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, wait 1.5 s">

9. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after wait 1.5 s">

10. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after wait 1.5 s">

11. 👁 watched, 3 s after wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after wait 1.5 s">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Click the text editor's text box” in “Tool to run”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Hold down”">

17. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Hold down”">

18. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Hold down”">

19. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Hold down”">

20. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.5 s after click “Hold down”">

21. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Hold down”">

22. after: click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Hold down”">

23. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “right” into “Keys to hold, such as ctrl+v”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “down” into “Keys to hold, such as ctrl+v”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after click “Let go”">

28. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1 s after click “Let go”">

29. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.5 s after click “Let go”">

30. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. after: click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Let go”">

32. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.5 s after click “Let go”">

33. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1 s after click “Let go”">

34. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.5 s after click “Let go”">

35. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2 s after click “Let go”">

36. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.5 s after click “Let go”">

37. 👁 watched, choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, choose “Read the clipboard” in “Tool to run”">

38. after: click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Let go”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as file turns text into a .txt file: the final screen">
