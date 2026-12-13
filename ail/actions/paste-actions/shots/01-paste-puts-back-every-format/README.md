# PasteActions · Paste puts back every format

✅ **Holds.** After holding Ctrl+V, tapping Down to choose "rich" and letting go, the text editor shows "rich". Reading the clipboard shows the formats UTF8_STRING, text/plain and text/html, with Text: rich and HTML: &lt;b&gt;rich&lt;/b&gt;, which is what was copied.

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

**Steps** (26)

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

9. after: click “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Text field of Avalonia Application”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Hold down”">

12. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Hold down”">

13. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Hold down”">

14. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after click “Hold down”">

15. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after click “Hold down”">

16. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3.1 s after click “Hold down”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “down” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.6 s after click “Let go”">

22. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Let go”">

23. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after click “Let go”">

24. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after click “Let go”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste puts back every format: the final screen">
