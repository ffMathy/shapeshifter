# OpenPicker · the picker is placed for the size it had the time before

✅ **Holds.** The tall picker (640 × 400 image chosen) had its top edge at about y≈52 and its bottom at the screen's bottom (~613). After copying "short" and holding Ctrl+V, the picker shows "short" chosen with "5 characters". It is shorter, with its bottom at about y≈568, and its top edge is again at about y≈52. That is where the tall one was placed, and higher than 16 % down (≈98 px of a ~613 px working area).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the picker is placed for the size it had the time before
Given the picker was last shown tall, with an image chosen
And then a short text was copied
When the user holds Ctrl+V until the picker appears
Then the shorter picker opens where the tall one was placed, higher than 16 % down
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “640” into “Width in pixels (empty: 4)”
- typed “400” into “Height in pixels (empty: 3)”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy text” in “Tool to run”
- typed “short” into “Text”
- a 640 × 400 picture copied, then the picker shown for it by holding Ctrl+V
- the text "short" copied afterwards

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

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after click “Hold down”">

12. 👁 watched, click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, click “Let go”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Copy text” in “Tool to run”">

15. after: type “short” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “short” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Hold down”">

18. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Hold down”">

19. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Hold down”">

20. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Hold down”">

21. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after click “Hold down”">

22. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the picker is placed for the size it had the time before: the final screen">
