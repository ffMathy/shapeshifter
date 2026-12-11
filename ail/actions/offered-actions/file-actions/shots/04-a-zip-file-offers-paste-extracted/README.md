# FileActions · a .zip file offers Paste extracted

✅ **Holds.** With archive.zip selected in the Shapeshifter history, the Actions list shows "Paste", "Paste path", "Paste as compressed file", "Paste extracted", "Upload and paste link", "Show in file manager", "Pin to clipboard". That is exactly the scenario's list, in order.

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
- typed “archive.zip” into “File names, separated by spaces”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a text file notes.txt containing "Some notes for the archive."
- a zip file archive.zip containing notes.txt
- archive.zip copied as a file to the clipboard

**Steps** (25)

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

15. after: type “archive.zip” into “File names, separated by spaces”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “archive.zip” into “File names, separated by spaces”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: click “Tray icon”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tray icon”">

21. after: click “Text field of Avalonia Application”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Text field of Avalonia Application”">

22. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.6 s after click “Hold down”">

24. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Hold down”">

25. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a .zip file offers Paste extracted: the final screen">
