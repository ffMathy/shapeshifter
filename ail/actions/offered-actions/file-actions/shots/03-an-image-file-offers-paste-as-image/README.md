# FileActions · an image file offers Paste as image

✅ **Holds.** With the copied red.png selected in the history, the Actions panel lists exactly "Paste", "Paste path", "Paste as image", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard", in that order. Nothing is missing and nothing extra is shown.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an image file offers Paste as image
Given one PNG file was copied in a file manager
When the user opens its actions
Then they are "Paste", "Paste path", "Paste as image", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Save a picture file” in “Tool to run”
- typed “red.png” into “File name, such as red.png, or a full p…”
- typed “red” into “Colour, such as red”
- chose “Copy files” in “Tool to run”
- typed “red.png” into “File names of the files folder, or full…”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a PNG file red.png filled with red, saved and then copied as a file with the Copy files tool

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture file” in “Tool to run”">

3. after: type “red.png” into “File name, such as red.png, or a full p…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “red.png” into “File name, such as red.png, or a full p…”">

4. after: type “red” into “Colour, such as red”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “red” into “Colour, such as red”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy files” in “Tool to run”">

7. after: type “red.png” into “File names of the files folder, or full…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “red.png” into “File names of the files folder, or full…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Text field of Avalonia Application”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an image file offers Paste as image: the final screen">
