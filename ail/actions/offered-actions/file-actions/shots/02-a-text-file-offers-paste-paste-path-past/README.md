# FileActions · a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin

✅ **Holds.** With ctrl+v held, the history shows notes.txt. After pressing → its Actions list reads, in order: "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard". These are exactly the seven actions the scenario names.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin
Given one text file was copied in a file manager
When the user opens its actions
Then they are "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “Some notes for the test.” into “Contents”
- chose “Copy files” in “Tool to run”
- typed “notes.txt” into “File names of the files folder, or full…”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”
- chose “Read the clipboard” in “Tool to run”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a text file notes.txt containing "Some notes for the test.", saved and then copied as a file

**Steps** (68)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a file” in “Tool to run”">

3. after: type “notes.txt” into “File name”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt” into “File name”">

4. after: type “Some notes for the test.” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Some notes for the test.” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy files” in “Tool to run”">

7. after: type “notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “notes.txt” into “File names of the files folder, or full…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Text field of Avalonia Application”">

10. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “v” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Let go”">

15. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Let go”">

16. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Let go”">

17. 👁 watched, type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, type “ctrl” into “Keys to hold, such as ctrl+v”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Let go”">

20. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Let go”">

21. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Let go”">

22. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Let go”">

23. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.5 s after click “Let go”">

24. 👁 watched, choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, choose “Play a timed key sequence” in “Tool to run”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: type “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”">

27. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.8 s after click “Run tool”">

28. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Run tool”">

29. 👁 watched, 2.2 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.2 s after click “Run tool”">

30. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.9 s after click “Run tool”">

31. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3.5 s after click “Run tool”">

32. 👁 watched, 4.3 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 4.3 s after click “Run tool”">

33. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 5 s after click “Run tool”">

34. 👁 watched, 5.7 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 5.7 s after click “Run tool”">

35. 👁 watched, 6.3 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 6.3 s after click “Run tool”">

36. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 7.1 s after click “Run tool”">

37. after: click “Run tool”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Run tool”">

38. after: type “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”">

39. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 0.8 s after click “Run tool”">

40. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.5 s after click “Run tool”">

41. 👁 watched, 2.2 s after click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 2.2 s after click “Run tool”">

42. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 2.9 s after click “Run tool”">

43. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 3.6 s after click “Run tool”">

44. 👁 watched, 4.3 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 4.3 s after click “Run tool”">

45. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 5 s after click “Run tool”">

46. 👁 watched, 5.7 s after click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 5.7 s after click “Run tool”">

47. 👁 watched, 6.4 s after click “Run tool”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 6.4 s after click “Run tool”">

48. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 7.1 s after click “Run tool”">

49. after: click “Run tool”<br>
   <img src="step-49.png" width="512" alt="step 49: after: click “Run tool”">

50. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-50.png" width="512" alt="step 50: after: choose “Read the clipboard” in “Tool to run”">

51. after: click “Run tool”<br>
   <img src="step-51.png" width="512" alt="step 51: after: click “Run tool”">

52. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-52.png" width="512" alt="step 52: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

53. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 0.5 s after click “Run tool”">

54. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1.1 s after click “Run tool”">

55. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 1.5 s after click “Run tool”">

56. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 2.1 s after click “Run tool”">

57. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 2.6 s after click “Run tool”">

58. 👁 watched, click “Text field of Avalonia Application”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, click “Text field of Avalonia Application”">

59. after: click “Run tool”<br>
   <img src="step-59.png" width="512" alt="step 59: after: click “Run tool”">

60. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-60.png" width="512" alt="step 60: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

61. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 0.6 s after click “Hold down”">

62. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 1.1 s after click “Hold down”">

63. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 1.6 s after click “Hold down”">

64. after: click “Hold down”<br>
   <img src="step-64.png" width="512" alt="step 64: after: click “Hold down”">

65. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-65.png" width="512" alt="step 65: after: type “right” into “Keys to hold, such as ctrl+v”">

66. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 0.6 s after click “Tap”">

67. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 1.1 s after click “Tap”">

68. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 1.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin: the final screen">
