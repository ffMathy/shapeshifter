# PreviewCard · text of several lines

✅ **Holds.** With the picker open, the preview card shows "line one of three", "line two of three" and "line three of three" as three separate lines, and its bottom strip says "3 lines · 55 characters".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: text of several lines
Given "line one of three", "line two of three" and "line three of three" were copied as one text on three lines
Then the card shows the three lines as three lines, and the strip says "3 lines · 55 characters"
```

**Test data**

- typed “line one of three
line two of three
lin…” into “Text field of Avalonia Application”
- chose “Empty the text editor” in “Tool to run”
- typed “line one of three” into “Text field of Avalonia Application”
- typed “Return” into “Keys to hold, such as ctrl+v”
- typed “line two of three” into “Text field of Avalonia Application”
- typed “line two of three”
- chose “Copy text” in “Tool to run”
- typed “line one of three
line two of three
lin…” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "line one of three\nline two of three\nline three of three" copied with the desktop tool "Copy text"

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “line one of three
line two of three
lin…” into “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “line one of three
line two of three
lin…” into “Text field of Avalonia Application”">

3. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Empty the text editor” in “Tool to run”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “line one of three” into “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “line one of three” into “Text field of Avalonia Application”">

6. after: type “Return” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Return” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. after: type “line two of three”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “line two of three”">

9. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Copy text” in “Tool to run”">

10. after: type “line one of three
line two of three
lin…” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “line one of three
line two of three
lin…” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Hold down”">

14. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Hold down”">

15. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Hold down”">

16. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text of several lines: the final screen">
