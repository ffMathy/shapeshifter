# OpenPicker · the picker never takes the keyboard focus

✅ **Holds.** While Ctrl+V was held, the picker appeared and the "Shapeshifter E2E Target" window stayed active, with a blue title bar and its text box keeping the caret. After Escape the picker closed, and once Ctrl+V was released the target window is still the active one: its title bar is still blue and no picker is shown.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the picker never takes the keyboard focus
Given a text box in another app has the focus
When the user holds Ctrl+V until the picker appears
Then the other app still has the focus
And it still has it after Escape closes the picker
```

**Test data**

- typed “focus check word zebra42” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- copied the text "focus check word zebra42" so the picker had an item to show

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “focus check word zebra42” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “focus check word zebra42” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Hold down”">

10. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Hold down”">

11. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “escape” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Tap”">

15. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Tap”">

16. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Tap”">

17. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Tap”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="the picker never takes the keyboard focus: the final screen">
