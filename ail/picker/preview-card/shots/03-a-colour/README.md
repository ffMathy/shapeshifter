# PreviewCard · a colour

✅ **Holds.** With the copied "#2c5497" row chosen (it is the only row, so the choice is already on it), the preview card shows a large blue square next to "#2C5497" in capitals, and the strip below says "rgb(44, 84, 151)".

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
- typed “1920” into “Width in pixels, such as 1000”
- typed “1080” into “Height in pixels, such as 1000”
- the text "#2c5497" copied with the desktop Copy text tool, after Shapeshifter restarted at 1920 × 1080

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “#2c5497” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “#2c5497” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Set the screen size” in “Tool to run”">

12. after: type “1920” into “Width in pixels, such as 1000”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “1920” into “Width in pixels, such as 1000”">

13. after: type “1080” into “Height in pixels, such as 1000”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “1080” into “Height in pixels, such as 1000”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 3 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 3 s">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.8 s after click “Hold down”">

18. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Hold down”">

19. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.3 s after click “Hold down”">

20. 👁 watched, click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, click “Let go”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: type “#2c5497” into “Text”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “#2c5497” into “Text”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.8 s after click “Hold down”">

25. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Hold down”">

26. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.3 s after click “Hold down”">

27. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a colour: the final screen">
