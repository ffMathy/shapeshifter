# PickerFooter · while searching

✅ **Holds.** After tapping S with the picker open (Ctrl+V held), the footer reads "Enter" "Paste", "↑↓" "Move", "←→" "Actions", "Esc" "Cancel", which is exactly the hint list the scenario gives.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while searching
When the user taps S
Then the footer shows "Enter" "Paste", "↑↓" "Move", "←→" "Actions", "Esc" "Cancel"
```

**Test data**

- typed “hello picker” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Click the text editor's text box” in “Tool to run”
- typed “s” into “Keys to hold, such as ctrl+v”
- copied the text "hello picker" from the E2E target window

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “hello picker” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “hello picker” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1.5 s">

7. after: wait 2 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 2 s">

8. after: click “Let go”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Let go”">

9. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Click the text editor's text box” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Hold down”">

12. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after click “Hold down”">

13. 👁 watched, type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, type “s” into “Keys to hold, such as ctrl+v”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="while searching: the final screen">
