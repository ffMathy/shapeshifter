# PreviewCard · text of several lines

✅ **Holds.** With Ctrl+V held, the picker shows the chosen item's preview card with "line one of three", "line two of three" and "line three of three" on three separate lines. The strip at its bottom says "3 lines · 55 characters".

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
- typed “line one of three
line two of three
lin…” into “line one of three”
- typed “line one of three
line two of three
lin…”
- typed “
line two of three
line three of three”
- typed “line two of three
line three of three”
- chose “Copy text” in “Tool to run”
- typed “line one of three
line two of three
lin…” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "line one of three\nline two of three\nline three of three" copied to the clipboard with the desktop tool "Copy text"

**Steps** (23)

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

5. after: click “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Text field of Avalonia Application”">

6. after: type “line one of three” into “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “line one of three” into “Text field of Avalonia Application”">

7. after: type “Return” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Return” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: type “line one of three
line two of three
lin…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “line one of three
line two of three
lin…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: click “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Text field of Avalonia Application”">

12. after: type “line one of three” into “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “line one of three” into “Text field of Avalonia Application”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “
line two of three
line three of three”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “
line two of three
line three of three”">

15. after: type “line two of three
line three of three”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “line two of three
line three of three”">

16. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Copy text” in “Tool to run”">

17. after: type “line one of three
line two of three
lin…” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “line one of three
line two of three
lin…” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Hold down”">

21. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Hold down”">

22. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Hold down”">

23. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text of several lines: the final screen">
