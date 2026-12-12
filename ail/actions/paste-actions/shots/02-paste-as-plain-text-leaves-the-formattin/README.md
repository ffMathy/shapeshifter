# PasteActions · Paste as plain text leaves the formatting out

✅ **Holds.** After choosing "Paste as plain text" and letting go of Ctrl, the editor's text field shows "styled". Read the clipboard reports only plain-text formats (TARGETS MULTIPLE UTF16_STRING UTF8_STRING text/plain text/plain;charset=utf-8 STRING), with no HTML format, and the text is "styled".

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
- "styled" copied as text with HTML "&lt;b&gt;styled&lt;/b&gt;"

**Steps** (15)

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

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. 👁 watched, click “Paste as plain text”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, click “Paste as plain text”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Let go”">

12. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Let go”">

13. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Let go”">

14. 👁 watched, choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, choose “Read the clipboard” in “Tool to run”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as plain text leaves the formatting out: the final screen">
