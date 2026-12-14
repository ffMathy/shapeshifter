# WhatSearchFinds · a copied file is found by its path and by the word file

✅ **Holds.** After searching "file report" in the picker and tapping Enter, the picker closed (a search that finds nothing keeps it open). Read the clipboard then showed "Formats: TARGETS MULTIPLE text/uri-list · File: …/files/report.txt (report.txt, 16 bytes) · Contents: Quarterly report", so the copied file is back on the clipboard. The file was also the most recent copy, so this doesn't fully show the search chose it over other items.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copied file is found by its path and by the word file
Given a file "report.txt" was copied in another app
When the user searches for "file report" and taps Enter
Then that file is back on the clipboard
```

**Test data**

- chose “Copy files” in “Tool to run”
- chose “Save a file” in “Tool to run”
- typed “report.txt” into “File name”
- typed “Quarterly report” into “Contents”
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

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a file” in “Tool to run”">

4. after: type “report.txt” into “File name”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “report.txt” into “File name”">

5. after: type “Quarterly report” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Quarterly report” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy files” in “Tool to run”">

8. after: type “report.txt” into “File names of the files folder, or full…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “report.txt” into “File names of the files folder, or full…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tray icon”">

11. after: click “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Text field of Avalonia Application”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “Hold down”">

14. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Hold down”">

15. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “space” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “s” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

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
