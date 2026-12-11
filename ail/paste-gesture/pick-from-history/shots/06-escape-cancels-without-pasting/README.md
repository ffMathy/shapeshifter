# PickFromHistory · Escape cancels without pasting

✅ **Holds.** With Ctrl+V held, the picker appeared, V was tapped and then Escape was tapped, and the picker closed. After letting go of Ctrl+V, the app's text field stayed empty on every screen watched over 3 s (only the cursor blinks), so nothing was pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Escape cancels without pasting
Given "keep" and then "latest" were copied
When the user holds Ctrl+V until the picker appears, taps V, then taps Escape
Then the picker closes
And letting go of Ctrl pastes nothing
```

**Test data**

- typed “keep” into “Text”
- typed “latest” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “BackSpace” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “Escape” into “Keys to hold, such as ctrl+v”
- clipboard history: "keep" copied, then "latest" copied, using the desktop Copy text tool

**Steps** (78)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “keep” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “keep” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “latest” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “latest” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Hold down”">

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after wait 1.5 s">

15. 👁 watched, 1.1 s after wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after wait 1.5 s">

16. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after wait 1.5 s">

17. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after wait 1.5 s">

18. 👁 watched, 2.5 s after wait 1.5 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.5 s after wait 1.5 s">

19. 👁 watched, 3.1 s after wait 1.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after wait 1.5 s">

20. after: wait 1.5 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 1.5 s">

21. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.6 s after click “Let go”">

22. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Let go”">

23. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Let go”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: click “Text field of Avalonia Application”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Text field of Avalonia Application”">

26. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Tap”">

27. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after click “Tap”">

28. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Tap”">

29. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.1 s after click “Tap”">

30. after: click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Tap”">

31. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

32. after: click “Text field of Avalonia Application”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Text field of Avalonia Application”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: type “BackSpace” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “BackSpace” into “Keys to hold, such as ctrl+v”">

35. after: click “Text field of Avalonia Application”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Text field of Avalonia Application”">

36. after: click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Tap”">

37. after: click “Text field of Avalonia Application”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Text field of Avalonia Application”">

38. after: click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Tap”">

39. after: click “Text field of Avalonia Application”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Text field of Avalonia Application”">

40. after: click<br>
   <img src="step-40.png" width="512" alt="step 40: after: click">

41. after: click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tap”">

42. after: click<br>
   <img src="step-42.png" width="512" alt="step 42: after: click">

43. after: click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Tap”">

44. after: click<br>
   <img src="step-44.png" width="512" alt="step 44: after: click">

45. after: click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Tap”">

46. after: click “Text field of Avalonia Application”<br>
   <img src="step-46.png" width="512" alt="step 46: after: click “Text field of Avalonia Application”">

47. after: click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Tap”">

48. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-48.png" width="512" alt="step 48: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

49. after: click “Text field of Avalonia Application”<br>
   <img src="step-49.png" width="512" alt="step 49: after: click “Text field of Avalonia Application”">

50. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 0.5 s after click “Hold down”">

51. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 1 s after click “Hold down”">

52. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1.6 s after click “Hold down”">

53. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 2.1 s after click “Hold down”">

54. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 2.5 s after click “Hold down”">

55. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 3 s after click “Hold down”">

56. after: click “Hold down”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Hold down”">

57. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: after: type “v” into “Keys to hold, such as ctrl+v”">

58. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 0.6 s after click “Tap”">

59. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1.1 s after click “Tap”">

60. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.6 s after click “Tap”">

61. after: click “Tap”<br>
   <img src="step-61.png" width="512" alt="step 61: after: click “Tap”">

62. after: type “Escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-62.png" width="512" alt="step 62: after: type “Escape” into “Keys to hold, such as ctrl+v”">

63. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 0.6 s after click “Tap”">

64. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 1.1 s after click “Tap”">

65. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 1.6 s after click “Tap”">

66. 👁 watched, click “Let go”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, click “Let go”">

67. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 0.6 s after click “Let go”">

68. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 1 s after click “Let go”">

69. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 1.6 s after click “Let go”">

70. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 2 s after click “Let go”">

71. after: click “Tap”<br>
   <img src="step-71.png" width="512" alt="step 71: after: click “Tap”">

72. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-72.png" width="512" alt="step 72: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

73. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 0.5 s after click “Let go”">

74. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 1 s after click “Let go”">

75. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 1.5 s after click “Let go”">

76. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 2.1 s after click “Let go”">

77. 👁 watched, 2.6 s after click “Let go”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 2.6 s after click “Let go”">

78. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 3 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Escape cancels without pasting: the final screen">
