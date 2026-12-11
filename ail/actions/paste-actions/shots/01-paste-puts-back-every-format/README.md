# PasteActions · Paste puts back every format

✅ **Holds.** After holding Ctrl+V until the picker opened, tapping Down to select "rich" and letting go of Ctrl, the app's text box shows "rich". Reading the clipboard shows Text: rich and HTML: &lt;b&gt;rich&lt;/b&gt;, with both text/plain and text/html formats present, the same as when it was copied.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Paste puts back every format
Given "rich" was copied with formatting, and then "plain"
When the user holds Ctrl+V until the picker appears, taps Down and lets go of Ctrl
Then "rich" is pasted
And the clipboard holds "rich" both as plain text and with its formatting, as when it was copied
```

**Test data**

- chose “Copy text and HTML” in “Tool to run”
- typed “rich” into “Text”
- typed “&lt;b&gt;rich&lt;/b&gt;” into “HTML”
- chose “Copy text” in “Tool to run”
- typed “plain” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "rich" as text with HTML &lt;b&gt;rich&lt;/b&gt;, then copied plain text "plain"

**Steps** (64)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “rich” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “rich” into “Text”">

4. after: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “plain” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “plain” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Text field of Avalonia Application”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Hold down”">

12. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Hold down”">

13. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Hold down”">

14. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Hold down”">

15. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after click “Hold down”">

16. 👁 watched, wait 2 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, wait 2 s">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. 👁 watched, 0.6 s after wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after wait 3 s">

19. 👁 watched, 1 s after wait 3 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after wait 3 s">

20. 👁 watched, 1.5 s after wait 3 s<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after wait 3 s">

21. 👁 watched, 2 s after wait 3 s<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after wait 3 s">

22. 👁 watched, 2.5 s after wait 3 s<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.5 s after wait 3 s">

23. 👁 watched, click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, click “Let go”">

24. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.5 s after click “Let go”">

25. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1 s after click “Let go”">

26. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Let go”">

27. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after click “Let go”">

28. after: wait 3 s<br>
   <img src="step-28.png" width="512" alt="step 28: after: wait 3 s">

29. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-29.png" width="512" alt="step 29: after: choose “Read the clipboard” in “Tool to run”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

31. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-31.png" width="512" alt="step 31: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

32. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.1 s after click “Run tool”">

33. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2.1 s after click “Run tool”">

34. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 3.1 s after click “Run tool”">

35. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 4.1 s after click “Run tool”">

36. after: click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Run tool”">

37. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-37.png" width="512" alt="step 37: after: choose “Copy text and HTML” in “Tool to run”">

38. after: type “rich” into “Text”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “rich” into “Text”">

39. after: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”">

40. after: click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Run tool”">

41. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-41.png" width="512" alt="step 41: after: choose “Copy text” in “Tool to run”">

42. after: type “plain” into “Text”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “plain” into “Text”">

43. after: click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Run tool”">

44. after: click “Text field of Avalonia Application”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Text field of Avalonia Application”">

45. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 0.5 s after click “Hold down”">

46. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1 s after click “Hold down”">

47. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1.5 s after click “Hold down”">

48. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 2.1 s after click “Hold down”">

49. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 2.5 s after click “Hold down”">

50. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 3.1 s after click “Hold down”">

51. 👁 watched, 3.6 s after click “Hold down”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 3.6 s after click “Hold down”">

52. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 4 s after click “Hold down”">

53. after: click “Hold down”<br>
   <img src="step-53.png" width="512" alt="step 53: after: click “Hold down”">

54. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-54.png" width="512" alt="step 54: after: type “down” into “Keys to hold, such as ctrl+v”">

55. after: click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Tap”">

56. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-56.png" width="512" alt="step 56: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

57. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 0.6 s after click “Let go”">

58. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 1 s after click “Let go”">

59. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1.6 s after click “Let go”">

60. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 2 s after click “Let go”">

61. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 2.5 s after click “Let go”">

62. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 3.1 s after click “Let go”">

63. after: click “Let go”<br>
   <img src="step-63.png" width="512" alt="step 63: after: click “Let go”">

64. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-64.png" width="512" alt="step 64: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste puts back every format: the final screen">
