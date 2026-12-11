# WhatSearchFinds · copied HTML is searched by its words, not its markup

❌ **Does not hold.** not decided after 60 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copied HTML is searched by its words, not its markup
Given a web page fragment "Hello tangerine" was copied, with a class name "marker" in its markup only
When the user searches for "marker"
Then the picker shows "No matches"
When the user searches for "hello tangerine" instead and taps Enter
Then the fragment is back on the clipboard, as HTML
```

**Test data**

- chose “Copy text and HTML” in “Tool to run”
- typed “&lt;span class="marker"&gt;Hello tangerine&lt;/s…” into “HTML”
- typed “Hello tangerine” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “marker” into “Text field of Shapeshifter”
- typed “m” into “Keys to hold, such as ctrl+v”
- typed “a” into “Keys to hold, such as ctrl+v”
- typed “r” into “Keys to hold, such as ctrl+v”
- typed “k” into “Keys to hold, such as ctrl+v”
- typed “e” into “Keys to hold, such as ctrl+v”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “h” into “Keys to hold, such as ctrl+v”
- typed “l” into “Keys to hold, such as ctrl+v”
- typed “o” into “Keys to hold, such as ctrl+v”
- typed “t” into “Keys to hold, such as ctrl+v”
- typed “n” into “Keys to hold, such as ctrl+v”
- typed “g” into “Keys to hold, such as ctrl+v”

**Steps** (60)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “&lt;span class="marker"&gt;Hello tangerine&lt;/s…” into “HTML”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “&lt;span class=&quot;marker&quot;&gt;Hello tangerine&lt;/s…” into “HTML”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Hello tangerine” into “Text”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Hello tangerine” into “Text”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: wait 1 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1 s">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.6 s after click “Hold down”">

11. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “space” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “s” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: wait 1 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 1 s">

19. after: click “Text field of Shapeshifter”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Text field of Shapeshifter”">

20. after: type “marker” into “Text field of Shapeshifter”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “marker” into “Text field of Shapeshifter”">

21. after: type “m” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “m” into “Keys to hold, such as ctrl+v”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Let go”">

27. after: click “Text field of Shapeshifter”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Text field of Shapeshifter”">

28. after: type “m” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “m” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “a” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: type “r” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “r” into “Keys to hold, such as ctrl+v”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: type “k” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “k” into “Keys to hold, such as ctrl+v”">

35. after: click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tap”">

36. after: type “e” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “e” into “Keys to hold, such as ctrl+v”">

37. after: click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Tap”">

38. after: type “r” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “r” into “Keys to hold, such as ctrl+v”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-40.png" width="512" alt="step 40: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

41. after: click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tap”">

42. after: type “h” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “h” into “Keys to hold, such as ctrl+v”">

43. after: click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Tap”">

44. after: type “e” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-44.png" width="512" alt="step 44: after: type “e” into “Keys to hold, such as ctrl+v”">

45. after: click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Tap”">

46. after: type “l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “l” into “Keys to hold, such as ctrl+v”">

47. after: click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Tap”">

48. after: click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: after: click “Tap”">

49. after: type “o” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “o” into “Keys to hold, such as ctrl+v”">

50. after: click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Tap”">

51. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-51.png" width="512" alt="step 51: after: type “space” into “Keys to hold, such as ctrl+v”">

52. after: click “Tap”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Tap”">

53. after: type “t” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-53.png" width="512" alt="step 53: after: type “t” into “Keys to hold, such as ctrl+v”">

54. after: click “Tap”<br>
   <img src="step-54.png" width="512" alt="step 54: after: click “Tap”">

55. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-55.png" width="512" alt="step 55: after: type “a” into “Keys to hold, such as ctrl+v”">

56. after: click “Tap”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Tap”">

57. after: type “n” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: after: type “n” into “Keys to hold, such as ctrl+v”">

58. after: click “Tap”<br>
   <img src="step-58.png" width="512" alt="step 58: after: click “Tap”">

59. after: type “g” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-59.png" width="512" alt="step 59: after: type “g” into “Keys to hold, such as ctrl+v”">

60. after: click “Tap”<br>
   <img src="step-60.png" width="512" alt="step 60: after: click “Tap”">

**The screen it ended on**, after: type “e” into “Keys to hold, such as ctrl+v”

<img src="final.png" width="512" alt="copied HTML is searched by its words, not its markup: the final screen">
