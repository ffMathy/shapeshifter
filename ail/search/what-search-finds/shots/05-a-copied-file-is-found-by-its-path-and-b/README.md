# WhatSearchFinds · a copied file is found by its path and by the word file

✅ **Holds.** After searching "file report" in the picker and tapping Enter, reading the clipboard shows "Formats: TARGETS MULTIPLE text/uri-list · File: …/report.txt (report.txt, 16 bytes) · Contents: quarterly report". The copied file is back on the clipboard as a file, replacing the later "sunny day" text.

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
- typed “report.txt” into “File names of the files folder, or full…”
- chose “Save a file” in “Tool to run”
- typed “report.txt” into “File name”
- typed “quarterly report” into “Contents”
- chose “Copy text” in “Tool to run”
- typed “sunny day” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “file report” into “Text field of Shapeshifter”
- typed “enter” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- a file report.txt saved with the contents "quarterly report" and copied as a file
- the text "sunny day" copied afterwards, so the file was no longer the latest item

**Steps** (32)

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

13. after: type “sunny day” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “sunny day” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tray icon”">

16. after: click “Text field of Avalonia Application”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Text field of Avalonia Application”">

17. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Hold down”">

19. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Hold down”">

20. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Hold down”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “space” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

26. after: click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Let go”">

27. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “s” into “Keys to hold, such as ctrl+v”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: type “file report” into “Text field of Shapeshifter”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “file report” into “Text field of Shapeshifter”">

30. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “enter” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-32.png" width="512" alt="step 32: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copied file is found by its path and by the word file: the final screen">
