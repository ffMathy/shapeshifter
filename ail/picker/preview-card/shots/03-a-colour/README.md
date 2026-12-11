# PreviewCard · a colour

✅ **Holds.** The choice is on the only row, "#2c5497". The preview card shows a large blue square swatch next to "#2C5497" in capitals, and its strip says "rgb(44, 84, 151)".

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
- the text "#2c5497" copied from the desktop tools, the only item in the history

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “#2c5497” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “#2c5497” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: click “Let go”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Let go”">

7. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Set the screen size” in “Tool to run”">

8. after: type “1920” into “Width in pixels, such as 1000”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “1920” into “Width in pixels, such as 1000”">

9. after: type “1080” into “Height in pixels, such as 1000”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “1080” into “Height in pixels, such as 1000”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 3 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 3 s">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “#2c5497” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “#2c5497” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a colour: the final screen">
