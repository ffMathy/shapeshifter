# KeepFormats · rich text keeps its HTML

✅ **Holds.** After picking the rich item from the history and releasing Ctrl, the E2E target's text box shows "Rich bold and italic", and reading the clipboard reports text/html with HTML "&lt;b&gt;Rich bold&lt;/b&gt; and &lt;i&gt;italic&lt;/i&gt;", exactly the HTML that was copied.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: rich text keeps its HTML
Given a web page copied "Rich bold and italic" with its formatting as HTML
And "plain after rich" was copied after it
When the user picks the rich text from the history and pastes it
Then the text box shows "Rich bold and italic"
And the clipboard offers the same HTML, unchanged
```

**Test data**

- chose “Copy text and HTML” in “Tool to run”
- typed “Rich bold and italic” into “Text”
- typed “&lt;b&gt;Rich bold&lt;/b&gt; and &lt;i&gt;italic&lt;/i&gt;” into “HTML”
- chose “Copy text” in “Tool to run”
- typed “plain after rich” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “300” into “Text field of Shapeshifter”
- chose “Click the text editor's text box” in “Tool to run”
- chose “Read the clipboard” in “Tool to run”
- copied "Rich bold and italic" with HTML "&lt;b&gt;Rich bold&lt;/b&gt; and &lt;i&gt;italic&lt;/i&gt;"
- then copied plain text "plain after rich"

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “Rich bold and italic” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Rich bold and italic” into “Text”">

4. after: type “&lt;b&gt;Rich bold&lt;/b&gt; and &lt;i&gt;italic&lt;/i&gt;” into “HTML”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “&lt;b&gt;Rich bold&lt;/b&gt; and &lt;i&gt;italic&lt;/i&gt;” into “HTML”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “plain after rich” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “plain after rich” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: click<br>
   <img src="step-11.png" width="512" alt="step 11: after: click">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Hold down”">

14. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Hold down”">

15. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “v” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “300” into “Text field of Shapeshifter”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “300” into “Text field of Shapeshifter”">

22. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-22.png" width="512" alt="step 22: after: choose “Click the text editor's text box” in “Tool to run”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.5 s after click “Hold down”">

25. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.1 s after click “Hold down”">

26. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Hold down”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-29.png" width="512" alt="step 29: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="rich text keeps its HTML: the final screen">
