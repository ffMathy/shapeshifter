# PreviewCard · one file, on Linux

✅ **Holds.** With only notes.txt copied, the picker's preview card shows a file icon and the name "notes.txt". The strip at its bottom shows a folder icon and "/tmp/files".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: one file, on Linux
Given only "notes.txt" was copied, from the folder "/tmp/files"
Then the card shows its icon and "notes.txt", and the strip shows a folder icon and "/tmp/files"
```

**Test data**

- chose “Save a file in a folder” in “Tool to run”
- typed “/tmp/files” into “Folder, such as /tmp/files”
- typed “notes.txt” into “File name”
- typed “Some notes” into “Contents”
- chose “Copy files” in “Tool to run”
- typed “/tmp/files/notes.txt” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Set the screen size” in “Tool to run”
- typed “1600” into “Width in pixels, such as 1000”
- typed “1200” into “Height in pixels, such as 1000”
- a file /tmp/files/notes.txt containing "Some notes", saved with the desktop tools
- that one file copied as a file (Copy files /tmp/files/notes.txt), so it is the only item in the history

**Steps** (42)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a file in a folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a file in a folder” in “Tool to run”">

3. after: type “/tmp/files” into “Folder, such as /tmp/files”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “/tmp/files” into “Folder, such as /tmp/files”">

4. after: type “notes.txt” into “File name”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “notes.txt” into “File name”">

5. after: type “Some notes” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Some notes” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy files” in “Tool to run”">

8. after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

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

15. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.1 s after click “Hold down”">

16. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.6 s after click “Hold down”">

17. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.1 s after click “Hold down”">

18. after: click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Hold down”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Set the screen size” in “Tool to run”">

21. after: type “1600” into “Width in pixels, such as 1000”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “1600” into “Width in pixels, such as 1000”">

22. after: type “1200” into “Height in pixels, such as 1000”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “1200” into “Height in pixels, such as 1000”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: click “Text field of Avalonia Application”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Text field of Avalonia Application”">

25. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

26. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Hold down”">

27. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after click “Hold down”">

28. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.6 s after click “Hold down”">

29. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.1 s after click “Hold down”">

30. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.6 s after click “Hold down”">

31. 👁 watched, click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, click “Let go”">

32. after: click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Hold down”">

33. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-33.png" width="512" alt="step 33: after: choose “Copy files” in “Tool to run”">

34. after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”">

35. after: click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Run tool”">

36. after: click “Text field of Avalonia Application”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Text field of Avalonia Application”">

37. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.5 s after click “Hold down”">

38. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1 s after click “Hold down”">

39. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.6 s after click “Hold down”">

40. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2.1 s after click “Hold down”">

41. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 2.6 s after click “Hold down”">

42. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="one file, on Linux: the final screen">
