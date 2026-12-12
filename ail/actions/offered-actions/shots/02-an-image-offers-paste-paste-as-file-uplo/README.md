# OfferedActions · an image offers Paste, Paste as file, Upload and paste link, and Pin

✅ **Holds.** With the copied 4 × 3 image open in the picker, its Actions list shows exactly "Paste", "Paste as file", "Upload and paste link", "Pin to clipboard", in that order.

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
- chose “Read the clipboard” in “Tool to run”
- a 4 × 3 picture copied with the desktop tool "Copy a picture" from the Shapeshifter E2E Target window

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. 👁 watched, wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, wait 1.5 s">

10. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after wait 1.5 s">

11. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after wait 1.5 s">

12. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after wait 1.5 s">

13. 👁 watched, click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Let go”">

14. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Let go”">

15. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Let go”">

16. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Let go”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Read the clipboard” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: click “Text field of Avalonia Application”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Text field of Avalonia Application”">

21. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.8 s after click “Hold down”">

22. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Hold down”">

23. 👁 watched, 2.4 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.4 s after click “Hold down”">

24. 👁 watched, 3.2 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3.2 s after click “Hold down”">

25. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an image offers Paste, Paste as file, Upload and paste link, and Pin: the final screen">
