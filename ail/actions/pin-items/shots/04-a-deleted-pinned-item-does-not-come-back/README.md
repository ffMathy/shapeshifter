# PinItems · a deleted pinned item does not come back

✅ **Holds.** After the restart, holding Ctrl+V opens the picker on "Nothing copied yet" with no items, so "doomed" is not in the history. Before the restart, "doomed" had been pinned, "other" copied after it, and Delete tapped with "doomed" chosen, which left only "other" in the list. Note: clicking "Quit Shapeshifter" in the tray menu did not close the app (Settings and the tray icon stayed), so I restarted it with the "Start Shapeshifter again" desktop tool.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a deleted pinned item does not come back
Given "doomed" was pinned and "other" was copied after it
When the user chooses "doomed" in the picker and taps Delete, then quits and starts Shapeshifter again
Then the history does not show "doomed"
```

**Test data**

- typed “doomed” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “other” into “Text”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “delete” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- "doomed" copied and pinned with Pin to clipboard
- "other" copied after it
- "doomed" then deleted from the picker

**Steps** (80)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “doomed” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “doomed” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “right” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “down” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “other” into “Text”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “other” into “Text”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.5 s after click “Hold down”">

23. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1 s after click “Hold down”">

24. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.5 s after click “Hold down”">

25. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2 s after click “Hold down”">

26. after: click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Hold down”">

27. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “up” into “Keys to hold, such as ctrl+v”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: type “delete” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “delete” into “Keys to hold, such as ctrl+v”">

30. after: click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Tap”">

31. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

32. after: click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Let go”">

33. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-33.png" width="512" alt="step 33: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

34. after: click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Run tool”">

35. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “right” into “Button: left (empty) or right”">

36. after: click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Run tool”">

37. after: wait 1 s<br>
   <img src="step-37.png" width="512" alt="step 37: after: wait 1 s">

38. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.6 s after click “Run tool”">

39. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.1 s after click “Run tool”">

40. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.6 s after click “Run tool”">

41. 👁 watched, click “Quit Shapeshifter”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, click “Quit Shapeshifter”">

42. after: click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Run tool”">

43. after: click “Quit Shapeshifter”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Quit Shapeshifter”">

44. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 0.5 s after click “Run tool”">

45. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1 s after click “Run tool”">

46. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1.5 s after click “Run tool”">

47. 👁 watched, click “Quit Shapeshifter”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, click “Quit Shapeshifter”">

48. 👁 watched, 0.5 s after click “Quit Shapeshifter”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 0.5 s after click “Quit Shapeshifter”">

49. 👁 watched, 1 s after click “Quit Shapeshifter”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1 s after click “Quit Shapeshifter”">

50. 👁 watched, 1.5 s after click “Quit Shapeshifter”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.5 s after click “Quit Shapeshifter”">

51. 👁 watched, 2 s after click “Quit Shapeshifter”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 2 s after click “Quit Shapeshifter”">

52. after: click “Run tool”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Run tool”">

53. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 0.5 s after click “Run tool”">

54. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1.1 s after click “Run tool”">

55. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 1.5 s after click “Run tool”">

56. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 2 s after click “Run tool”">

57. after: click “Run tool”<br>
   <img src="step-57.png" width="512" alt="step 57: after: click “Run tool”">

58. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 0.5 s after click “Run tool”">

59. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1 s after click “Run tool”">

60. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.5 s after click “Run tool”">

61. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 2.1 s after click “Run tool”">

62. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 2.5 s after click “Run tool”">

63. 👁 watched, click “Quit Shapeshifter”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, click “Quit Shapeshifter”">

64. 👁 watched, 0.5 s after click “Quit Shapeshifter”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 0.5 s after click “Quit Shapeshifter”">

65. 👁 watched, 1 s after click “Quit Shapeshifter”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 1 s after click “Quit Shapeshifter”">

66. 👁 watched, 1.5 s after click “Quit Shapeshifter”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 1.5 s after click “Quit Shapeshifter”">

67. 👁 watched, 2 s after click “Quit Shapeshifter”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 2 s after click “Quit Shapeshifter”">

68. 👁 watched, 2.5 s after click “Quit Shapeshifter”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 2.5 s after click “Quit Shapeshifter”">

69. 👁 watched, 3 s after click “Quit Shapeshifter”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 3 s after click “Quit Shapeshifter”">

70. after: click “Run tool”<br>
   <img src="step-70.png" width="512" alt="step 70: after: click “Run tool”">

71. after: wait 3 s<br>
   <img src="step-71.png" width="512" alt="step 71: after: wait 3 s">

72. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-72.png" width="512" alt="step 72: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

73. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 1.1 s after click “Run tool”">

74. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 2 s after click “Run tool”">

75. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 3 s after click “Run tool”">

76. after: click “Run tool”<br>
   <img src="step-76.png" width="512" alt="step 76: after: click “Run tool”">

77. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 0.5 s after click “Hold down”">

78. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 1 s after click “Hold down”">

79. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-79.png" width="512" alt="step 79: 👁 watched, 1.5 s after click “Hold down”">

80. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-80.png" width="512" alt="step 80: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a deleted pinned item does not come back: the final screen">
