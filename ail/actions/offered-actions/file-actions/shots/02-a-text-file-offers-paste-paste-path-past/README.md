# FileActions · a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin

✅ **Holds.** With notes.txt copied as a file and Ctrl+V held, the Shapeshifter history shows the notes.txt item and its Actions panel. The panel lists, in order: "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard". This matches the Then exactly.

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
- typed “Hello from notes” into “Contents”
- chose “Copy files” in “Tool to run”
- typed “notes.txt” into “File names, separated by spaces”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a text file notes.txt containing "Hello from notes", copied as a file with the desktop's Copy files tool

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a file” in “Tool to run”">

3. after: type “notes.txt” into “File name”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt” into “File name”">

4. after: type “Hello from notes” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Hello from notes” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy files” in “Tool to run”">

7. after: type “notes.txt” into “File names, separated by spaces”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “notes.txt” into “File names, separated by spaces”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Hold down”">

12. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Hold down”">

13. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: wait 1 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 1 s">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Hold down”">

19. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.1 s after click “Hold down”">

20. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.6 s after click “Hold down”">

21. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin: the final screen">
