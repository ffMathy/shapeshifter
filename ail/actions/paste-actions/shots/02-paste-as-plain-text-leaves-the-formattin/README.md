# PasteActions · Paste as plain text leaves the formatting out

✅ **Holds.** After choosing "Paste as plain text" and letting go of Ctrl, the target text field shows "styled". Reading the clipboard shows only plain-text formats (TARGETS MULTIPLE UTF16_STRING UTF8_STRING text/plain text/plain;charset=utf-8 STRING) with text "styled", and no text/html format.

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
- typed “Right” into “Keys to hold, such as ctrl+v”
- typed “Down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- "styled" copied with formatting: plain text "styled" plus HTML "&lt;b&gt;styled&lt;/b&gt;"

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “styled” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “styled” into “Text”">

4. after: type “&lt;b&gt;styled&lt;/b&gt;” into “HTML”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “&lt;b&gt;styled&lt;/b&gt;” into “HTML”">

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

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: click “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Avalonia Application”">

16. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Hold down”">

17. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Hold down”">

18. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Hold down”">

19. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Hold down”">

20. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.6 s after click “Hold down”">

21. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3.1 s after click “Hold down”">

22. 👁 watched, 3.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3.6 s after click “Hold down”">

23. 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”">

24. after: click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Hold down”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. after: type “Down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “Down” into “Keys to hold, such as ctrl+v”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Let go”">

30. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. after: click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Let go”">

32. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-32.png" width="512" alt="step 32: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as plain text leaves the formatting out: the final screen">
