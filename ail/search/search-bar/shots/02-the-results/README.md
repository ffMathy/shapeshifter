# SearchBar · the results

✅ **Holds.** With the query "b" in the search box, only one copied item matches. The history pane lists only "banana smoothie recipe", shown chosen with a blue highlighted border, and its count reads "1 item". The preview beside it shows "banana smoothie recipe" and "22 characters". The Actions are those of a text item: Paste (checked), Paste as file, Upload and paste link, Search the web, Pin to clipboard.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the results
When the query matches one item
Then the history pane lists only it, chosen, and its count reads "1 item"
And the preview and the actions beside it are those of the chosen result
```

**Test data**

- typed “banana smoothie recipe” into “Text”
- typed “quarterly tax invoice” into “Text”
- typed “garden hose repair” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+shift” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- chose “List Shapeshifter's data folder” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “banana” into “Text field of Shapeshifter”
- typed “b” into “Keys to hold, such as ctrl+v”
- three copied texts: "banana smoothie recipe", "quarterly tax invoice", "garden hose repair"; search query "b" matches only the first

**Steps** (72)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “banana smoothie recipe” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “banana smoothie recipe” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “quarterly tax invoice” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “quarterly tax invoice” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “garden hose repair” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “garden hose repair” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “v” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Tap”">

19. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Tap”">

20. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Tap”">

21. 👁 watched, click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, click “Let go”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: click “Text field of Avalonia Application”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Text field of Avalonia Application”">

26. after: click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Hold down”">

27. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “v” into “Keys to hold, such as ctrl+v”">

28. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.5 s after click “Tap”">

29. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1 s after click “Tap”">

30. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.5 s after click “Tap”">

31. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.1 s after click “Tap”">

32. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2.5 s after click “Tap”">

33. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 3 s after click “Tap”">

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

35. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

36. after: click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Let go”">

37. after: choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-37.png" width="512" alt="step 37: after: choose “List Shapeshifter's data folder” in “Tool to run”">

38. after: click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Run tool”">

39. after: click “Text field of Avalonia Application”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Text field of Avalonia Application”">

40. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-40.png" width="512" alt="step 40: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

41. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.6 s after click “Hold down”">

42. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1 s after click “Hold down”">

43. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.5 s after click “Hold down”">

44. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.1 s after click “Hold down”">

45. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 2.5 s after click “Hold down”">

46. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 3.1 s after click “Hold down”">

47. after: click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Hold down”">

48. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-48.png" width="512" alt="step 48: after: type “s” into “Keys to hold, such as ctrl+v”">

49. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 0.6 s after click “Tap”">

50. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.1 s after click “Tap”">

51. 👁 watched, type “banana” into “Text field of Shapeshifter”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, type “banana” into “Text field of Shapeshifter”">

52. 👁 watched, 0.6 s after type “banana” into “Text field of Shapeshifter”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 0.6 s after type “banana” into “Text field of Shapeshifter”">

53. 👁 watched, 1.1 s after type “banana” into “Text field of Shapeshifter”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1.1 s after type “banana” into “Text field of Shapeshifter”">

54. 👁 watched, 1.6 s after type “banana” into “Text field of Shapeshifter”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1.6 s after type “banana” into “Text field of Shapeshifter”">

55. after: click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Tap”">

56. after: type “b” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-56.png" width="512" alt="step 56: after: type “b” into “Keys to hold, such as ctrl+v”">

57. after: click “Tap”<br>
   <img src="step-57.png" width="512" alt="step 57: after: click “Tap”">

58. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 0.5 s after click “Let go”">

59. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1 s after click “Let go”">

60. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.5 s after click “Let go”">

61. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 2 s after click “Let go”">

62. after: click “Let go”<br>
   <img src="step-62.png" width="512" alt="step 62: after: click “Let go”">

63. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-63.png" width="512" alt="step 63: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

64. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 0.6 s after click “Let go”">

65. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 1.1 s after click “Let go”">

66. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 1.6 s after click “Let go”">

67. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 2.1 s after click “Let go”">

68. after: click “Let go”<br>
   <img src="step-68.png" width="512" alt="step 68: after: click “Let go”">

69. after: type “b” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-69.png" width="512" alt="step 69: after: type “b” into “Keys to hold, such as ctrl+v”">

70. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 0.6 s after click “Tap”">

71. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-71.png" width="512" alt="step 71: 👁 watched, 1.1 s after click “Tap”">

72. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, 1.5 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the results: the final screen">
