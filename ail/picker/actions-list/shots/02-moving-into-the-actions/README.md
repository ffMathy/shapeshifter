# ActionsList · moving into the actions

✅ **Holds.** Before Right (screen 3) the picker showed the "Image · 4 × 3" row chosen with a blue ring. After Right (screen 4) "Paste" has a blue accent ring around it, and the image row has lost its ring, keeping only a faint light-blue tint.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: moving into the actions
Given the picker is up with an image chosen
When the user taps Right
Then "Paste" is ringed in the accent colour and the image's row keeps only a faint tint
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”
- typed “ctrl down, v down, wait 150, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl down, v down, wait 900, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”
- a 4 × 3 colour picture copied to the clipboard from the E2E target, the only item in the history

**Steps** (83)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “v” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. after: click “Let go”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Let go”">

9. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: click “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Text field of Avalonia Application”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Tap”">

15. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Tap”">

16. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Tap”">

17. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Tap”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-22.png" width="512" alt="step 22: after: choose “Read the clipboard” in “Tool to run”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-24.png" width="512" alt="step 24: after: choose “Play a timed key sequence” in “Tool to run”">

25. after: type “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl down, v down, wait 100, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”">

26. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.7 s after click “Run tool”">

27. 👁 watched, 1.4 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.4 s after click “Run tool”">

28. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.1 s after click “Run tool”">

29. 👁 watched, 2.8 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.8 s after click “Run tool”">

30. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3.6 s after click “Run tool”">

31. 👁 watched, 4.2 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 4.2 s after click “Run tool”">

32. 👁 watched, 4.9 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 4.9 s after click “Run tool”">

33. 👁 watched, 5.6 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 5.6 s after click “Run tool”">

34. 👁 watched, 6.3 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 6.3 s after click “Run tool”">

35. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 7.1 s after click “Run tool”">

36. after: click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Run tool”">

37. after: type “ctrl down, v down, wait 150, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “ctrl down, v down, wait 150, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”">

38. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.7 s after click “Run tool”">

39. 👁 watched, 1.4 s after click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.4 s after click “Run tool”">

40. 👁 watched, 2.2 s after click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2.2 s after click “Run tool”">

41. 👁 watched, 2.8 s after click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 2.8 s after click “Run tool”">

42. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 3.5 s after click “Run tool”">

43. 👁 watched, 4.2 s after click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 4.2 s after click “Run tool”">

44. 👁 watched, 4.9 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 4.9 s after click “Run tool”">

45. 👁 watched, 5.6 s after click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 5.6 s after click “Run tool”">

46. 👁 watched, 6.4 s after click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 6.4 s after click “Run tool”">

47. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 7 s after click “Run tool”">

48. 👁 watched, 7.7 s after click “Run tool”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 7.7 s after click “Run tool”">

49. 👁 watched, 8.4 s after click “Run tool”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 8.4 s after click “Run tool”">

50. after: click “Run tool”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Run tool”">

51. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-51.png" width="512" alt="step 51: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

52. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 0.8 s after click “Run tool”">

53. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1.5 s after click “Run tool”">

54. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 2.3 s after click “Run tool”">

55. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 3.1 s after click “Run tool”">

56. after: click “Run tool”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Run tool”">

57. after: click “Text field of Avalonia Application”<br>
   <img src="step-57.png" width="512" alt="step 57: after: click “Text field of Avalonia Application”">

58. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-58.png" width="512" alt="step 58: after: choose “Play a timed key sequence” in “Tool to run”">

59. after: type “ctrl down, v down, wait 900, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-59.png" width="512" alt="step 59: after: type “ctrl down, v down, wait 900, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”">

60. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 0.7 s after click “Run tool”">

61. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 1.3 s after click “Run tool”">

62. 👁 watched, 1.9 s after click “Run tool”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 1.9 s after click “Run tool”">

63. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 2.5 s after click “Run tool”">

64. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 3.1 s after click “Run tool”">

65. 👁 watched, 3.7 s after click “Run tool”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 3.7 s after click “Run tool”">

66. 👁 watched, 4.2 s after click “Run tool”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 4.2 s after click “Run tool”">

67. 👁 watched, 4.8 s after click “Run tool”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 4.8 s after click “Run tool”">

68. 👁 watched, 5.5 s after click “Run tool”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 5.5 s after click “Run tool”">

69. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 6 s after click “Run tool”">

70. 👁 watched, 6.7 s after click “Run tool”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 6.7 s after click “Run tool”">

71. after: click “Run tool”<br>
   <img src="step-71.png" width="512" alt="step 71: after: click “Run tool”">

72. after: type “ctrl down, v down, wait 900, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-72.png" width="512" alt="step 72: after: type “ctrl down, v down, wait 900, v up, wait…” into “Steps, such as: ctrl down, v down, wait…”">

73. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 0.7 s after click “Run tool”">

74. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 1.2 s after click “Run tool”">

75. 👁 watched, 1.9 s after click “Run tool”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 1.9 s after click “Run tool”">

76. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 2.5 s after click “Run tool”">

77. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 3 s after click “Run tool”">

78. 👁 watched, 3.7 s after click “Run tool”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 3.7 s after click “Run tool”">

79. 👁 watched, 4.3 s after click “Run tool”<br>
   <img src="step-79.png" width="512" alt="step 79: 👁 watched, 4.3 s after click “Run tool”">

80. 👁 watched, 4.9 s after click “Run tool”<br>
   <img src="step-80.png" width="512" alt="step 80: 👁 watched, 4.9 s after click “Run tool”">

81. 👁 watched, 5.4 s after click “Run tool”<br>
   <img src="step-81.png" width="512" alt="step 81: 👁 watched, 5.4 s after click “Run tool”">

82. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-82.png" width="512" alt="step 82: 👁 watched, 6 s after click “Run tool”">

83. 👁 watched, 6.6 s after click “Run tool”<br>
   <img src="step-83.png" width="512" alt="step 83: 👁 watched, 6.6 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="moving into the actions: the final screen">
