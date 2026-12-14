# PreviewCard · text of several lines

✅ **Holds.** With the picker open and the copied text chosen, the card shows "line one of three", "line two of three" and "line three of three" as three separate lines, and its strip says "3 lines · 55 characters".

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
- typed “line one of three
line two of three
lin…” into “Text”
- chose “Read the clipboard” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- one text of three lines ("line one of three" / "line two of three" / "line three of three") copied to the clipboard

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Text field of Avalonia Application”">

3. after: type “line one of three
line two of three
lin…” into “Text field of Avalonia Application”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “line one of three
line two of three
lin…” into “Text field of Avalonia Application”">

4. after: type “line one of three
line two of three
lin…” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “line one of three
line two of three
lin…” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Read the clipboard” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.6 s after click “Hold down”">

12. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text of several lines: the final screen">
