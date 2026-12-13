# ActionsList · moving into the actions

✅ **Holds.** After tapping Right (status "Tapped Right") with Ctrl still held, the "Paste" entry is ringed in the blue accent colour (2-pixel outline, check mark at the end). The image's history row "Image · 4 × 3" keeps only a faint pale-blue tint.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: moving into the actions
Given the picker is up with an image chosen
When the user taps Right
Then "Paste" is ringed in the accent colour and the image's row keeps only a faint tint
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a 4 × 3 picture copied with the "Copy a picture" tool, chosen in the picker opened by holding ctrl+v

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: click “Let go”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Let go”">

7. after: click “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Text field of Avalonia Application”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Hold down”">

10. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Hold down”">

15. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.1 s after click “Hold down”">

16. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Tap”">

19. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.1 s after click “Tap”">

20. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="moving into the actions: the final screen">
