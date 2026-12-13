# PreviewCard · text of several lines

✅ **Holds.** With the three-line text chosen, the card shows "line one of three", "line two of three" and "line three of three" as three separate lines, and the strip below says "3 lines · 55 characters".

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “line one of three
line two of three
lin…” into “Text”
- a three-line text "line one of three" / "line two of three" / "line three of three" copied with the desktop's Copy text tool (an earlier copy from the editor lost its line breaks and is the second history row)

**Steps** (19)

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

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Hold down”">

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “line one of three
line two of three
lin…” into “Text”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “line one of three
line two of three
lin…” into “Text”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.8 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.3 s after click “Hold down”">

19. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text of several lines: the final screen">
