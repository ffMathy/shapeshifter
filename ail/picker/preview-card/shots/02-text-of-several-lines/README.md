# PreviewCard · text of several lines

✅ **Holds.** With the picker open on the newest item, the preview card shows "line one of three", "line two of three" and "line three of three" on three separate lines, and the strip says "3 lines · 55 characters".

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
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “ctrl+c” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy text” in “Tool to run”
- typed “line one of three
line two of three
lin…” into “Text”
- a three-line text "line one of three\nline two of three\nline three of three" copied with the desktop 'Copy text' tool
- an earlier one-line copy of the same words (spaces instead of line breaks), left as the second history item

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

3. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

4. after: click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tap”">

5. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

6. after: click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tap”">

7. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Read the clipboard” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Hold down”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Hold down”">

13. 👁 watched, click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Let go”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Copy text” in “Tool to run”">

16. after: type “line one of three
line two of three
lin…” into “Text”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “line one of three
line two of three
lin…” into “Text”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.5 s after click “Hold down”">

19. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.1 s after click “Hold down”">

20. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Hold down”">

21. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after click “Hold down”">

22. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.5 s after click “Hold down”">

23. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text of several lines: the final screen">
