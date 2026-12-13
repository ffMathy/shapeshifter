# PreviewCard · a colour

✅ **Holds.** With "#2c5497" copied and the picker held open, that row is the chosen one. It is the only item, so the choice is already on it. The preview card shows a blue square swatch next to "#2C5497", and the strip along its bottom says "rgb(44, 84, 151)".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a colour
Given "#2c5497" was copied
When the user moves the choice to it
Then the card shows a blue square and "#2C5497", and the strip says "rgb(44, 84, 151)"
```

**Test data**

- typed “#2c5497” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Set the screen size” in “Tool to run”
- typed “1280” into “Width in pixels, such as 1000”
- typed “1024” into “Height in pixels, such as 1000”
- the copied text "#2c5497" as the only history item; the screen was set to 1280 × 1024 so the picker fits with its card

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “#2c5497” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “#2c5497” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after click “Hold down”">

8. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Hold down”">

9. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Set the screen size” in “Tool to run”">

13. after: type “1280” into “Width in pixels, such as 1000”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “1280” into “Width in pixels, such as 1000”">

14. after: type “1024” into “Height in pixels, such as 1000”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “1024” into “Height in pixels, such as 1000”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 3 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 3 s">

17. after: type “#2c5497” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “#2c5497” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: click “Text field of Avalonia Application”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Text field of Avalonia Application”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.8 s after click “Hold down”">

22. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Hold down”">

23. 👁 watched, 2.4 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.4 s after click “Hold down”">

24. 👁 watched, 3.2 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3.2 s after click “Hold down”">

25. 👁 watched, 4.1 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a colour: the final screen">
