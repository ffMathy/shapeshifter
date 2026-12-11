# PasteActions · Paste as file turns an image into an image file

❌ **Does not hold.** After choosing "Paste as file" and letting go of Ctrl, the clipboard read twice says "Formats: TARGETS MULTIPLE image/png · Picture (image/png): 4x3". It holds the picture as image/png and offers no file (no text/uri-list naming "Image &lt;date&gt; &lt;time&gt;.png"). The spec says the clipboard holds one file, "Image &lt;date&gt; &lt;time&gt;.png", showing that image at its size.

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
- a 4x3 PNG picture copied with the desktop tool "Copy a picture"

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: click “Paste as file”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Paste as file”">

7. after: click “Let go”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Let go”">

8. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Read the clipboard” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as file turns an image into an image file: the final screen">
