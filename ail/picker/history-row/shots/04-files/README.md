# HistoryRow · files

✅ **Holds.** In the picker, the notes.txt row has the file's system icon as its tile, says "notes.txt" and, below it, a folder icon and "files". The next row has the two files' icons side by side as its tile and says "2 items · notes.txt, report.pdf".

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
- typed “Some notes” into “Contents”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy files with no window active” in “Tool to run”
- typed “report.pdf” into “File name”
- typed “Report contents” into “Contents”
- typed “notes.txt report.pdf” into “File names of the files folder, or full…”
- a file notes.txt saved in the files folder, with the text "Some notes"
- a file report.pdf saved in the files folder, with the text "Report contents"
- notes.txt and report.pdf copied together with no window active
- notes.txt copied alone with no window active, after its older history entry was deleted

**Steps** (46)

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

7. after: type “Some notes” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Some notes” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Copy files” in “Tool to run”">

10. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “notes.txt” into “File names of the files folder, or full…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Hold down”">

14. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Hold down”">

15. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after click “Hold down”">

16. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after click “Hold down”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: choose “Copy files with no window active” in “Tool to run”<br>
   <img src="step-19.png" width="512" alt="step 19: after: choose “Copy files with no window active” in “Tool to run”">

20. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “notes.txt” into “File names of the files folder, or full…”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.8 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.3 s after click “Hold down”">

25. 👁 watched, click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, click “Let go”">

26. after: click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Hold down”">

27. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-27.png" width="512" alt="step 27: after: choose “Save a file” in “Tool to run”">

28. after: type “report.pdf” into “File name”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “report.pdf” into “File name”">

29. after: type “Report contents” into “Contents”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “Report contents” into “Contents”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

31. after: choose “Copy files with no window active” in “Tool to run”<br>
   <img src="step-31.png" width="512" alt="step 31: after: choose “Copy files with no window active” in “Tool to run”">

32. after: type “notes.txt report.pdf” into “File names of the files folder, or full…”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “notes.txt report.pdf” into “File names of the files folder, or full…”">

33. after: click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Run tool”">

34. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.8 s after click “Hold down”">

35. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.5 s after click “Hold down”">

36. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.3 s after click “Hold down”">

37. 👁 watched, press ArrowDown on “notes.txt”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, press ArrowDown on “notes.txt”">

38. after: click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Hold down”">

39. after: press Delete on “notes.txt”<br>
   <img src="step-39.png" width="512" alt="step 39: after: press Delete on “notes.txt”">

40. after: click “Let go”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Let go”">

41. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “notes.txt” into “File names of the files folder, or full…”">

42. after: click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Run tool”">

43. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 0.8 s after click “Hold down”">

44. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.5 s after click “Hold down”">

45. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 2.3 s after click “Hold down”">

46. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="files: the final screen">
