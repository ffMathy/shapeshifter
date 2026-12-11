# WhatSearchFinds · every word must occur, in any order, ignoring case and accents

✅ **Holds.** After searching "BRULEE creme" in the picker and tapping Enter, the text editor shows "Crème brûlée". The more recent "crème fraîche" was not pasted, so the search matched both words in any order, ignoring case and accents.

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “BRULEE creme” into “Text field of Shapeshifter”
- typed “shift+b” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied "Crème brûlée", then "crème fraîche", with the Copy text tool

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

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. after: click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Hold down”">

9. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “space” into “Keys to hold, such as ctrl+v”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “s” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: wait 1 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1 s">

15. after: click “Text field of Shapeshifter”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Shapeshifter”">

16. after: type “BRULEE creme” into “Text field of Shapeshifter”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “BRULEE creme” into “Text field of Shapeshifter”">

17. after: type “shift+b” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “shift+b” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: click “Text field of Shapeshifter”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Text field of Shapeshifter”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. after: click “Text field of Shapeshifter”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Text field of Shapeshifter”">

25. after: type “BRULEE creme” into “Text field of Shapeshifter”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “BRULEE creme” into “Text field of Shapeshifter”">

26. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “enter” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="every word must occur, in any order, ignoring case and accents: the final screen">
