# OpenPicker · the picker opens centred near the top of the screen

✅ **Holds.** On the second hold of Ctrl+V, with the history "zephyr4790" and "centred" already shown once, the picker spans x 210–814 on the 1024-wide screen, so its centre is at 512, the screen's centre. Its top edge is at about y 97–98. The working area ends at the xfce panel at about y 614, and 16 % of 614 is about 98.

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
- typed “zephyr4790” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- clipboard history: "centred", then the unique word "zephyr4790"
- the picker shown once before (Ctrl+V held, then let go) with the same history

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “centred” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “centred” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “zephyr4790” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “zephyr4790” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Hold down”">

13. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Hold down”">

14. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the picker opens centred near the top of the screen: the final screen">
