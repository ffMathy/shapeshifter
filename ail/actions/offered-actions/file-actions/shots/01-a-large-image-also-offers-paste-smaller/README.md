# FileActions · a large image also offers Paste smaller image

✅ **Holds.** With the 2400 × 1300 image selected in the history, its Actions list shows exactly "Paste", "Paste as file", "Upload and paste link", "Paste smaller image" and "Pin to clipboard", in that order. "Paste smaller image" says it scales the image down to 1920 × 1040.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a large image also offers Paste smaller image
Given an image of 2400 × 1300 pixels was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste smaller image", "Pin to clipboard"
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “2400” into “Width in pixels (empty: 4)”
- typed “1300” into “Height in pixels (empty: 3)”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a 2400 × 1300 picture copied with the desktop 'Copy a picture' tool

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: type “2400” into “Width in pixels (empty: 4)”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “2400” into “Width in pixels (empty: 4)”">

4. after: type “1300” into “Height in pixels (empty: 3)”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “1300” into “Height in pixels (empty: 3)”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Copied · 1 item in your history”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Copied · 1 item in your history”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: click “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Text field of Avalonia Application”">

13. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Hold down”">

14. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Hold down”">

15. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a large image also offers Paste smaller image: the final screen">
