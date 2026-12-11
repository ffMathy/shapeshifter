# HistoryLimit · a pinned item stays on top and keeps its place

❌ **Does not hold.** not decided after 60 actions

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
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”

**Steps** (98)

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

7. after: click “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Text field of Avalonia Application”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: click “Pin to clipboard”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Pin to clipboard”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “newer” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “newer” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: type “newest” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “newest” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: click “Text field of Avalonia Application”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Text field of Avalonia Application”">

20. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Hold down”">

21. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Hold down”">

22. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Hold down”">

23. after: click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Hold down”">

24. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “up” into “Keys to hold, such as ctrl+v”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. 👁 watched, 0.6 s after click “Pin to clipboard”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.6 s after click “Pin to clipboard”">

28. 👁 watched, 1.1 s after click “Pin to clipboard”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.1 s after click “Pin to clipboard”">

29. 👁 watched, 1.6 s after click “Pin to clipboard”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.6 s after click “Pin to clipboard”">

30. 👁 watched, click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, click “Let go”">

31. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.6 s after click “Let go”">

32. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.1 s after click “Let go”">

33. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Let go”">

34. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

35. after: click “Pin to clipboard”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Pin to clipboard”">

36. after: click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Tap”">

37. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “down” into “Keys to hold, such as ctrl+v”">

38. after: click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Tap”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. after: click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Tap”">

41. after: click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tap”">

42. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 0.5 s after click “Let go”">

43. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.1 s after click “Let go”">

44. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.6 s after click “Let go”">

45. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 2.1 s after click “Let go”">

46. after: click “Let go”<br>
   <img src="step-46.png" width="512" alt="step 46: after: click “Let go”">

47. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-47.png" width="512" alt="step 47: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

48. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 0.6 s after click “Let go”">

49. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.1 s after click “Let go”">

50. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.6 s after click “Let go”">

51. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 2 s after click “Let go”">

52. after: click “Let go”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Let go”">

53. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 0.5 s after click “Hold down”">

54. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1.1 s after click “Hold down”">

55. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 1.6 s after click “Hold down”">

56. after: click “Hold down”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Hold down”">

57. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: after: type “escape” into “Keys to hold, such as ctrl+v”">

58. after: click “Tap”<br>
   <img src="step-58.png" width="512" alt="step 58: after: click “Tap”">

59. after: click “Let go”<br>
   <img src="step-59.png" width="512" alt="step 59: after: click “Let go”">

60. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-60.png" width="512" alt="step 60: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

61. after: click “Let go”<br>
   <img src="step-61.png" width="512" alt="step 61: after: click “Let go”">

62. after: type “newer” into “Text”<br>
   <img src="step-62.png" width="512" alt="step 62: after: type “newer” into “Text”">

63. after: click “Run tool”<br>
   <img src="step-63.png" width="512" alt="step 63: after: click “Run tool”">

64. after: type “newest” into “Text”<br>
   <img src="step-64.png" width="512" alt="step 64: after: type “newest” into “Text”">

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

70. after: click “Hold down”<br>
   <img src="step-70.png" width="512" alt="step 70: after: click “Hold down”">

71. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-71.png" width="512" alt="step 71: after: type “up” into “Keys to hold, such as ctrl+v”">

72. after: click “Tap”<br>
   <img src="step-72.png" width="512" alt="step 72: after: click “Tap”">

73. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-73.png" width="512" alt="step 73: after: type “escape” into “Keys to hold, such as ctrl+v”">

74. after: click “Tap”<br>
   <img src="step-74.png" width="512" alt="step 74: after: click “Tap”">

75. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 0.5 s after click “Let go”">

76. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 1 s after click “Let go”">

77. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

78. after: click “Let go”<br>
   <img src="step-78.png" width="512" alt="step 78: after: click “Let go”">

79. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-79.png" width="512" alt="step 79: 👁 watched, 0.6 s after click “Let go”">

80. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-80.png" width="512" alt="step 80: 👁 watched, 1.1 s after click “Let go”">

81. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-81.png" width="512" alt="step 81: 👁 watched, 1.5 s after click “Let go”">

82. 👁 watched, click “Let go”<br>
   <img src="step-82.png" width="512" alt="step 82: 👁 watched, click “Let go”">

83. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-83.png" width="512" alt="step 83: 👁 watched, 0.5 s after click “Let go”">

84. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-84.png" width="512" alt="step 84: 👁 watched, 1 s after click “Let go”">

85. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-85.png" width="512" alt="step 85: 👁 watched, 1.5 s after click “Let go”">

86. 👁 watched, click “Tap”<br>
   <img src="step-86.png" width="512" alt="step 86: 👁 watched, click “Tap”">

87. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-87.png" width="512" alt="step 87: 👁 watched, 0.5 s after click “Tap”">

88. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-88.png" width="512" alt="step 88: 👁 watched, 1 s after click “Tap”">

89. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-89.png" width="512" alt="step 89: 👁 watched, 1.5 s after click “Tap”">

90. 👁 watched, click “Let go”<br>
   <img src="step-90.png" width="512" alt="step 90: 👁 watched, click “Let go”">

91. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-91.png" width="512" alt="step 91: 👁 watched, 0.6 s after click “Let go”">

92. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-92.png" width="512" alt="step 92: 👁 watched, 1.1 s after click “Let go”">

93. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-93.png" width="512" alt="step 93: 👁 watched, 1.6 s after click “Let go”">

94. 👁 watched, click “Let go”<br>
   <img src="step-94.png" width="512" alt="step 94: 👁 watched, click “Let go”">

95. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-95.png" width="512" alt="step 95: 👁 watched, 0.5 s after click “Let go”">

96. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-96.png" width="512" alt="step 96: 👁 watched, 1 s after click “Let go”">

97. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-97.png" width="512" alt="step 97: 👁 watched, 1.6 s after click “Let go”">

98. 👁 watched, choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-98.png" width="512" alt="step 98: 👁 watched, choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="a pinned item stays on top and keeps its place: the final screen">
