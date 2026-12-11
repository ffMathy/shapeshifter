# PasteGesture · keeping Ctrl held, each tap of V pastes again

✅ **Holds.** With Ctrl held, the first tap of V pasted "again" and the second tap made the editor show "againagain". No picker window appeared on any of the screens I watched. After letting go of Ctrl (status "Let go of ctrl", "No keys held"), the editor still shows "againagain", so nothing more was pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: keeping Ctrl held, each tap of V pastes again
Given "again" was copied
When the user holds Ctrl and taps V twice
Then "again" is pasted after the first tap, and again after the second
And the picker never appears
And letting go of Ctrl pastes nothing more
```

**Test data**

- typed “again” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- copied "again" to the clipboard with the Copy text tool

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “again” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “again” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Click the text editor's text box” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

7. after: click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Hold down”">

8. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.3 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.3 s after click “Tap”">

10. 👁 watched, 0.7 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.7 s after click “Tap”">

11. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Tap”">

12. 👁 watched, 1.3 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.3 s after click “Tap”">

13. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Tap”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. 👁 watched, 0.3 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.3 s after click “Tap”">

16. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Tap”">

17. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Tap”">

18. 👁 watched, 1.2 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.2 s after click “Tap”">

19. 👁 watched, type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, type “ctrl” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Let go”">

22. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Let go”">

23. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="keeping Ctrl held, each tap of V pastes again: the final screen">
