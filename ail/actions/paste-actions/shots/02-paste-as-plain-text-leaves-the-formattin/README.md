# PasteActions · Paste as plain text leaves the formatting out

✅ **Holds.** After choosing "Paste as plain text" and letting go of Ctrl, the text box reads "styled". Reading the clipboard shows only the formats TARGETS, MULTIPLE, UTF16_STRING, UTF8_STRING, text/plain, text/plain;charset=utf-8 and STRING, with the text "styled". There is no text/html, so it is only the plain text "styled".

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
- "styled" copied as text plus the HTML "&lt;b&gt;styled&lt;/b&gt;"

**Steps** (16)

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

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: press ArrowRight on “Release to paste”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press ArrowRight on “Release to paste”">

13. after: press ArrowDown on “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press ArrowDown on “Text field of Avalonia Application”">

14. after: press ArrowDown on “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press ArrowDown on “Text field of Avalonia Application”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as plain text leaves the formatting out: the final screen">
