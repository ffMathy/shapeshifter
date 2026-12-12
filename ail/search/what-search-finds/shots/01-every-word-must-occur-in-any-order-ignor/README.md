# WhatSearchFinds · every word must occur, in any order, ignoring case and accents

✅ **Holds.** I copied "Crème brûlée" and then "crème fraîche". I opened the picker, searched for "BRULEE creme" and pressed Enter. The text editor, which was empty 0.5 s after Enter, now shows "Crème brûlée". The newer "crème fraîche" was not pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: every word must occur, in any order, ignoring case and accents
Given "Crème brûlée" and then "crème fraîche" were copied
When the user searches for "BRULEE creme" and taps Enter
Then "Crème brûlée" is pasted
```

**Test data**

- typed “Crème brûlée” into “Text”
- typed “crème fraîche” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “BRULEE creme” into “Text field of Shapeshifter”
- copied "Crème brûlée" and then "crème fraîche" with the desktop tool 'Copy text'

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Crème brûlée” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Crème brûlée” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “crème fraîche” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “crème fraîche” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click the text editor's text box” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Text field of Avalonia Application”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “space” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “s” into “Keys to hold, such as ctrl+v”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: type “BRULEE creme” into “Text field of Shapeshifter”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “BRULEE creme” into “Text field of Shapeshifter”">

23. 👁 watched, 0.5 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after press Enter on “Text field of Shapeshifter”">

24. 👁 watched, 1 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after press Enter on “Text field of Shapeshifter”">

25. 👁 watched, 1.6 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.6 s after press Enter on “Text field of Shapeshifter”">

26. 👁 watched, 2.1 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.1 s after press Enter on “Text field of Shapeshifter”">

**The screen it ended on**, after: press Enter on “Text field of Shapeshifter”

<img src="final.png" width="512" alt="every word must occur, in any order, ignoring case and accents: the final screen">
