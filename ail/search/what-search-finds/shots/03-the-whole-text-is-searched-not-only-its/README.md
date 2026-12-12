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

- typed “milk
bread
eggs
saffron” into “Text field of Avalonia Application”
- chose “Empty the text editor” in “Tool to run”
- typed “milk” into “Text field of Avalonia Application”
- typed “enter” into “Keys to hold, such as ctrl+v”
- typed “bread” into “Text field of Avalonia Application”
- typed “bread”
- typed “milk
bread
eggs
saffron” into “bread”
- typed “eggs”
- typed “e” into “Keys to hold, such as ctrl+v”
- typed “g” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “a” into “Keys to hold, such as ctrl+v”
- typed “f” into “Keys to hold, such as ctrl+v”
- typed “r” into “Keys to hold, such as ctrl+v”
- typed “o” into “Keys to hold, such as ctrl+v”
- typed “n” into “Keys to hold, such as ctrl+v”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “ctrl+c” into “Keys to hold, such as ctrl+v”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “saffron” into “Text field of Shapeshifter”

**Steps** (57)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “milk
bread
eggs
saffron” into “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “milk
bread
eggs
saffron” into “Text field of Avalonia Application”">

3. after: click “milk bread eggs saffron”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “milk bread eggs saffron”">

4. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Empty the text editor” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “milk” into “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “milk” into “Text field of Avalonia Application”">

8. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “enter” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: type “bread” into “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “bread” into “Text field of Avalonia Application”">

11. after: type “bread”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “bread”">

12. after: click “bread”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “bread”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “e” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “e” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “g” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “g” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “s” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “enter” into “Keys to hold, such as ctrl+v”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “s” into “Keys to hold, such as ctrl+v”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “a” into “Keys to hold, such as ctrl+v”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: type “f” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “f” into “Keys to hold, such as ctrl+v”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “r” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “r” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: type “o” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “o” into “Keys to hold, such as ctrl+v”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: type “n” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “n” into “Keys to hold, such as ctrl+v”">

35. after: click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tap”">

36. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

37. after: click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Tap”">

38. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. after: click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Run tool”">

41. after: click “Text field of Avalonia Application”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Text field of Avalonia Application”">

42. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

43. after: click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Tap”">

44. after: wait 1.5 s<br>
   <img src="step-44.png" width="512" alt="step 44: after: wait 1.5 s">

45. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-45.png" width="512" alt="step 45: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

46. after: click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: after: click “Run tool”">

47. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-47.png" width="512" alt="step 47: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

48. after: click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: after: click “Hold down”">

49. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “space” into “Keys to hold, such as ctrl+v”">

50. after: click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Tap”">

51. after: click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: after: click “Let go”">

52. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-52.png" width="512" alt="step 52: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

53. after: click “Let go”<br>
   <img src="step-53.png" width="512" alt="step 53: after: click “Let go”">

54. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-54.png" width="512" alt="step 54: after: type “s” into “Keys to hold, such as ctrl+v”">

55. after: click “Tap”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Tap”">

56. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-56.png" width="512" alt="step 56: after: type “saffron” into “Text field of Shapeshifter”">

57. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: after: type “enter” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the whole text is searched, not only its first line: the final screen">
