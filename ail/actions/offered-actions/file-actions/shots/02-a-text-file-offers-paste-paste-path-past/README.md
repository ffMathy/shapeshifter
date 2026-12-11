# FileActions · a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin

✅ **Holds.** With notes.txt (copied in Shapeshifter E2E Target) as the top history item and its actions opened with →, the Actions list reads "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard". That is exactly the seven the scenario names, in that order, with nothing else.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin
Given one text file was copied in a file manager
When the user opens its actions
Then they are "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Copy files” in “Tool to run”
- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “Shopping list: milk, eggs” into “Contents”
- typed “notes.txt” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a text file notes.txt containing "Shopping list: milk, eggs", saved with the Save a file tool and then copied as a file with Copy files

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a file” in “Tool to run”">

4. after: type “notes.txt” into “File name”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “notes.txt” into “File name”">

5. after: type “Shopping list: milk, eggs” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Shopping list: milk, eggs” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy files” in “Tool to run”">

8. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “notes.txt” into “File names of the files folder, or full…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tray icon”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin: the final screen">
