# PasteActions · Paste as file turns an image into an image file

✅ **Holds.** After Paste as file and letting go of Ctrl, Read the clipboard shows formats TARGETS MULTIPLE text/uri-list with one file, "Image 2026-12-12 05.53.11.png" (132 bytes), and the picture is a 4x3 PNG, the size of the copied image.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Paste as file turns an image into an image file
Given a PNG image was copied
When the user opens its actions, chooses "Paste as file" and lets go of Ctrl
Then the clipboard holds one file, "Image <date> <time>.png", showing that image at its size
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- a 4x3 PNG picture copied with the "Copy a picture" desktop tool

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. 👁 watched, 0.5 s after click “Paste as file”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Paste as file”">

11. 👁 watched, 1 s after click “Paste as file”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Paste as file”">

12. 👁 watched, click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, click “Let go”">

13. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Let go”">

14. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Let go”">

15. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Let go”">

16. 👁 watched, choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, choose “Read the clipboard” in “Tool to run”">

17. after: click “Paste as file”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Paste as file”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as file turns an image into an image file: the final screen">
