# WhatSearchFinds · a copied file is found by its path and by the word file

✅ **Holds.** After copying "plain note" over the clipboard, I opened the picker, searched "file report" and pressed Enter. Reading the clipboard then shows "Formats: TARGETS MULTIPLE text/uri-list · File: …/state/files/report.txt (report.txt, 16 bytes) · Contents: Quarterly report", so the copied file is back on the clipboard as a file.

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
- typed “report.txt” into “File names, separated by spaces”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “file report” into “Text field of Shapeshifter”
- chose “Read the clipboard” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “plain note” into “Text”
- a file report.txt ("Quarterly report") saved and copied as a file
- then the text "plain note" copied over it

**Steps** (38)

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

7. after: type “report.txt” into “File names, separated by spaces”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “report.txt” into “File names, separated by spaces”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Text field of Avalonia Application”">

10. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “space” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “s” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “file report” into “Text field of Shapeshifter”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “file report” into “Text field of Shapeshifter”">

22. after: press Enter on “Text field of Shapeshifter”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Enter on “Text field of Shapeshifter”">

23. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-23.png" width="512" alt="step 23: after: choose “Read the clipboard” in “Tool to run”">

24. after: click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Run tool”">

25. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-25.png" width="512" alt="step 25: after: choose “Copy text” in “Tool to run”">

26. after: type “plain note” into “Text”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “plain note” into “Text”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

29. after: click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Hold down”">

30. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “space” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

33. after: click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Let go”">

34. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “s” into “Keys to hold, such as ctrl+v”">

35. after: click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tap”">

36. after: type “file report” into “Text field of Shapeshifter”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “file report” into “Text field of Shapeshifter”">

37. after: press Enter on “Text field of Shapeshifter”<br>
   <img src="step-37.png" width="512" alt="step 37: after: press Enter on “Text field of Shapeshifter”">

38. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-38.png" width="512" alt="step 38: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copied file is found by its path and by the word file: the final screen">
