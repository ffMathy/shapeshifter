# OpenPicker · a picker too tall for its usual place moves up to end at the bottom of the screen

✅ **Holds.** On the second showing, the picker with the 640 × 400 image preview reaches from about y=52 to y=613. Its bottom edge is the bottom of the screen's working area, right where the xfce panel along the bottom starts. That puts it higher than 16 % down. Horizontally it spans about x=210–814 on the 1024-wide screen, centred at 512, so it is still centred across the screen.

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
- a 640 × 400 picture copied with the "Copy a picture" tool, the picker shown once with Ctrl+V held, then shown again

**Steps** (33)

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

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, wait 2 s">

11. 👁 watched, 1 s after wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after wait 2 s">

12. 👁 watched, 2 s after wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after wait 2 s">

13. 👁 watched, 3 s after wait 2 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after wait 2 s">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after click “Hold down”">

18. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after click “Hold down”">

19. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 4 s after click “Hold down”">

20. after: click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Hold down”">

21. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Let go”">

22. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Let go”">

23. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after click “Let go”">

24. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Let go”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.5 s after click “Hold down”">

27. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.1 s after click “Hold down”">

28. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Hold down”">

29. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2 s after click “Hold down”">

30. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.6 s after click “Hold down”">

31. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3 s after click “Hold down”">

32. 👁 watched, 3.5 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 3.5 s after click “Hold down”">

33. 👁 watched, 4.1 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 4.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a picker too tall for its usual place moves up to end at the bottom of the screen: the final screen">
