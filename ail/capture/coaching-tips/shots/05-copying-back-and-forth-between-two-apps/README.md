# CoachingTips · copying back and forth between two apps shows a tip

❌ **Does not hold.** not decided after 60 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copying back and forth between two apps shows a tip
Given no tip was shown in the last five minutes
And the user copied something in one app and pasted it with a quick Ctrl+V in another
When, less than 30 seconds after that copy, they copy something new in the first app
Then a tip appears: "Did you know?", "You can copy several things from {first app} first, then hold Ctrl+V in {other app} to pick each one from your history."
```

**Test data**

- chose “Show the text editor” in “Tool to run”
- chose “Open a terminal” in “Tool to run”
- typed “first thing” into “Text field of Avalonia Application”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “ctrl+c” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “second thing” into “Text field of Avalonia Application”
- typed “third thing” into “Text field of Avalonia Application”
- typed “fourth thing” into “Text field of Avalonia Application”
- chose “Copy text” in “Tool to run”
- typed “fifth thing” into “Text field of Avalonia Application”
- typed “sixth thing” into “Text”
- typed “seventh thing” into “Text”
- typed “eighth thing” into “Text”
- typed “ninth thing” into “Text”

**Steps** (86)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Show the text editor” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Show the text editor” in “Tool to run”">

3. after: choose “Open a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Open a terminal” in “Tool to run”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “first thing” into “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “first thing” into “Text field of Avalonia Application”">

6. after: click “first thing”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “first thing”">

7. after: click<br>
   <img src="step-07.png" width="512" alt="step 7: after: click">

8. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: click “Inside XTerm's window: a click here cli…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Inside XTerm's window: a click here cli…”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: type “second thing” into “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “second thing” into “Text field of Avalonia Application”">

16. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Tap”">

20. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Tap”">

21. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Tap”">

22. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 4 s after click “Tap”">

23. 👁 watched, 5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 5 s after click “Tap”">

24. 👁 watched, 6 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 6 s after click “Tap”">

25. 👁 watched, 7 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 7 s after click “Tap”">

26. 👁 watched, type “third thing” into “Text field of Avalonia Application”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, type “third thing” into “Text field of Avalonia Application”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: click “Inside XTerm's window: a click here cli…”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Inside XTerm's window: a click here cli…”">

33. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

35. after: type “fourth thing” into “Text field of Avalonia Application”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “fourth thing” into “Text field of Avalonia Application”">

36. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

37. after: click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Tap”">

38. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

39. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1 s after click “Tap”">

40. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2 s after click “Tap”">

41. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 3 s after click “Tap”">

42. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 4 s after click “Tap”">

43. 👁 watched, 5 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 5 s after click “Tap”">

44. 👁 watched, 6 s after click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 6 s after click “Tap”">

45. 👁 watched, 7 s after click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 7 s after click “Tap”">

46. 👁 watched, choose “Copy text” in “Tool to run”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, choose “Copy text” in “Tool to run”">

47. after: click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Tap”">

48. after: type “fifth thing” into “Text field of Avalonia Application”<br>
   <img src="step-48.png" width="512" alt="step 48: after: type “fifth thing” into “Text field of Avalonia Application”">

49. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

50. after: click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Tap”">

51. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-51.png" width="512" alt="step 51: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

52. after: click “Tap”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Tap”">

53. after: click “Inside XTerm's window: a click here cli…”<br>
   <img src="step-53.png" width="512" alt="step 53: after: click “Inside XTerm's window: a click here cli…”">

54. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-54.png" width="512" alt="step 54: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

55. after: click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Tap”">

56. after: type “sixth thing” into “Text”<br>
   <img src="step-56.png" width="512" alt="step 56: after: type “sixth thing” into “Text”">

57. after: click<br>
   <img src="step-57.png" width="512" alt="step 57: after: click">

58. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 1 s after click “Run tool”">

59. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 2 s after click “Run tool”">

60. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 3 s after click “Run tool”">

61. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 4 s after click “Run tool”">

62. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 5 s after click “Run tool”">

63. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 6 s after click “Run tool”">

64. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 7 s after click “Run tool”">

65. 👁 watched, type “seventh thing” into “Text”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, type “seventh thing” into “Text”">

66. after: click “Run tool”<br>
   <img src="step-66.png" width="512" alt="step 66: after: click “Run tool”">

67. after: click “Text field of Avalonia Application”<br>
   <img src="step-67.png" width="512" alt="step 67: after: click “Text field of Avalonia Application”">

68. after: click “Run tool”<br>
   <img src="step-68.png" width="512" alt="step 68: after: click “Run tool”">

69. after: click “Inside XTerm's window: a click here cli…”<br>
   <img src="step-69.png" width="512" alt="step 69: after: click “Inside XTerm's window: a click here cli…”">

70. after: click “Tap”<br>
   <img src="step-70.png" width="512" alt="step 70: after: click “Tap”">

71. after: type “eighth thing” into “Text”<br>
   <img src="step-71.png" width="512" alt="step 71: after: type “eighth thing” into “Text”">

72. after: click “Text field of Avalonia Application”<br>
   <img src="step-72.png" width="512" alt="step 72: after: click “Text field of Avalonia Application”">

73. after: click<br>
   <img src="step-73.png" width="512" alt="step 73: after: click">

74. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 1 s after click “Run tool”">

75. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 2 s after click “Run tool”">

76. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 3 s after click “Run tool”">

77. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 4 s after click “Run tool”">

78. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 5 s after click “Run tool”">

79. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-79.png" width="512" alt="step 79: 👁 watched, 6 s after click “Run tool”">

80. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-80.png" width="512" alt="step 80: 👁 watched, 7 s after click “Run tool”">

81. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-81.png" width="512" alt="step 81: 👁 watched, 8 s after click “Run tool”">

82. after: click “Run tool”<br>
   <img src="step-82.png" width="512" alt="step 82: after: click “Run tool”">

83. after: type “ninth thing” into “Text”<br>
   <img src="step-83.png" width="512" alt="step 83: after: type “ninth thing” into “Text”">

84. after: click “Text field of Avalonia Application”<br>
   <img src="step-84.png" width="512" alt="step 84: after: click “Text field of Avalonia Application”">

85. after: click “Run tool”<br>
   <img src="step-85.png" width="512" alt="step 85: after: click “Run tool”">

86. after: click “Inside XTerm's window: a click here cli…”<br>
   <img src="step-86.png" width="512" alt="step 86: after: click “Inside XTerm's window: a click here cli…”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="copying back and forth between two apps shows a tip: the final screen">
