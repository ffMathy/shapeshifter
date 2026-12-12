# FileActions · a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin

✅ **Holds.** Holding Ctrl+V opened the history with notes.txt selected. Its Actions list shows exactly "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard", which matches the scenario.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin
Given one text file was copied in a file manager
When the user opens its actions
Then they are "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “Shopping list: milk, eggs” into “Contents”
- chose “Copy files” in “Tool to run”
- typed “notes.txt” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a text file notes.txt with contents "Shopping list: milk, eggs", copied as a file with the Copy files desktop tool

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a file” in “Tool to run”">

3. after: type “notes.txt” into “File name”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt” into “File name”">

4. after: type “Shopping list: milk, eggs” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Shopping list: milk, eggs” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy files” in “Tool to run”">

7. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “notes.txt” into “File names of the files folder, or full…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: click “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Text field of Avalonia Application”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin: the final screen">
