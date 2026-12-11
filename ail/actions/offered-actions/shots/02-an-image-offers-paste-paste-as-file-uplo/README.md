# OfferedActions · an image offers Paste, Paste as file, Upload and paste link, and Pin

✅ **Holds.** With Ctrl+V held, the Shapeshifter picker shows the copied "Image · 4 × 3". Its Actions list reads "Paste", "Paste as file" ("Saves this image to a .png file and pastes the file."), "Upload and paste link", "Pin to clipboard", in that order, with nothing else.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an image offers Paste, Paste as file, Upload and paste link, and Pin
Given an image was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Pin to clipboard"
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a 4 × 3 picture copied with the desktop tool "Copy a picture" from Shapeshifter E2E Target

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, wait 1.5 s">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. 👁 watched, 0.6 s after wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.6 s after wait 2 s">

11. 👁 watched, 1.1 s after wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after wait 2 s">

12. 👁 watched, 1.6 s after wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after wait 2 s">

13. 👁 watched, click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Let go”">

14. after: wait 2 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 2 s">

15. after: click “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Avalonia Application”">

16. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Hold down”">

17. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Hold down”">

18. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Hold down”">

19. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after click “Hold down”">

20. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.6 s after click “Hold down”">

21. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an image offers Paste, Paste as file, Upload and paste link, and Pin: the final screen">
