# WhatSearchFinds · the whole text is searched, not only its first line

❌ **Does not hold.** not decided after 60 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the whole text is searched, not only its first line
Given a shopping list was copied whose last line says "saffron"
When the user searches for "saffron" and taps Enter
Then the whole list is pasted, every line of it
```

**Test data**

- typed “Shopping list
flour
milk
saffron” into “Text field of Avalonia Application”
- chose “Empty the text editor” in “Tool to run”
- typed “Shopping list” into “Text field of Avalonia Application”
- typed “flour” into “Text field of Avalonia Application”
- typed “Shopping list
flour
milk
saffron” into “flour”
- typed “Shopping list
flour
milk
saffron”
- typed “Return” into “Keys to hold, such as ctrl+v”
- chose “Copy text” in “Tool to run”
- typed “Shopping list
flour
milk
saffron” into “Text”
- chose “Read the clipboard” in “Tool to run”
- typed “pepper” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “saffron” into “Text field of Shapeshifter”
- typed “saffron”
- typed “a” into “Keys to hold, such as ctrl+v”

**Steps** (61)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Shopping list
flour
milk
saffron” into “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Shopping list
flour
milk
saffron” into “Text field of Avalonia Application”">

3. after: press Enter on “Shopping list flour milk saffron”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press Enter on “Shopping list flour milk saffron”">

4. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Empty the text editor” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “Shopping list” into “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Shopping list” into “Text field of Avalonia Application”">

8. after: type “flour” into “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “flour” into “Text field of Avalonia Application”">

9. after: type “Shopping list
flour
milk
saffron” into “flour”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Shopping list
flour
milk
saffron” into “flour”">

10. after: type “Shopping list
flour
milk
saffron” into “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Shopping list
flour
milk
saffron” into “Text field of Avalonia Application”">

11. after: type “Shopping list
flour
milk
saffron”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Shopping list
flour
milk
saffron”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: click “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Text field of Avalonia Application”">

14. after: type “Shopping list” into “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Shopping list” into “Text field of Avalonia Application”">

15. after: type “Return” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Return” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: type “flour” into “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “flour” into “Text field of Avalonia Application”">

18. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Copy text” in “Tool to run”">

19. after: type “Shopping list
flour
milk
saffron” into “Text”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “Shopping list
flour
milk
saffron” into “Text”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-21.png" width="512" alt="step 21: after: choose “Read the clipboard” in “Tool to run”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-23.png" width="512" alt="step 23: after: choose “Copy text” in “Tool to run”">

24. after: type “pepper” into “Text”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “pepper” into “Text”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “Empty the text editor” in “Tool to run”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: click “Text field of Avalonia Application”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Text field of Avalonia Application”">

29. after: click “Tray icon”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tray icon”">

30. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-30.png" width="512" alt="step 30: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

31. after: click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Run tool”">

32. after: click “Text field of Avalonia Application”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Text field of Avalonia Application”">

33. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

34. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.6 s after click “Hold down”">

35. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.1 s after click “Hold down”">

36. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1.6 s after click “Hold down”">

37. after: click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Hold down”">

38. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “space” into “Keys to hold, such as ctrl+v”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. after: click “Let go”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Let go”">

41. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “s” into “Keys to hold, such as ctrl+v”">

42. after: click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Tap”">

43. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-43.png" width="512" alt="step 43: after: type “saffron” into “Text field of Shapeshifter”">

44. after: type “saffron”<br>
   <img src="step-44.png" width="512" alt="step 44: after: type “saffron”">

45. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-45.png" width="512" alt="step 45: after: type “saffron” into “Text field of Shapeshifter”">

46. after: wait 0.8 s<br>
   <img src="step-46.png" width="512" alt="step 46: after: wait 0.8 s">

47. after: type “saffron”<br>
   <img src="step-47.png" width="512" alt="step 47: after: type “saffron”">

48. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-48.png" width="512" alt="step 48: after: type “saffron” into “Text field of Shapeshifter”">

49. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “saffron” into “Text field of Shapeshifter”">

50. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-50.png" width="512" alt="step 50: after: type “a” into “Keys to hold, such as ctrl+v”">

51. after: click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: after: click “Tap”">

52. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-52.png" width="512" alt="step 52: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

53. after: click “Let go”<br>
   <img src="step-53.png" width="512" alt="step 53: after: click “Let go”">

54. after: press Backspace on “Text field of Shapeshifter”<br>
   <img src="step-54.png" width="512" alt="step 54: after: press Backspace on “Text field of Shapeshifter”">

55. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-55.png" width="512" alt="step 55: after: type “saffron” into “Text field of Shapeshifter”">

56. after: press Enter on “Text field of Shapeshifter”<br>
   <img src="step-56.png" width="512" alt="step 56: after: press Enter on “Text field of Shapeshifter”">

57. after: wait 1 s<br>
   <img src="step-57.png" width="512" alt="step 57: after: wait 1 s">

58. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-58.png" width="512" alt="step 58: after: choose “Read the clipboard” in “Tool to run”">

59. after: click “Run tool”<br>
   <img src="step-59.png" width="512" alt="step 59: after: click “Run tool”">

60. after: wait 1 s<br>
   <img src="step-60.png" width="512" alt="step 60: after: wait 1 s">

61. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-61.png" width="512" alt="step 61: after: choose “Copy text” in “Tool to run”">

**The screen it ended on**, after: type “pepper” into “Text”

<img src="final.png" width="512" alt="the whole text is searched, not only its first line: the final screen">
