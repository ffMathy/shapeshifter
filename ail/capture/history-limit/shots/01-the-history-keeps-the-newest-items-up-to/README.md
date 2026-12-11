# HistoryLimit · the history keeps the newest items, up to Items to remember

❌ **Does not hold.** not decided after 60 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the history keeps the newest items, up to Items to remember
Given "Items to remember" is set to 3 in the settings
And "first", "second", "third" and "fourth" were copied, in that order
When the user holds Ctrl+V and taps 4
Then nothing is chosen and "fourth" is pasted as usual
When the user holds Ctrl+V and taps 3
Then "second" is pasted: "first" was dropped
```

**Test data**

- typed “3” into “Text field of Shapeshifter”
- typed “first” into “Text”
- typed “second” into “Text”
- typed “third” into “Text”
- typed “fourth” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “4” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- chose “Show the text editor” in “Tool to run”
- typed “300” into “fourth300”
- typed “300” into “Delay before the history appears, in mi…”
- typed “300” into “Text field of Shapeshifter”
- typed “300”
- typed “alt+f4” into “Keys to hold, such as ctrl+v”
- typed “a” into “Keys to hold, such as ctrl+v”

**Steps** (88)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “−”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “−”">

4. after: type “3” into “Text field of Shapeshifter”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “3” into “Text field of Shapeshifter”">

5. after: press Tab on “Text field of Shapeshifter”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Tab on “Text field of Shapeshifter”">

6. after: type “first” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “first” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “second” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “second” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “third” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “third” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “fourth” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “fourth” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: click “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Text field of Avalonia Application”">

15. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: type “4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “4” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: wait 1 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 1 s">

23. after: click “Text field of Avalonia Application”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Text field of Avalonia Application”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. after: wait 1 s<br>
   <img src="step-25.png" width="512" alt="step 25: after: wait 1 s">

26. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “Read the clipboard” in “Tool to run”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: click “Text field of Avalonia Application”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Text field of Avalonia Application”">

29. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 0.6 s after click “Tap”">

30. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.1 s after click “Tap”">

31. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.6 s after click “Tap”">

32. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2.1 s after click “Tap”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: choose “Show the text editor” in “Tool to run”<br>
   <img src="step-34.png" width="512" alt="step 34: after: choose “Show the text editor” in “Tool to run”">

35. after: click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Run tool”">

36. after: click<br>
   <img src="step-36.png" width="512" alt="step 36: after: click">

37. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.6 s after click “Tap”">

38. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.1 s after click “Tap”">

39. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.6 s after click “Tap”">

40. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2.1 s after click “Tap”">

41. after: click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tap”">

42. after: type “300” into “Text field of Shapeshifter”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “300” into “Text field of Shapeshifter”">

43. after: press Tab on “Text field of Shapeshifter”<br>
   <img src="step-43.png" width="512" alt="step 43: after: press Tab on “Text field of Shapeshifter”">

44. after: click<br>
   <img src="step-44.png" width="512" alt="step 44: after: click">

45. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 0.6 s after click “Tap”">

46. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1 s after click “Tap”">

47. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1.6 s after click “Tap”">

48. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 2.1 s after click “Tap”">

49. after: click “Tap”<br>
   <img src="step-49.png" width="512" alt="step 49: after: click “Tap”">

50. after: type “300”<br>
   <img src="step-50.png" width="512" alt="step 50: after: type “300”">

51. after: press Tab on “Delay before the history appears, in mi…”<br>
   <img src="step-51.png" width="512" alt="step 51: after: press Tab on “Delay before the history appears, in mi…”">

52. after: click “Tray icon”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Tray icon”">

53. after: press Escape on “Copy notifications”<br>
   <img src="step-53.png" width="512" alt="step 53: after: press Escape on “Copy notifications”">

54. after: type “alt+f4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-54.png" width="512" alt="step 54: after: type “alt+f4” into “Keys to hold, such as ctrl+v”">

55. after: click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Tap”">

56. after: click “Version 7.1.0”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Version 7.1.0”">

57. after: click “Text field of Avalonia Application”<br>
   <img src="step-57.png" width="512" alt="step 57: after: click “Text field of Avalonia Application”">

58. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-58.png" width="512" alt="step 58: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

59. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 0.5 s after click “Tap”">

60. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.1 s after click “Tap”">

61. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 1.6 s after click “Tap”">

62. 👁 watched, click “Hold down”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, click “Hold down”">

63. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 0.6 s after click “Hold down”">

64. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 1.1 s after click “Hold down”">

65. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 1.6 s after click “Hold down”">

66. after: click “Tap”<br>
   <img src="step-66.png" width="512" alt="step 66: after: click “Tap”">

67. after: type “4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-67.png" width="512" alt="step 67: after: type “4” into “Keys to hold, such as ctrl+v”">

68. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 0.6 s after click “Tap”">

69. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 1 s after click “Tap”">

70. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 1.6 s after click “Tap”">

71. after: click “Tap”<br>
   <img src="step-71.png" width="512" alt="step 71: after: click “Tap”">

72. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-72.png" width="512" alt="step 72: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

73. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 0.6 s after click “Let go”">

74. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 1 s after click “Let go”">

75. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 1.6 s after click “Let go”">

76. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 2 s after click “Let go”">

77. after: click “Let go”<br>
   <img src="step-77.png" width="512" alt="step 77: after: click “Let go”">

78. after: click “Text field of Avalonia Application”<br>
   <img src="step-78.png" width="512" alt="step 78: after: click “Text field of Avalonia Application”">

79. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-79.png" width="512" alt="step 79: after: type “a” into “Keys to hold, such as ctrl+v”">

80. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-80.png" width="512" alt="step 80: 👁 watched, 0.6 s after click “Tap”">

81. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-81.png" width="512" alt="step 81: 👁 watched, 1.1 s after click “Tap”">

82. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-82.png" width="512" alt="step 82: 👁 watched, 1.5 s after click “Tap”">

83. after: click “Tap”<br>
   <img src="step-83.png" width="512" alt="step 83: after: click “Tap”">

84. after: type “alt+f4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-84.png" width="512" alt="step 84: after: type “alt+f4” into “Keys to hold, such as ctrl+v”">

85. after: click “Text field of Shapeshifter”<br>
   <img src="step-85.png" width="512" alt="step 85: after: click “Text field of Shapeshifter”">

86. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-86.png" width="512" alt="step 86: 👁 watched, 0.6 s after click “Tap”">

87. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-87.png" width="512" alt="step 87: 👁 watched, 1.1 s after click “Tap”">

88. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-88.png" width="512" alt="step 88: 👁 watched, 1.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the history keeps the newest items, up to Items to remember: the final screen">
