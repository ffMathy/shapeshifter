# HistoryRow · files

✅ **Holds.** The notes.txt row shows one file icon in its tile, "notes.txt", and below it a folder icon and "files". The row for both files has two file icons side by side in its tile and says "2 items · notes.txt, report.pdf".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: files
Given "notes.txt" alone was copied from the folder "files"
Then its tile is the file's system icon, its row says "notes.txt" and, below, a folder icon and "files"
Given "notes.txt" and "report.pdf" were copied together
Then its tile shows the two files' icons side by side and its row says "2 items · notes.txt, report.pdf"
```

**Test data**

- chose “Copy files” in “Tool to run”
- typed “notes.txt” into “File names of the files folder, or full…”
- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “some notes” into “Contents”
- typed “report.pdf” into “File name”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy files with no window active” in “Tool to run”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “notes.txt report.pdf” into “File names of the files folder, or full…”
- files "notes.txt" (contents "some notes") and "report.pdf" saved in the folder "files"
- Shapeshifter restarted with an empty history (Linux look)
- "notes.txt" alone copied with no window active
- "notes.txt" and "report.pdf" copied together with no window active

**Steps** (44)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt” into “File names of the files folder, or full…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save a file” in “Tool to run”">

6. after: type “notes.txt” into “File name”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “notes.txt” into “File name”">

7. after: type “some notes” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “some notes” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “report.pdf” into “File name”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “report.pdf” into “File name”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Copy files” in “Tool to run”">

12. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “notes.txt” into “File names of the files folder, or full…”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Hold down”">

19. after: click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Hold down”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: choose “Copy files with no window active” in “Tool to run”<br>
   <img src="step-21.png" width="512" alt="step 21: after: choose “Copy files with no window active” in “Tool to run”">

22. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “notes.txt” into “File names of the files folder, or full…”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.8 s after click “Hold down”">

25. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Hold down”">

26. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.3 s after click “Hold down”">

27. 👁 watched, click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, click “Let go”">

28. after: click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Hold down”">

29. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-29.png" width="512" alt="step 29: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

31. after: choose “Copy files with no window active” in “Tool to run”<br>
   <img src="step-31.png" width="512" alt="step 31: after: choose “Copy files with no window active” in “Tool to run”">

32. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “notes.txt” into “File names of the files folder, or full…”">

33. after: click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Run tool”">

34. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.8 s after click “Hold down”">

35. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.5 s after click “Hold down”">

36. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.3 s after click “Hold down”">

37. 👁 watched, click “Let go”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, click “Let go”">

38. after: click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Hold down”">

39. after: type “notes.txt report.pdf” into “File names of the files folder, or full…”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “notes.txt report.pdf” into “File names of the files folder, or full…”">

40. after: click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Run tool”">

41. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.8 s after click “Hold down”">

42. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.5 s after click “Hold down”">

43. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 2.3 s after click “Hold down”">

44. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="files: the final screen">
