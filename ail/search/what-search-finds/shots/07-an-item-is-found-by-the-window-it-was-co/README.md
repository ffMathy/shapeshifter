# WhatSearchFinds · an item is found by the window it was copied from

✅ **Holds.** After the editor was emptied, I searched for "notes" and tapped Enter. The "notes" window's text field now shows "sunny weather", so it was pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an item is found by the window it was copied from
Given "sunny weather" was copied in a window titled "notes"
When the user searches for "notes" and taps Enter
Then "sunny weather" is pasted
```

**Test data**

- chose “Title the text editor's window” in “Tool to run”
- typed “notes” into “Title, such as album”
- chose “Copy text” in “Tool to run”
- typed “sunny weather” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “notes” into “Text field of Shapeshifter”
- typed “enter” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- chose “Empty the text editor” in “Tool to run”
- the text editor's window titled "notes"
- "sunny weather" copied while that window was active

**Steps** (74)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Title the text editor's window” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Title the text editor's window” in “Tool to run”">

3. after: type “notes” into “Title, such as album”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes” into “Title, such as album”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy text” in “Tool to run”">

6. after: type “sunny weather” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “sunny weather” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: click “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Text field of Avalonia Application”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Hold down”">

16. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Hold down”">

17. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Hold down”">

18. after: click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Hold down”">

19. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “space” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “s” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: type “notes” into “Text field of Shapeshifter”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “notes” into “Text field of Shapeshifter”">

25. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “enter” into “Keys to hold, such as ctrl+v”">

26. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Tap”">

27. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.1 s after click “Tap”">

28. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.6 s after click “Tap”">

29. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.1 s after click “Tap”">

30. after: click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Tap”">

31. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

32. after: click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Let go”">

33. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-33.png" width="512" alt="step 33: after: choose “Empty the text editor” in “Tool to run”">

34. after: click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Run tool”">

35. after: click “Text field of Avalonia Application”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Text field of Avalonia Application”">

36. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

37. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.6 s after click “Hold down”">

38. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1 s after click “Hold down”">

39. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.5 s after click “Hold down”">

40. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2 s after click “Hold down”">

41. after: click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Hold down”">

42. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “space” into “Keys to hold, such as ctrl+v”">

43. after: click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Tap”">

44. after: click “Let go”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Let go”">

45. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-45.png" width="512" alt="step 45: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

46. after: click “Let go”<br>
   <img src="step-46.png" width="512" alt="step 46: after: click “Let go”">

47. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-47.png" width="512" alt="step 47: after: type “s” into “Keys to hold, such as ctrl+v”">

48. after: click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: after: click “Tap”">

49. after: type “notes” into “Text field of Shapeshifter”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “notes” into “Text field of Shapeshifter”">

50. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-50.png" width="512" alt="step 50: after: type “enter” into “Keys to hold, such as ctrl+v”">

51. 👁 watched, 0.8 s after click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 0.8 s after click “Tap”">

52. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1.6 s after click “Tap”">

53. 👁 watched, 2.3 s after click “Tap”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 2.3 s after click “Tap”">

54. 👁 watched, click “Run tool”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, click “Run tool”">

55. after: click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Tap”">

56. after: click “Text field of Avalonia Application”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Text field of Avalonia Application”">

57. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

58. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 0.6 s after click “Hold down”">

59. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1.1 s after click “Hold down”">

60. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.5 s after click “Hold down”">

61. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 2.1 s after click “Hold down”">

62. after: click “Hold down”<br>
   <img src="step-62.png" width="512" alt="step 62: after: click “Hold down”">

63. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-63.png" width="512" alt="step 63: after: type “space” into “Keys to hold, such as ctrl+v”">

64. after: click “Tap”<br>
   <img src="step-64.png" width="512" alt="step 64: after: click “Tap”">

65. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-65.png" width="512" alt="step 65: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

66. after: click “Let go”<br>
   <img src="step-66.png" width="512" alt="step 66: after: click “Let go”">

67. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-67.png" width="512" alt="step 67: after: type “s” into “Keys to hold, such as ctrl+v”">

68. after: click “Tap”<br>
   <img src="step-68.png" width="512" alt="step 68: after: click “Tap”">

69. after: type “notes” into “Text field of Shapeshifter”<br>
   <img src="step-69.png" width="512" alt="step 69: after: type “notes” into “Text field of Shapeshifter”">

70. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-70.png" width="512" alt="step 70: after: type “enter” into “Keys to hold, such as ctrl+v”">

71. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-71.png" width="512" alt="step 71: 👁 watched, 0.6 s after click “Tap”">

72. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, 1 s after click “Tap”">

73. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 1.6 s after click “Tap”">

74. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="an item is found by the window it was copied from: the final screen">
