# OpenPicker · the picker opens centred near the top of the screen

✅ **Holds.** On the second showing for the same history ("zephyrquill7731" and "centred"), the picker runs from x≈210 to x≈814, so it is centred across the 1024-wide screen. Its top edge is at y≈97 of the ≈614-pixel working area above the xfce panel, which is about 15.8 %, within a pixel or two of 16 % down. Note: the picker also ends at about the working area's bottom (y≈613), so it just fits at its usual place.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the picker opens centred near the top of the screen
Given "centred" and a unique word were copied, and the picker was shown once before for the same history
When the user holds Ctrl+V until the picker appears
Then the picker is centred across the screen, with its top edge 16 % of the way down
```

**Test data**

- typed “centred” into “Text”
- typed “zephyrquill7731” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied the text "centred", then the unique word "zephyrquill7731"
- showed the picker once by holding Ctrl+V and letting go, then held Ctrl+V again for the measured showing

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “centred” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “centred” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “zephyrquill7731” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “zephyrquill7731” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Hold down”">

14. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Hold down”">

15. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Hold down”">

16. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after click “Hold down”">

17. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.5 s after click “Hold down”">

18. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the picker opens centred near the top of the screen: the final screen">
