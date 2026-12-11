# FileActions · several files offer the same as one file, with Paste paths

✅ **Holds.** With the item "2 items · notes.txt, report.txt" chosen, its Actions list shows exactly "Paste", "Paste paths", "Paste as compressed file", "Show in file manager", "Pin to clipboard", in that order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: several files offer the same as one file, with Paste paths
Given two files were copied together
When the user opens their actions
Then they are "Paste", "Paste paths", "Paste as compressed file", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Copy files” in “Tool to run”
- typed “notes.txt report.txt” into “File names, separated by spaces”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “Shopping list: milk, eggs” into “Contents”
- typed “report.txt” into “File name”
- typed “right” into “Keys to hold, such as ctrl+v”
- two text files saved, notes.txt ("Shopping list: milk, eggs") and report.txt, then copied together with the Copy files tool

**Steps** (36)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: type “notes.txt report.txt” into “File names, separated by spaces”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt report.txt” into “File names, separated by spaces”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tray icon”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.9 s after click “Hold down”">

10. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.3 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: click “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Text field of Avalonia Application”">

14. 👁 watched, 0.4 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.4 s after click “Hold down”">

15. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.8 s after click “Hold down”">

16. 👁 watched, 1.2 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.2 s after click “Hold down”">

17. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Hold down”">

18. 👁 watched, click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, click “Let go”">

19. after: click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Hold down”">

20. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Save a file” in “Tool to run”">

21. after: type “notes.txt” into “File name”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “notes.txt” into “File name”">

22. after: type “Shopping list: milk, eggs” into “Contents”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “Shopping list: milk, eggs” into “Contents”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: type “report.txt” into “File name”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “report.txt” into “File name”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “Copy files” in “Tool to run”">

27. after: type “notes.txt report.txt” into “File names, separated by spaces”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “notes.txt report.txt” into “File names, separated by spaces”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

29. after: click “Text field of Avalonia Application”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Text field of Avalonia Application”">

30. 👁 watched, 0.4 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.4 s after click “Hold down”">

31. 👁 watched, 0.7 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.7 s after click “Hold down”">

32. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1 s after click “Hold down”">

33. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.3 s after click “Hold down”">

34. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.6 s after click “Hold down”">

35. after: click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Hold down”">

36. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="several files offer the same as one file, with Paste paths: the final screen">
