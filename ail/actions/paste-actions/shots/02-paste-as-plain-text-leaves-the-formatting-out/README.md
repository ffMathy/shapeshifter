# PasteActions · Paste as plain text leaves the formatting out

✅ **Holds.** After choosing "Paste as plain text" and letting go of Ctrl, the target text box went from "styled" to "styledstyled", so "styled" was pasted. Reading the clipboard then shows only plain-text formats (TARGETS MULTIPLE UTF16_STRING UTF8_STRING text/plain text/plain;charset=utf-8 STRING) with the text "styled". There is no text/html or other formatted format.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Paste as plain text leaves the formatting out
Given "styled" was copied with formatting
When the user opens its actions, chooses "Paste as plain text" and lets go of Ctrl
Then "styled" is pasted
And the clipboard holds only the plain text "styled"
```

**Test data**

- chose “Copy text and HTML” in “Tool to run”
- typed “styled” into “Text”
- typed “&lt;b&gt;styled&lt;/b&gt;” into “HTML”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- typed “Down” into “Keys to hold, such as ctrl+v”
- typed “Up” into “Keys to hold, such as ctrl+v”
- "styled" copied as text with HTML &lt;b&gt;styled&lt;/b&gt;, so it has formatting
- an earlier paste attempt had already put "styled" in the target text box before the run that was checked

**Steps** (42)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Copy text and HTML” in “Tool to run”">

2. before: type “styled” into “Text”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “styled” into “Text”">

3. before: type “&lt;b&gt;styled&lt;/b&gt;” into “HTML”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “&lt;b&gt;styled&lt;/b&gt;” into “HTML”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. before: click “Hold down”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Hold down”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 2 s after click “Hold down”">

11. before: click “Paste as plain text”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Paste as plain text”">

12. before: press ArrowDown<br>
   <img src="step-12.png" width="320" alt="step 12: before: press ArrowDown">

13. before: click “Let go”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Let go”">

14. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 0.5 s after click “Let go”">

15. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 1 s after click “Let go”">

16. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 1.5 s after click “Let go”">

17. 👁 watched, choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, choose “Read the clipboard” in “Tool to run”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: wait 1.5 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1.5 s">

20. before: click “Hold down”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Hold down”">

21. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 0.5 s after click “Hold down”">

22. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, press ArrowRight<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, press ArrowRight">

25. before: press ArrowDown<br>
   <img src="step-25.png" width="320" alt="step 25: before: press ArrowDown">

26. before: type “Down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="320" alt="step 26: before: type “Down” into “Keys to hold, such as ctrl+v”">

27. before: click “Tap”<br>
   <img src="step-27.png" width="320" alt="step 27: before: click “Tap”">

28. before: click “Tap”<br>
   <img src="step-28.png" width="320" alt="step 28: before: click “Tap”">

29. before: type “Up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="320" alt="step 29: before: type “Up” into “Keys to hold, such as ctrl+v”">

30. before: click “Tap”<br>
   <img src="step-30.png" width="320" alt="step 30: before: click “Tap”">

31. before: wait 0.8 s<br>
   <img src="step-31.png" width="320" alt="step 31: before: wait 0.8 s">

32. before: click “Let go”<br>
   <img src="step-32.png" width="320" alt="step 32: before: click “Let go”">

33. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 0.5 s after click “Let go”">

34. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 1 s after click “Let go”">

35. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 1.5 s after click “Let go”">

36. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

37. before: click “Let go”<br>
   <img src="step-37.png" width="320" alt="step 37: before: click “Let go”">

38. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 0.5 s after click “Let go”">

39. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, 1 s after click “Let go”">

40. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-40.png" width="320" alt="step 40: 👁 watched, 1.5 s after click “Let go”">

41. 👁 watched, click “Run tool”<br>
   <img src="step-41.png" width="320" alt="step 41: 👁 watched, click “Run tool”">

42. before: wait 1.5 s<br>
   <img src="step-42.png" width="320" alt="step 42: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Paste as plain text leaves the formatting out: the final screen">
