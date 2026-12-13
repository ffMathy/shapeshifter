# OfferedActions · an image offers Paste, Paste as file, Upload and paste link, and Pin

✅ **Holds.** After copying a 4×3 picture, holding Ctrl+V and tapping Right, the Actions list shows exactly "Paste", "Paste as file", "Upload and paste link" and "Pin to clipboard", in that order, and nothing else.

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
- typed “right” into “Keys to hold, such as ctrl+v”
- a 4 × 3 picture copied with the "Copy a picture" desktop tool

**Steps** (23)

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

10. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Tap”">

11. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Tap”">

12. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Tap”">

13. 👁 watched, click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Let go”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.8 s after click “Hold down”">

16. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Hold down”">

17. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.3 s after click “Hold down”">

18. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

19. after: click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Hold down”">

20. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Tap”">

21. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Tap”">

22. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Tap”">

23. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="an image offers Paste, Paste as file, Upload and paste link, and Pin: the final screen">
