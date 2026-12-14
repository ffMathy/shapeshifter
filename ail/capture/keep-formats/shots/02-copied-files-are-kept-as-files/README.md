# KeepFormats · copied files are kept as files

✅ **Holds.** After "plain after file" was copied and report.txt was picked from the history and pasted, reading the clipboard shows "Formats: TARGETS MULTIPLE text/uri-list · File: …/report.txt (report.txt, 16 bytes) · Contents: quarterly report". The file is offered as a file again (a uri-list), not as the text copied after it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copied files are kept as files
Given a file manager copied the file "report.txt"
And some text was copied after it
When the user picks the file from the history and pastes it
Then the clipboard offers that file as a file again
```

**Test data**

- chose “Copy files” in “Tool to run”
- typed “report.txt” into “File names of the files folder, or full…”
- chose “Save a file” in “Tool to run”
- typed “report.txt” into “File name”
- typed “quarterly report” into “Contents”
- chose “Copy text” in “Tool to run”
- typed “plain after file” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- a file report.txt holding "quarterly report", copied as a file
- the text "plain after file", copied after it

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: type “report.txt” into “File names of the files folder, or full…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “report.txt” into “File names of the files folder, or full…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save a file” in “Tool to run”">

6. after: type “report.txt” into “File name”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “report.txt” into “File name”">

7. after: type “quarterly report” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “quarterly report” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Copy files” in “Tool to run”">

10. after: type “report.txt” into “File names of the files folder, or full…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “report.txt” into “File names of the files folder, or full…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Copy text” in “Tool to run”">

13. after: type “plain after file” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “plain after file” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Hold down”">

20. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Hold down”">

21. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Hold down”">

22. after: click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Hold down”">

23. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “down” into “Keys to hold, such as ctrl+v”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

27. after: click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Let go”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-29.png" width="512" alt="step 29: after: choose “Read the clipboard” in “Tool to run”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="copied files are kept as files: the final screen">
