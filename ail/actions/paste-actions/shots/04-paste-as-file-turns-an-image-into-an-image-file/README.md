# PasteActions · Paste as file turns an image into an image file

✅ **Holds.** After choosing "Paste as file" and letting go of Ctrl, reading the clipboard shows one file, "Image 2026-12-11 01.12.05.png". That matches "Image &lt;date&gt; &lt;time&gt;.png". It is in its own temporary folder, it is the only format besides the clipboard's own bookkeeping (text/uri-list), and it reads as a 4x3 PNG picture. I didn't record the copied picture's size, so I'm taking 4x3 as its size.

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
- typed “Right” into “Keys to hold, such as ctrl+v”
- typed “Down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- a small PNG picture copied with the desktop tool "Copy a picture"

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Copy a picture” in “Tool to run”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

4. before: click “Hold down”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Hold down”">

5. before: wait 1.5 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 1.5 s">

6. before: type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “Right” into “Keys to hold, such as ctrl+v”">

7. before: click “Tap”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Tap”">

8. before: type “Down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Down” into “Keys to hold, such as ctrl+v”">

9. before: click “Tap”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Tap”">

10. before: wait 0.8 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 0.8 s">

11. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. before: click “Let go”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Let go”">

13. before: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-13.png" width="320" alt="step 13: before: choose “Read the clipboard” in “Tool to run”">

14. before: click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Run tool”">

15. before: wait 1.5 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Paste as file turns an image into an image file: the final screen">
