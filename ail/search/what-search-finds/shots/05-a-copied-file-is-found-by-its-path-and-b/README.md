# WhatSearchFinds · a copied file is found by its path and by the word file

✅ **Holds.** After searching "file report" in the picker and pressing Enter, the picker closed. Reading the clipboard shows "Formats: TARGETS MULTIPLE text/uri-list · File: …/files/report.txt (report.txt, 16 bytes) · Contents: Quarterly report", so report.txt is on the clipboard as a file. Caveat: nothing else was copied after the file, so the clipboard already held report.txt before the search.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copied file is found by its path and by the word file
Given a file "report.txt" was copied in another app
When the user searches for "file report" and taps Enter
Then that file is back on the clipboard
```

**Test data**

- chose “Save a file” in “Tool to run”
- typed “report.txt” into “File name”
- typed “Quarterly report” into “Contents”
- chose “Copy files” in “Tool to run”
- typed “report.txt” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “file report” into “Text field of Shapeshifter”
- typed “enter” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- a file report.txt containing "Quarterly report", saved and then copied as a file with the desktop tools

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a file” in “Tool to run”">

3. after: type “report.txt” into “File name”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “report.txt” into “File name”">

4. after: type “Quarterly report” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Quarterly report” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy files” in “Tool to run”">

7. after: type “report.txt” into “File names of the files folder, or full…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “report.txt” into “File names of the files folder, or full…”">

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

14. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “space” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “s” into “Keys to hold, such as ctrl+v”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: click “Search everything you copied”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Search everything you copied”">

24. after: type “file report” into “Text field of Shapeshifter”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “file report” into “Text field of Shapeshifter”">

25. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “enter” into “Keys to hold, such as ctrl+v”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-27.png" width="512" alt="step 27: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copied file is found by its path and by the word file: the final screen">
