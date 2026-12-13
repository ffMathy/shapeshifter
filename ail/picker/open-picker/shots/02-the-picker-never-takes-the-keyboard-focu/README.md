# OpenPicker · the picker never takes the keyboard focus

✅ **Holds.** While Ctrl+V was held the picker appeared, and the text editor's text box kept its blinking caret and active title bar. After tapping Escape the picker closed, and the editor ('Shapeshifter E2E Target') still has the focus: its title bar is still highlighted and the caret is still blinking in its text box.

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

- typed “focus check word” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “Escape” into “Keys to hold, such as ctrl+v”
- copied the text "focus check word" with the desktop tool, then clicked the text editor's text box so it had the focus

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “focus check word” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “focus check word” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Click the text editor's text box” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.6 s after click “Hold down”">

12. 👁 watched, type “Escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, type “Escape” into “Keys to hold, such as ctrl+v”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Tap”">

15. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Tap”">

16. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Tap”">

17. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the picker never takes the keyboard focus: the final screen">
