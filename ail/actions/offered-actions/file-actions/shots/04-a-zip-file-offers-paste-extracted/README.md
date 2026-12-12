# FileActions · a .zip file offers Paste extracted

✅ **Holds.** With archive.zip copied in the file manager and its actions opened (→ while holding Ctrl+V), the Actions list shows "Paste", "Paste path", "Paste as compressed file", "Paste extracted", "Upload and paste link", "Show in file manager", "Pin to clipboard", which matches the scenario exactly.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a .zip file offers Paste extracted
Given one .zip file was copied in a file manager
When the user opens its actions
Then they are "Paste", "Paste path", "Paste as compressed file", "Paste extracted", "Upload and paste link", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Zip files” in “Tool to run”
- typed “archive.zip” into “Zip file name”
- typed “notes.txt” into “File names, separated by spaces”
- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “hello notes” into “Contents”
- chose “Copy files” in “Tool to run”
- typed “archive.zip” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a text file notes.txt with contents "hello notes"
- archive.zip, a .zip holding notes.txt, copied as a file

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Zip files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Zip files” in “Tool to run”">

3. after: type “archive.zip” into “Zip file name”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “archive.zip” into “Zip file name”">

4. after: type “notes.txt” into “File names, separated by spaces”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “notes.txt” into “File names, separated by spaces”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Save a file” in “Tool to run”">

7. after: type “notes.txt” into “File name”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “notes.txt” into “File name”">

8. after: type “hello notes” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “hello notes” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: choose “Zip files” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Zip files” in “Tool to run”">

11. after: type “archive.zip” into “Zip file name”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “archive.zip” into “Zip file name”">

12. after: type “notes.txt” into “File names, separated by spaces”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “notes.txt” into “File names, separated by spaces”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Copy files” in “Tool to run”">

15. after: type “archive.zip” into “File names of the files folder, or full…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “archive.zip” into “File names of the files folder, or full…”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tray icon”">

18. after: click “Text field of Avalonia Application”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Text field of Avalonia Application”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Hold down”">

21. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Hold down”">

22. 👁 watched, click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, click “Let go”">

23. after: click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Hold down”">

24. after: click “Text field of Avalonia Application”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Text field of Avalonia Application”">

25. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Hold down”">

26. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Hold down”">

27. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after click “Hold down”">

28. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

29. after: click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Hold down”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a .zip file offers Paste extracted: the final screen">
