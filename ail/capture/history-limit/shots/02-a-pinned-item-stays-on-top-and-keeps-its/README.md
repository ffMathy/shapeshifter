# HistoryLimit · a pinned item stays on top and keeps its place

✅ **Holds.** Holding Ctrl+V opened the picker on "newest", and Up from there chose "pinned", the top item with the pin icon. A quick release put "newest" in the target field. After "pinned" was copied again (toast "Already in your history"), the picker still shows "pinned" on top, with the history below starting "newest", "newer", then "filler".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a pinned item stays on top and keeps its place
Given "filler" and then "pinned" were copied, and "pinned" was pinned
And "newer" and then "newest" were copied after it
When the user holds Ctrl+V
Then the picker starts on "newest", and a quick release pastes it
And Up from there chooses "pinned", above it
When "pinned" is copied again
Then it stays on top and the history below it starts "newest", "newer"
```

**Test data**

- typed “filler” into “Text”
- typed “pinned” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “newer” into “Text”
- typed “newest” into “Text”
- chose “Read the clipboard” in “Tool to run”
- typed “x” into “Keys to hold, such as ctrl+v”
- typed “alt+F4” into “Keys to hold, such as ctrl+v”
- chose “Copy text” in “Tool to run”
- copied "filler" then "pinned", and pinned "pinned" with the picker's "Pin to clipboard" action
- copied "newer" then "newest" after it
- copied "pinned" again at the end

**Steps** (70)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “filler” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “filler” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “pinned” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “pinned” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. after: click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Hold down”">

9. after: click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Let go”">

10. after: click “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Text field of Avalonia Application”">

11. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Hold down”">

12. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.9 s after click “Hold down”">

13. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.3 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: press ArrowRight<br>
   <img src="step-15.png" width="512" alt="step 15: after: press ArrowRight">

16. after: press ArrowDown<br>
   <img src="step-16.png" width="512" alt="step 16: after: press ArrowDown">

17. after: press ArrowDown<br>
   <img src="step-17.png" width="512" alt="step 17: after: press ArrowDown">

18. after: press ArrowDown<br>
   <img src="step-18.png" width="512" alt="step 18: after: press ArrowDown">

19. after: press ArrowDown<br>
   <img src="step-19.png" width="512" alt="step 19: after: press ArrowDown">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “newer” into “Text”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “newer” into “Text”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. after: type “newest” into “Text”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “newest” into “Text”">

24. after: click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Run tool”">

25. after: click “Text field of Avalonia Application”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Text field of Avalonia Application”">

26. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.5 s after click “Hold down”">

27. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.1 s after click “Hold down”">

28. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.6 s after click “Hold down”">

29. after: click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Hold down”">

30. after: press ArrowUp on “Text field of Avalonia Application”<br>
   <img src="step-30.png" width="512" alt="step 30: after: press ArrowUp on “Text field of Avalonia Application”">

31. after: press Escape<br>
   <img src="step-31.png" width="512" alt="step 31: after: press Escape">

32. after: click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Let go”">

33. after: click “Text field of Avalonia Application”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Text field of Avalonia Application”">

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

35. after: wait 1 s<br>
   <img src="step-35.png" width="512" alt="step 35: after: wait 1 s">

36. after: click “Text field of Avalonia Application”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Text field of Avalonia Application”">

37. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.6 s after click “Tap”">

38. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.1 s after click “Tap”">

39. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.6 s after click “Tap”">

40. after: click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Tap”">

41. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-41.png" width="512" alt="step 41: after: choose “Read the clipboard” in “Tool to run”">

42. after: click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Run tool”">

43. after: click “Text field of Avalonia Application”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Text field of Avalonia Application”">

44. after: click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Hold down”">

45. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 0.5 s after click “Let go”">

46. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1.1 s after click “Let go”">

47. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1.6 s after click “Let go”">

48. after: click “Let go”<br>
   <img src="step-48.png" width="512" alt="step 48: after: click “Let go”">

49. after: type “x” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “x” into “Keys to hold, such as ctrl+v”">

50. after: click “Text field of Avalonia Application”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Text field of Avalonia Application”">

51. after: click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: after: click “Tap”">

52. after: click “Shapeshifter”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Shapeshifter”">

53. after: click “History”<br>
   <img src="step-53.png" width="512" alt="step 53: after: click “History”">

54. after: click “Text field of Shapeshifter”<br>
   <img src="step-54.png" width="512" alt="step 54: after: click “Text field of Shapeshifter”">

55. after: type “alt+F4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-55.png" width="512" alt="step 55: after: type “alt+F4” into “Keys to hold, such as ctrl+v”">

56. after: click “Tap”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Tap”">

57. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

58. after: click “Text field of Avalonia Application”<br>
   <img src="step-58.png" width="512" alt="step 58: after: click “Text field of Avalonia Application”">

59. after: click “Hold down”<br>
   <img src="step-59.png" width="512" alt="step 59: after: click “Hold down”">

60. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 0.5 s after click “Let go”">

61. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 1 s after click “Let go”">

62. 👁 watched, choose “Copy text” in “Tool to run”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, choose “Copy text” in “Tool to run”">

63. after: click “Let go”<br>
   <img src="step-63.png" width="512" alt="step 63: after: click “Let go”">

64. after: type “pinned” into “Text”<br>
   <img src="step-64.png" width="512" alt="step 64: after: type “pinned” into “Text”">

65. after: click “Run tool”<br>
   <img src="step-65.png" width="512" alt="step 65: after: click “Run tool”">

66. after: click “Text field of Avalonia Application”<br>
   <img src="step-66.png" width="512" alt="step 66: after: click “Text field of Avalonia Application”">

67. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 0.6 s after click “Hold down”">

68. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 1.1 s after click “Hold down”">

69. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 1.6 s after click “Hold down”">

70. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item stays on top and keeps its place: the final screen">
