# WhatSearchFinds · every word must occur, in any order, ignoring case and accents

✅ **Holds.** "crème fraîche" was the newest copy. After searching "BRULEE creme" in the picker and pressing Enter, the E2E Target text box, which was empty before, now shows "Crème brûlée". The search matched both words in any order, ignoring case and accents, and pasted that item.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: every word must occur, in any order, ignoring case and accents
Given "Crème brûlée" and then "crème fraîche" were copied
When the user searches for "BRULEE creme" and taps Enter
Then "Crème brûlée" is pasted
```

**Test data**

- typed “Crème brûlée” into “Text”
- typed “crème fraîche” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “BRULEE creme” into “Text field of Shapeshifter”
- chose “Read the clipboard” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied "Crème brûlée", then "crème fraîche" (copied again before the second attempt)

**Steps** (43)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Crème brûlée” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Crème brûlée” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “crème fraîche” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “crème fraîche” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Text field of Avalonia Application”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Hold down”">

12. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Hold down”">

13. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “space” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “s” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “BRULEE creme” into “Text field of Shapeshifter”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “BRULEE creme” into “Text field of Shapeshifter”">

22. after: press Enter on “Text field of Shapeshifter”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Enter on “Text field of Shapeshifter”">

23. after: wait 1.5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 1.5 s">

24. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-24.png" width="512" alt="step 24: after: choose “Read the clipboard” in “Tool to run”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “Copy text” in “Tool to run”">

27. after: type “crème fraîche” into “Text”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “crème fraîche” into “Text”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

29. after: click “Text field of Avalonia Application”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Text field of Avalonia Application”">

30. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.6 s after click “Hold down”">

32. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1 s after click “Hold down”">

33. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.5 s after click “Hold down”">

34. after: click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Hold down”">

35. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “space” into “Keys to hold, such as ctrl+v”">

36. after: click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Tap”">

37. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

38. after: click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Let go”">

39. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “s” into “Keys to hold, such as ctrl+v”">

40. after: click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Tap”">

41. after: type “BRULEE creme” into “Text field of Shapeshifter”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “BRULEE creme” into “Text field of Shapeshifter”">

42. after: press Enter on “Text field of Shapeshifter”<br>
   <img src="step-42.png" width="512" alt="step 42: after: press Enter on “Text field of Shapeshifter”">

43. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-43.png" width="512" alt="step 43: after: type “enter” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="every word must occur, in any order, ignoring case and accents: the final screen">
