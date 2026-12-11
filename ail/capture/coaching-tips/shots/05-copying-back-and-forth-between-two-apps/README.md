# CoachingTips · copying back and forth between two apps shows a tip

❌ **Does not hold.** I copied "epsilon" in the editor (Shapeshifter E2E Target) and pasted it with a quick Ctrl+V in the XTerm terminal, which shows "^V". A few actions later, well within 30 seconds, I copied the new text "zeta" in the editor. The screens watched over 8 seconds show only the ordinary notification "Copied · 6 items in your history", which goes away after about 2 seconds. No tip "Did you know?" / "You can copy several things from … first, then hold Ctrl+V in … to pick each one from your history." appeared. The scenario says that tip appears. No tip was shown at any point earlier in this session, so the five-minute gap held. Two earlier tries gave the same result.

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
- typed “alpha” into “Text field of Avalonia Application”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “ctrl+c” into “Keys to hold, such as ctrl+v”
- chose “Open a terminal” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “beta” into “Text field of Avalonia Application”
- typed “gamma” into “Text field of Avalonia Application”
- typed “delta” into “Text field of Avalonia Application”
- typed “epsilon” into “Text field of Avalonia Application”
- typed “zeta” into “Text field of Avalonia Application”
- copied "epsilon" in the text editor, pasted it with a quick Ctrl+V tap in the XTerm terminal, then copied "zeta" in the editor
- two earlier tries of the same sequence: alpha then beta, and gamma then delta

**Steps** (80)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Show the text editor” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Show the text editor” in “Tool to run”">

3. after: click “Text field of Avalonia Application”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Text field of Avalonia Application”">

4. after: type “alpha” into “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “alpha” into “Text field of Avalonia Application”">

5. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

6. after: click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tap”">

7. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: choose “Open a terminal” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Open a terminal” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Text field of Avalonia Application”">

14. after: type “beta” into “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “beta” into “Text field of Avalonia Application”">

15. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Tap”">

20. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “Tap”">

21. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 4 s after click “Tap”">

22. 👁 watched, 5 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 5 s after click “Tap”">

23. 👁 watched, 6 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 6 s after click “Tap”">

24. 👁 watched, 7 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 7 s after click “Tap”">

25. 👁 watched, type “gamma” into “Text field of Avalonia Application”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, type “gamma” into “Text field of Avalonia Application”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: click “Text field of Avalonia Application”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Text field of Avalonia Application”">

28. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Run tool”">

33. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

35. after: click “Text field of Avalonia Application”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Text field of Avalonia Application”">

36. after: click “gamma”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “gamma”">

37. after: click<br>
   <img src="step-37.png" width="512" alt="step 37: after: click">

38. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-40.png" width="512" alt="step 40: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

41. after: click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tap”">

42. after: click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Run tool”">

43. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-43.png" width="512" alt="step 43: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

44. after: click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Tap”">

45. after: click “Text field of Avalonia Application”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Text field of Avalonia Application”">

46. after: type “delta” into “Text field of Avalonia Application”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “delta” into “Text field of Avalonia Application”">

47. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-47.png" width="512" alt="step 47: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

48. after: click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: after: click “Tap”">

49. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

50. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1 s after click “Tap”">

51. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 2 s after click “Tap”">

52. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 3 s after click “Tap”">

53. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 4 s after click “Tap”">

54. 👁 watched, 5 s after click “Tap”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 5 s after click “Tap”">

55. 👁 watched, 6 s after click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 6 s after click “Tap”">

56. 👁 watched, 7 s after click “Tap”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 7 s after click “Tap”">

57. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

58. after: click “Tap”<br>
   <img src="step-58.png" width="512" alt="step 58: after: click “Tap”">

59. after: type “epsilon” into “Text field of Avalonia Application”<br>
   <img src="step-59.png" width="512" alt="step 59: after: type “epsilon” into “Text field of Avalonia Application”">

60. after: press Control+a on “Text field of Avalonia Application”<br>
   <img src="step-60.png" width="512" alt="step 60: after: press Control+a on “Text field of Avalonia Application”">

61. after: click “Run tool”<br>
   <img src="step-61.png" width="512" alt="step 61: after: click “Run tool”">

62. after: click “Tap”<br>
   <img src="step-62.png" width="512" alt="step 62: after: click “Tap”">

63. after: type “zeta” into “Text field of Avalonia Application”<br>
   <img src="step-63.png" width="512" alt="step 63: after: type “zeta” into “Text field of Avalonia Application”">

64. after: press Control+a on “Text field of Avalonia Application”<br>
   <img src="step-64.png" width="512" alt="step 64: after: press Control+a on “Text field of Avalonia Application”">

65. 👁 watched, 0.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 0.5 s after press Control+c on “Text field of Avalonia Application”">

66. 👁 watched, 1 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 1 s after press Control+c on “Text field of Avalonia Application”">

67. 👁 watched, 1.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 1.5 s after press Control+c on “Text field of Avalonia Application”">

68. 👁 watched, 2 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 2 s after press Control+c on “Text field of Avalonia Application”">

69. 👁 watched, 2.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 2.5 s after press Control+c on “Text field of Avalonia Application”">

70. 👁 watched, 3 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 3 s after press Control+c on “Text field of Avalonia Application”">

71. 👁 watched, 3.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-71.png" width="512" alt="step 71: 👁 watched, 3.5 s after press Control+c on “Text field of Avalonia Application”">

72. 👁 watched, 4 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, 4 s after press Control+c on “Text field of Avalonia Application”">

73. 👁 watched, 4.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 4.5 s after press Control+c on “Text field of Avalonia Application”">

74. 👁 watched, 5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 5 s after press Control+c on “Text field of Avalonia Application”">

75. 👁 watched, 5.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 5.5 s after press Control+c on “Text field of Avalonia Application”">

76. 👁 watched, 6 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 6 s after press Control+c on “Text field of Avalonia Application”">

77. 👁 watched, 6.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 6.5 s after press Control+c on “Text field of Avalonia Application”">

78. 👁 watched, 7 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 7 s after press Control+c on “Text field of Avalonia Application”">

79. 👁 watched, 7.5 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-79.png" width="512" alt="step 79: 👁 watched, 7.5 s after press Control+c on “Text field of Avalonia Application”">

80. 👁 watched, 8 s after press Control+c on “Text field of Avalonia Application”<br>
   <img src="step-80.png" width="512" alt="step 80: 👁 watched, 8 s after press Control+c on “Text field of Avalonia Application”">

**The screen it ended on**, after: press Control+c on “Text field of Avalonia Application”

<img src="final.png" width="512" alt="copying back and forth between two apps shows a tip: the final screen">
