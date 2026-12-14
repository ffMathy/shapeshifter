# FileActions · several files offer the same as one file, with Paste paths

✅ **Holds.** With the two copied files' item selected, Shapeshifter's Actions list shows exactly "Paste", "Paste paths", "Paste as compressed file", "Show in file manager", "Pin to clipboard", as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: several files offer the same as one file, with Paste paths
Given two files were copied together
When the user opens their actions
Then they are "Paste", "Paste paths", "Paste as compressed file", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Copy files” in “Tool to run”
- typed “notes.txt report.txt” into “File names of the files folder, or full…”
- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “Some notes” into “Contents”
- typed “report.txt” into “File name”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- two text files, notes.txt and report.txt, saved and then copied together as one clipboard item

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: type “notes.txt report.txt” into “File names of the files folder, or full…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt report.txt” into “File names of the files folder, or full…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save a file” in “Tool to run”">

6. after: type “notes.txt” into “File name”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “notes.txt” into “File name”">

7. after: type “Some notes” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Some notes” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “report.txt” into “File name”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “report.txt” into “File name”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Copy files” in “Tool to run”">

12. after: type “notes.txt report.txt” into “File names of the files folder, or full…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “notes.txt report.txt” into “File names of the files folder, or full…”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: click “Text field of Avalonia Application”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Text field of Avalonia Application”">

17. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Hold down”">

19. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.1 s after click “Hold down”">

20. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="several files offer the same as one file, with Paste paths: the final screen">
