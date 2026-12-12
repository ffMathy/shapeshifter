# SearchBar · the results

✅ **Holds.** With the query "gr" the history pane lists only "grocery list monday". It is chosen (highlighted with a blue border), and the count reads "1 item". The preview beside it shows "grocery list monday" with "19 characters", and the Actions list (Paste, Paste as file, Upload and paste link, Search the web, Pin to clipboard) is the one for that text item.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the results
When the query matches one item
Then the history pane lists only it, chosen, and its count reads "1 item"
And the preview and the actions beside it are those of the chosen result
```

**Test data**

- typed “apple pie recipe” into “Text”
- typed “grocery list monday” into “Text”
- typed “meeting notes” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+shift” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “g” into “Keys to hold, such as ctrl+v”
- typed “grocery” into “Text field of Shapeshifter”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “r” into “Keys to hold, such as ctrl+v”
- three copied texts in the history: "apple pie recipe", "grocery list monday", "meeting notes"

**Steps** (78)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “apple pie recipe” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “apple pie recipe” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “grocery list monday” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “grocery list monday” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “meeting notes” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “meeting notes” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, wait 1.5 s">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “v” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Tap”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Tap”">

20. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Tap”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Let go”">

23. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-25.png" width="512" alt="step 25: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

26. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.5 s after click “Run tool”">

27. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.1 s after click “Run tool”">

28. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.6 s after click “Run tool”">

29. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.1 s after click “Run tool”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

31. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

32. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.5 s after click “Hold down”">

33. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Hold down”">

34. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.6 s after click “Hold down”">

35. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2 s after click “Hold down”">

36. after: click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Hold down”">

37. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “s” into “Keys to hold, such as ctrl+v”">

38. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.5 s after click “Tap”">

39. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.1 s after click “Tap”">

40. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.5 s after click “Tap”">

41. after: click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tap”">

42. after: type “g” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “g” into “Keys to hold, such as ctrl+v”">

43. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 0.6 s after click “Tap”">

44. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.1 s after click “Tap”">

45. after: click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Tap”">

46. after: type “grocery” into “Text field of Shapeshifter”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “grocery” into “Text field of Shapeshifter”">

47. after: wait 1 s<br>
   <img src="step-47.png" width="512" alt="step 47: after: wait 1 s">

48. after: click “Text field of Shapeshifter”<br>
   <img src="step-48.png" width="512" alt="step 48: after: click “Text field of Shapeshifter”">

49. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 0.5 s after click “Tap”">

50. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.1 s after click “Tap”">

51. 👁 watched, type “grocery” into “Text field of Shapeshifter”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, type “grocery” into “Text field of Shapeshifter”">

52. 👁 watched, 0.6 s after type “grocery” into “Text field of Shapeshifter”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 0.6 s after type “grocery” into “Text field of Shapeshifter”">

53. 👁 watched, 1 s after type “grocery” into “Text field of Shapeshifter”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1 s after type “grocery” into “Text field of Shapeshifter”">

54. 👁 watched, 1.5 s after type “grocery” into “Text field of Shapeshifter”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1.5 s after type “grocery” into “Text field of Shapeshifter”">

55. after: click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Tap”">

56. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-56.png" width="512" alt="step 56: after: type “space” into “Keys to hold, such as ctrl+v”">

57. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 0.6 s after click “Tap”">

58. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 1.1 s after click “Tap”">

59. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1.5 s after click “Tap”">

60. after: click “Tap”<br>
   <img src="step-60.png" width="512" alt="step 60: after: click “Tap”">

61. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 0.5 s after click “Let go”">

62. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 1.1 s after click “Let go”">

63. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 1.5 s after click “Let go”">

64. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 2 s after click “Let go”">

65. after: click “Let go”<br>
   <img src="step-65.png" width="512" alt="step 65: after: click “Let go”">

66. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-66.png" width="512" alt="step 66: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

67. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 0.6 s after click “Let go”">

68. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 1 s after click “Let go”">

69. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 1.5 s after click “Let go”">

70. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 2 s after click “Let go”">

71. after: click “Let go”<br>
   <img src="step-71.png" width="512" alt="step 71: after: click “Let go”">

72. after: type “g” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-72.png" width="512" alt="step 72: after: type “g” into “Keys to hold, such as ctrl+v”">

73. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 0.5 s after click “Tap”">

74. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 1 s after click “Tap”">

75. after: click “Tap”<br>
   <img src="step-75.png" width="512" alt="step 75: after: click “Tap”">

76. after: type “r” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-76.png" width="512" alt="step 76: after: type “r” into “Keys to hold, such as ctrl+v”">

77. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 0.5 s after click “Tap”">

78. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 1.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the results: the final screen">
