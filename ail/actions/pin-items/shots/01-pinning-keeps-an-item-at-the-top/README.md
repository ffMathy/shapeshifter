# PinItems · pinning keeps an item at the top

✅ **Holds.** Holding Ctrl+V and tapping Down, Right, Up chose "Pin to clipboard". Letting go closed the picker and the editor stayed empty, so nothing was pasted. After copying "even later", the picker listed "keep" above "even later", with a pin. Letting go of Ctrl pasted "even later". With the editor emptied, tapping 1 in the picker selected "keep" and letting go pasted "keep". On its own, the tap only selected the row; the paste came when Ctrl was let go, as the restart scenario in this node words it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pinning keeps an item at the top
Given "keep" and then "later" were copied
When the user holds Ctrl+V until the picker appears, taps Down, Right and Up, and lets go of Ctrl
Then the picker closes and nothing is pasted
When "even later" is copied and the user holds Ctrl+V until the picker appears
Then "keep" is listed above "even later", with a pin
And letting go of Ctrl pastes "even later", while tapping 1 instead pastes "keep"
```

**Test data**

- typed “keep” into “Text”
- typed “later” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “even later” into “Text”
- chose “Empty the text editor” in “Tool to run”
- typed “1” into “Keys to hold, such as ctrl+v”
- copied "keep", then "later"
- pinned "keep" through the picker (Down, Right, Up, let go)
- copied "even later"

**Steps** (79)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “keep” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “keep” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “later” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “later” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Hold down”">

10. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Hold down”">

11. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Let go”">

15. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Let go”">

16. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Let go”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: click “Text field of Avalonia Application”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Text field of Avalonia Application”">

19. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Hold down”">

20. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Hold down”">

21. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Hold down”">

22. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Hold down”">

23. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.6 s after click “Hold down”">

24. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3 s after click “Hold down”">

25. 👁 watched, 3.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3.6 s after click “Hold down”">

26. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 4 s after click “Hold down”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

28. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “down” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “right” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “up” into “Keys to hold, such as ctrl+v”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

35. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 0.6 s after click “Let go”">

36. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1.1 s after click “Let go”">

37. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1.5 s after click “Let go”">

38. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 2 s after click “Let go”">

39. after: click “Let go”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Let go”">

40. after: type “even later” into “Text”<br>
   <img src="step-40.png" width="512" alt="step 40: after: type “even later” into “Text”">

41. after: click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Run tool”">

42. after: click “Text field of Avalonia Application”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Text field of Avalonia Application”">

43. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 0.5 s after click “Hold down”">

44. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1 s after click “Hold down”">

45. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1.6 s after click “Hold down”">

46. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 2.1 s after click “Hold down”">

47. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 2.6 s after click “Hold down”">

48. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 3.1 s after click “Hold down”">

49. 👁 watched, 3.6 s after click “Hold down”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 3.6 s after click “Hold down”">

50. 👁 watched, click “Let go”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, click “Let go”">

51. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 0.5 s after click “Let go”">

52. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1 s after click “Let go”">

53. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1.5 s after click “Let go”">

54. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 2 s after click “Let go”">

55. after: click “Hold down”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Hold down”">

56. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-56.png" width="512" alt="step 56: after: choose “Empty the text editor” in “Tool to run”">

57. after: click “Run tool”<br>
   <img src="step-57.png" width="512" alt="step 57: after: click “Run tool”">

58. after: click “Text field of Avalonia Application”<br>
   <img src="step-58.png" width="512" alt="step 58: after: click “Text field of Avalonia Application”">

59. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 0.5 s after click “Hold down”">

60. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.1 s after click “Hold down”">

61. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 1.6 s after click “Hold down”">

62. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 2 s after click “Hold down”">

63. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 2.6 s after click “Hold down”">

64. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 3 s after click “Hold down”">

65. 👁 watched, 3.6 s after click “Hold down”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 3.6 s after click “Hold down”">

66. 👁 watched, 4.1 s after click “Hold down”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 4.1 s after click “Hold down”">

67. after: click “Hold down”<br>
   <img src="step-67.png" width="512" alt="step 67: after: click “Hold down”">

68. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-68.png" width="512" alt="step 68: after: type “1” into “Keys to hold, such as ctrl+v”">

69. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 0.6 s after click “Tap”">

70. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 1.1 s after click “Tap”">

71. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-71.png" width="512" alt="step 71: 👁 watched, 1.6 s after click “Tap”">

72. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, 2.1 s after click “Tap”">

73. 👁 watched, 2.6 s after click “Tap”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 2.6 s after click “Tap”">

74. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

75. after: click “Tap”<br>
   <img src="step-75.png" width="512" alt="step 75: after: click “Tap”">

76. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 0.5 s after click “Let go”">

77. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 1 s after click “Let go”">

78. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 1.5 s after click “Let go”">

79. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-79.png" width="512" alt="step 79: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="pinning keeps an item at the top: the final screen">
