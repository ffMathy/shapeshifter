# ChangeSettings · a longer delay keeps the history hidden for longer

❌ **Does not hold.** not decided after 60 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a longer delay keeps the history hidden for longer
Given the user types 1500 as the delay before the history appears
When the user holds Ctrl and V for one second
Then the history has not appeared yet
When the user keeps holding them for another half second
Then the history appears
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “1500” into “Text field of Shapeshifter”
- typed “1500” into “Delay before the history appears, in mi…”
- typed “1500”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “1” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 2200, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”

**Steps** (79)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “300”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “300”">

5. after: type “1500” into “Text field of Shapeshifter”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “1500” into “Text field of Shapeshifter”">

6. after: press Tab on “Text field of Shapeshifter”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press Tab on “Text field of Shapeshifter”">

7. after: press Tab on “Delay before the history appears, in mi…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Tab on “Delay before the history appears, in mi…”">

8. after: type “1500” into “Delay before the history appears, in mi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “1500” into “Delay before the history appears, in mi…”">

9. after: type “1500”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “1500”">

10. after: press Tab on “Delay before the history appears, in mi…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Tab on “Delay before the history appears, in mi…”">

11. after: press Control+a on “Delay before the history appears, in mi…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Control+a on “Delay before the history appears, in mi…”">

12. after: type “1500”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “1500”">

13. after: type “1500”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “1500”">

14. after: press Tab on “Delay before the history appears, in mi…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press Tab on “Delay before the history appears, in mi…”">

15. after: click<br>
   <img src="step-15.png" width="512" alt="step 15: after: click">

16. after: type “1500”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “1500”">

17. after: press Tab on “Delay before the history appears, in mi…”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Tab on “Delay before the history appears, in mi…”">

18. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: press ArrowUp on “Delay before the history appears, in mi…”">

19. after: click “+”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “+”">

20. after: click<br>
   <img src="step-20.png" width="512" alt="step 20: after: click">

21. after: click<br>
   <img src="step-21.png" width="512" alt="step 21: after: click">

22. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “1” into “Keys to hold, such as ctrl+v”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. after: press Home on “Delay before the history appears, in mi…”<br>
   <img src="step-26.png" width="512" alt="step 26: after: press Home on “Delay before the history appears, in mi…”">

27. after: press Delete on “Delay before the history appears, in mi…”<br>
   <img src="step-27.png" width="512" alt="step 27: after: press Delete on “Delay before the history appears, in mi…”">

28. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-28.png" width="512" alt="step 28: after: press ArrowUp on “Delay before the history appears, in mi…”">

29. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-29.png" width="512" alt="step 29: after: press ArrowUp on “Delay before the history appears, in mi…”">

30. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-30.png" width="512" alt="step 30: after: press ArrowUp on “Delay before the history appears, in mi…”">

31. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-31.png" width="512" alt="step 31: after: press ArrowUp on “Delay before the history appears, in mi…”">

32. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-32.png" width="512" alt="step 32: after: press ArrowUp on “Delay before the history appears, in mi…”">

33. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-33.png" width="512" alt="step 33: after: press ArrowUp on “Delay before the history appears, in mi…”">

34. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-34.png" width="512" alt="step 34: after: press ArrowUp on “Delay before the history appears, in mi…”">

35. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-35.png" width="512" alt="step 35: after: press ArrowUp on “Delay before the history appears, in mi…”">

36. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-36.png" width="512" alt="step 36: after: press ArrowUp on “Delay before the history appears, in mi…”">

37. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-37.png" width="512" alt="step 37: after: press ArrowUp on “Delay before the history appears, in mi…”">

38. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-38.png" width="512" alt="step 38: after: press ArrowUp on “Delay before the history appears, in mi…”">

39. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-39.png" width="512" alt="step 39: after: press ArrowUp on “Delay before the history appears, in mi…”">

40. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-40.png" width="512" alt="step 40: after: press ArrowUp on “Delay before the history appears, in mi…”">

41. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-41.png" width="512" alt="step 41: after: press ArrowUp on “Delay before the history appears, in mi…”">

42. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-42.png" width="512" alt="step 42: after: press ArrowUp on “Delay before the history appears, in mi…”">

43. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-43.png" width="512" alt="step 43: after: press ArrowUp on “Delay before the history appears, in mi…”">

44. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-44.png" width="512" alt="step 44: after: press ArrowUp on “Delay before the history appears, in mi…”">

45. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-45.png" width="512" alt="step 45: after: press ArrowUp on “Delay before the history appears, in mi…”">

46. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-46.png" width="512" alt="step 46: after: press ArrowUp on “Delay before the history appears, in mi…”">

47. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-47.png" width="512" alt="step 47: after: press ArrowUp on “Delay before the history appears, in mi…”">

48. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-48.png" width="512" alt="step 48: after: press ArrowUp on “Delay before the history appears, in mi…”">

49. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-49.png" width="512" alt="step 49: after: press ArrowUp on “Delay before the history appears, in mi…”">

50. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-50.png" width="512" alt="step 50: after: press ArrowUp on “Delay before the history appears, in mi…”">

51. after: press ArrowUp on “Delay before the history appears, in mi…”<br>
   <img src="step-51.png" width="512" alt="step 51: after: press ArrowUp on “Delay before the history appears, in mi…”">

52. after: click<br>
   <img src="step-52.png" width="512" alt="step 52: after: click">

53. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-53.png" width="512" alt="step 53: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

54. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 0.3 s after click “Hold down”">

55. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 0.6 s after click “Hold down”">

56. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 0.8 s after click “Hold down”">

57. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 1.1 s after click “Hold down”">

58. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 1.3 s after click “Hold down”">

59. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1.6 s after click “Hold down”">

60. 👁 watched, 1.8 s after click “Hold down”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.8 s after click “Hold down”">

61. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 2.1 s after click “Hold down”">

62. after: click “Hold down”<br>
   <img src="step-62.png" width="512" alt="step 62: after: click “Hold down”">

63. after: click “Let go”<br>
   <img src="step-63.png" width="512" alt="step 63: after: click “Let go”">

64. after: click “Text field of Avalonia Application”<br>
   <img src="step-64.png" width="512" alt="step 64: after: click “Text field of Avalonia Application”">

65. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 0.3 s after click “Hold down”">

66. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 0.5 s after click “Hold down”">

67. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 0.8 s after click “Hold down”">

68. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 1 s after click “Hold down”">

69. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 1.3 s after click “Hold down”">

70. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 1.6 s after click “Hold down”">

71. 👁 watched, 1.8 s after click “Hold down”<br>
   <img src="step-71.png" width="512" alt="step 71: 👁 watched, 1.8 s after click “Hold down”">

72. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, 2.1 s after click “Hold down”">

73. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 2.3 s after click “Hold down”">

74. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 2.5 s after click “Hold down”">

75. 👁 watched, 2.8 s after click “Hold down”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 2.8 s after click “Hold down”">

76. 👁 watched, click “Let go”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, click “Let go”">

77. after: click “Hold down”<br>
   <img src="step-77.png" width="512" alt="step 77: after: click “Hold down”">

78. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-78.png" width="512" alt="step 78: after: choose “Play a timed key sequence” in “Tool to run”">

79. after: type “ctrl down, v down, wait 2200, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-79.png" width="512" alt="step 79: after: type “ctrl down, v down, wait 2200, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”">

**The screen it ended on**, after: click “Text field of Avalonia Application”

<img src="final.png" width="512" alt="a longer delay keeps the history hidden for longer: the final screen">
