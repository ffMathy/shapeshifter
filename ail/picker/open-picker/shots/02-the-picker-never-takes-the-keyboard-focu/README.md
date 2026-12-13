# OpenPicker · the picker never takes the keyboard focus

✅ **Holds.** Holding Ctrl+V in the target app's text box opened the picker, and the target kept the focus: its title bar stayed active and the caret kept blinking. After tapping Escape the picker closed, the status says "Tapped Escape", and the target window is still active with the caret blinking in its text box (watched screens 2 and 4).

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

- typed “focus check” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- the text "focus check" copied to the clipboard, with the target app's text box focused

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “focus check” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “focus check” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.6 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Hold down”">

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

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the picker never takes the keyboard focus: the final screen">
