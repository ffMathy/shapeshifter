# HistoryRow · files

✅ **Holds.** In the picker, the row for notes.txt copied alone has a file icon tile and says "notes.txt", with a folder icon and "files" below. The row for the two files copied together shows two file icons side by side in its tile and says "2 items · notes.txt, report.pdf".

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
- chose “Save a file in a folder” in “Tool to run”
- typed “/tmp/files” into “Folder, such as /tmp/files”
- typed “notes.txt” into “File name”
- typed “some notes” into “Contents”
- typed “/tmp/files/notes.txt” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy files with no window active” in “Tool to run”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “report.pdf” into “File name”
- typed “report” into “Contents”
- typed “/tmp/files/notes.txt /tmp/files/report.…” into “File names of the files folder, or full…”
- /tmp/files/notes.txt saved with the contents "some notes"
- /tmp/files/report.pdf saved with the contents "report"
- notes.txt copied alone with no window active, after restarting Shapeshifter
- notes.txt and report.pdf copied together with no window active

**Steps** (56)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt” into “File names of the files folder, or full…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Save a file in a folder” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save a file in a folder” in “Tool to run”">

6. after: type “/tmp/files” into “Folder, such as /tmp/files”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “/tmp/files” into “Folder, such as /tmp/files”">

7. after: type “notes.txt” into “File name”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “notes.txt” into “File name”">

8. after: type “some notes” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “some notes” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Copy files” in “Tool to run”">

11. after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Hold down”">

15. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Hold down”">

16. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Hold down”">

17. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after click “Hold down”">

18. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.6 s after click “Hold down”">

19. 👁 watched, click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, click “Let go”">

20. after: click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Hold down”">

21. after: choose “Copy files with no window active” in “Tool to run”<br>
   <img src="step-21.png" width="512" alt="step 21: after: choose “Copy files with no window active” in “Tool to run”">

22. after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.6 s after click “Hold down”">

25. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.1 s after click “Hold down”">

26. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Hold down”">

27. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.1 s after click “Hold down”">

28. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.6 s after click “Hold down”">

29. 👁 watched, click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, click “Let go”">

30. after: click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Hold down”">

31. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-31.png" width="512" alt="step 31: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

32. after: click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Run tool”">

33. after: choose “Copy files with no window active” in “Tool to run”<br>
   <img src="step-33.png" width="512" alt="step 33: after: choose “Copy files with no window active” in “Tool to run”">

34. after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”">

35. after: click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Run tool”">

36. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.6 s after click “Hold down”">

37. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1 s after click “Hold down”">

38. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.5 s after click “Hold down”">

39. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 2.1 s after click “Hold down”">

40. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2.6 s after click “Hold down”">

41. 👁 watched, click “Let go”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, click “Let go”">

42. after: click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Hold down”">

43. after: choose “Save a file in a folder” in “Tool to run”<br>
   <img src="step-43.png" width="512" alt="step 43: after: choose “Save a file in a folder” in “Tool to run”">

44. after: type “/tmp/files” into “Folder, such as /tmp/files”<br>
   <img src="step-44.png" width="512" alt="step 44: after: type “/tmp/files” into “Folder, such as /tmp/files”">

45. after: type “report.pdf” into “File name”<br>
   <img src="step-45.png" width="512" alt="step 45: after: type “report.pdf” into “File name”">

46. after: type “report” into “Contents”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “report” into “Contents”">

47. after: click “Run tool”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Run tool”">

48. after: choose “Copy files with no window active” in “Tool to run”<br>
   <img src="step-48.png" width="512" alt="step 48: after: choose “Copy files with no window active” in “Tool to run”">

49. after: type “/tmp/files/notes.txt /tmp/files/report.…” into “File names of the files folder, or full…”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “/tmp/files/notes.txt /tmp/files/report.…” into “File names of the files folder, or full…”">

50. after: click “Run tool”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Run tool”">

51. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 0.6 s after click “Hold down”">

52. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1.1 s after click “Hold down”">

53. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1.6 s after click “Hold down”">

54. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 2.1 s after click “Hold down”">

55. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 2.5 s after click “Hold down”">

56. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="files: the final screen">
