# ActionsList · moving into the actions

✅ **Holds.** After tapping Right, "Paste" has a 2-pixel ring in the accent blue, with its title and icon in the accent. The "Image · 4 × 3" history row keeps only a faint light-blue tint.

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
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a 4 × 3 picture copied to the clipboard with the "Copy a picture" desktop tool, so the picker showed it as the chosen history item (picker opened by holding ctrl+v in the text editor)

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

6. after: wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1.5 s">

7. after: click “Let go”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Let go”">

8. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Click the text editor's text box” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1.5 s">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Hold down”">

19. after: click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Hold down”">

20. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="moving into the actions: the final screen">
