# FileActions · a .zip file offers Paste extracted

✅ **Holds.** Holding ctrl+v opened the Shapeshifter window for the copied archive.zip. Its Actions list shows "Paste", "Paste path", "Paste as compressed file", "Paste extracted", "Upload and paste link", "Show in file manager" and "Pin to clipboard". These are exactly the scenario's actions, in its order.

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
- typed “Some notes for the archive.” into “Contents”
- chose “Copy files” in “Tool to run”
- typed “archive.zip” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a text file notes.txt containing "Some notes for the archive."
- archive.zip made from notes.txt, copied as a file with the Copy files tool

**Steps** (22)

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

8. after: type “Some notes for the archive.” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Some notes for the archive.” into “Contents”">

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

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Hold down”">

20. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Hold down”">

21. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Hold down”">

22. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a .zip file offers Paste extracted: the final screen">
