# SearchBar · the results

✅ **Holds.** With the query "b", the history pane lists only "Banana bread recipe". It is highlighted as the chosen item, and the count reads "1 item". Beside it, the preview reads "Banana bread recipe" with "19 characters", and the Actions list (Paste, Paste as file, Upload and paste link, Search the web, Pin to clipboard) is the one for this text item.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the results
When the query matches one item
Then the history pane lists only it, chosen, and its count reads "1 item"
And the preview and the actions beside it are those of the chosen result
```

**Test data**

- typed “Banana bread recipe” into “Text”
- typed “Grocery list” into “Text”
- typed “Meeting notes” into “Text”
- typed “ctrl+shift” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “b” into “Keys to hold, such as ctrl+v”
- typed “Banana” into “Search everything you copied”
- typed “Banana” into “Text field of Shapeshifter”
- typed “space” into “Keys to hold, such as ctrl+v”
- three copied texts in the history: "Banana bread recipe", "Grocery list", "Meeting notes"
- the picker opened by holding Ctrl+V, Space pressed to keep it open, then S to start the search and b as the query

**Steps** (62)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Banana bread recipe” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Banana bread recipe” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “Grocery list” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Grocery list” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Meeting notes” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Meeting notes” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Tap”">

12. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Tap”">

13. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Tap”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Hold down”">

19. after: click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Hold down”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

22. after: click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Let go”">

23. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-23.png" width="512" alt="step 23: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

24. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.5 s after click “Run tool”">

25. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1 s after click “Run tool”">

26. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.5 s after click “Run tool”">

27. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.1 s after click “Run tool”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

29. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

30. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Hold down”">

31. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after click “Hold down”">

32. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.6 s after click “Hold down”">

33. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Hold down”">

34. after: click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Hold down”">

35. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “s” into “Keys to hold, such as ctrl+v”">

36. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.6 s after click “Tap”">

37. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1 s after click “Tap”">

38. 👁 watched, type “b” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, type “b” into “Keys to hold, such as ctrl+v”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 0.6 s after click “Tap”">

41. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1 s after click “Tap”">

42. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.6 s after click “Tap”">

43. after: click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Tap”">

44. after: type “Banana” into “Text field of Shapeshifter”<br>
   <img src="step-44.png" width="512" alt="step 44: after: type “Banana” into “Text field of Shapeshifter”">

45. after: wait 1 s<br>
   <img src="step-45.png" width="512" alt="step 45: after: wait 1 s">

46. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “space” into “Keys to hold, such as ctrl+v”">

47. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.5 s after click “Tap”">

48. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1.1 s after click “Tap”">

49. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.5 s after click “Tap”">

50. after: click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Tap”">

51. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 0.5 s after click “Let go”">

52. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1 s after click “Let go”">

53. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

54. after: click “Let go”<br>
   <img src="step-54.png" width="512" alt="step 54: after: click “Let go”">

55. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 0.6 s after click “Let go”">

56. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 1.1 s after click “Let go”">

57. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 1.6 s after click “Let go”">

58. after: click “Let go”<br>
   <img src="step-58.png" width="512" alt="step 58: after: click “Let go”">

59. after: type “b” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-59.png" width="512" alt="step 59: after: type “b” into “Keys to hold, such as ctrl+v”">

60. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 0.6 s after click “Tap”">

61. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 1.1 s after click “Tap”">

62. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 1.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the results: the final screen">
