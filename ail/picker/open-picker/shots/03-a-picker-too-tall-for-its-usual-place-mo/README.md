# OpenPicker · a picker too tall for its usual place moves up to end at the bottom of the screen

✅ **Holds.** With the 640 × 400 image copied and the picker shown once before, holding Ctrl+V opened the picker with its preview. Its bottom edge (about y 613) is the bottom of the working area, just above the xfce panel. It spans x 210 to 814, centred on the 1024-wide screen. Its top is at about y 52, higher than 16 % down (about y 98), so it moved up to end at the screen's bottom.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picker too tall for its usual place moves up to end at the bottom of the screen
Given a 640 × 400 image was copied, so the picker with its preview is taller than 84 % of the screen, and it was shown once before
When the user holds Ctrl+V until the picker appears
Then the picker's bottom edge is the screen's bottom edge, and it is still centred across the screen
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “640” into “Width in pixels (empty: 4)”
- typed “400” into “Height in pixels (empty: 3)”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “Escape” into “Keys to hold, such as ctrl+v”
- a 640 × 400 red-to-blue picture copied from the Shapeshifter E2E Target window
- the picker shown once with Ctrl+V and cancelled with Escape before the checked showing

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: type “640” into “Width in pixels (empty: 4)”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “640” into “Width in pixels (empty: 4)”">

4. after: type “400” into “Height in pixels (empty: 3)”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “400” into “Height in pixels (empty: 3)”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: type “Escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Escape” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Hold down”">

18. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Hold down”">

19. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Hold down”">

20. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Hold down”">

21. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.6 s after click “Hold down”">

22. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a picker too tall for its usual place moves up to end at the bottom of the screen: the final screen">
