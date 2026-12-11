# PasteActions · Paste puts back every format

✅ **Holds.** After holding Ctrl+V, tapping Down and letting go, the target text box shows "rich". Reading the clipboard gives text "rich" in text/plain, UTF8_STRING and STRING, plus text/html. So "rich" holds both plain text and its formatting, as when it was copied, not only the later "plain".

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- "rich" copied as text with HTML &lt;b&gt;rich&lt;/b&gt;, then "plain" copied as plain text

**Steps** (29)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Copy text and HTML” in “Tool to run”">

2. before: type “rich” into “Text”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “rich” into “Text”">

3. before: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “&lt;b&gt;rich&lt;/b&gt;” into “HTML”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: choose “Copy text” in “Tool to run”<br>
   <img src="step-05.png" width="320" alt="step 5: before: choose “Copy text” in “Tool to run”">

6. before: type “plain” into “Text”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “plain” into “Text”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 1 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1 s">

9. before: click<br>
   <img src="step-09.png" width="320" alt="step 9: before: click">

10. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. before: click “Hold down”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Hold down”">

12. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 0.5 s after click “Hold down”">

13. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1 s after click “Hold down”">

14. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.5 s after click “Hold down”">

15. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 2 s after click “Hold down”">

16. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 2.5 s after click “Hold down”">

17. 👁 watched, type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, type “down” into “Keys to hold, such as ctrl+v”">

18. before: click “Tap”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Tap”">

19. before: wait 1 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1 s">

20. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. before: click “Let go”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Let go”">

22. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 0.6 s after click “Let go”">

23. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 1 s after click “Let go”">

24. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 1.5 s after click “Let go”">

25. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 2 s after click “Let go”">

26. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 2.5 s after click “Let go”">

27. 👁 watched, choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, choose “Read the clipboard” in “Tool to run”">

28. before: click “Run tool”<br>
   <img src="step-28.png" width="320" alt="step 28: before: click “Run tool”">

29. before: wait 1.5 s<br>
   <img src="step-29.png" width="320" alt="step 29: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Paste puts back every format: the final screen">
