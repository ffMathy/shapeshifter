# PasteGesture · keeping Ctrl held, each tap of V pastes again

✅ **Holds.** Holding Ctrl, the first tap of V pasted "again" and the second pasted it again, so the text box shows "againagain". No picker window appeared on any screen. After letting go of Ctrl the text box stayed "againagain" on all watched screens, so nothing more was pasted.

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
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- "again" copied to the clipboard with the Copy text tool

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “again” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “again” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.3 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.3 s after click “Tap”">

9. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Tap”">

10. 👁 watched, 0.9 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.9 s after click “Tap”">

11. 👁 watched, 1.2 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.2 s after click “Tap”">

12. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Tap”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. 👁 watched, 0.3 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.3 s after click “Tap”">

15. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Tap”">

16. 👁 watched, 0.9 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.9 s after click “Tap”">

17. 👁 watched, 1.2 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.2 s after click “Tap”">

18. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Tap”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Let go”">

22. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Let go”">

23. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Let go”">

24. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="keeping Ctrl held, each tap of V pastes again: the final screen">
