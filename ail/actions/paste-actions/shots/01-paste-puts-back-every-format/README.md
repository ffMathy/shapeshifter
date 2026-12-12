# PasteActions · Paste puts back every format

✅ **Holds.** After holding Ctrl+V until the picker appeared, tapping Down and letting go, the editor's text box shows "rich". Reading the clipboard shows formats including text/plain and text/html, with Text: "rich" and HTML: "&lt;b&gt;rich&lt;/b&gt;". That matches how it was copied, plain text and formatting both.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Paste puts back every format
Given "rich" was copied with formatting, and then "plain"
When the user holds Ctrl+V until the picker appears, taps Down and lets go of Ctrl
Then "rich" is pasted
And the clipboard holds "rich" both as plain text and with its formatting, as when it was copied
```

**Test data**

- chose “Copy text and HTML” in “Tool to run”
- typed “rich” into “Text”
- typed “&lt;b&gt;rich&lt;/b&gt;” into “HTML”
- chose “Copy text” in “Tool to run”
- typed “plain” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- "rich" copied as text and HTML (&lt;b&gt;rich&lt;/b&gt;)
- then "plain" copied as plain text

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “rich” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “rich” into “Text”">

4. after: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “plain” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “plain” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Click the text editor's text box” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Hold down”">

13. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Hold down”">

14. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Hold down”">

15. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Hold down”">

16. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.5 s after click “Hold down”">

17. 👁 watched, type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, type “down” into “Keys to hold, such as ctrl+v”">

18. after: click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Hold down”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Let go”">

21. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Let go”">

22. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Let go”">

23. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Let go”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

26. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.5 s after click “Let go”">

27. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after click “Let go”">

28. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Let go”">

29. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2 s after click “Let go”">

30. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.5 s after click “Let go”">

31. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3 s after click “Let go”">

32. after: click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Let go”">

33. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-33.png" width="512" alt="step 33: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste puts back every format: the final screen">
