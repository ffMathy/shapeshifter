# PickerFooter · while Ctrl is held

✅ **Holds.** With ctrl+v held (status "Held: ctrl+v") the picker opened, and its footer shows "Ctrl" "Release to paste", "Space" "Keep open", "V" "↑↓" "Move", "1–9" "Jump", "←→" "Actions", "S" "Search", "Del" "Remove", "Esc" "Cancel", in that order, wrapping onto a second line.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while Ctrl is held
Given something was copied
When the user holds Ctrl+V until the picker appears
Then the footer shows "Ctrl" "Release to paste", "Space" "Keep open", "V" "↑↓" "Move", "1–9" "Jump", "←→" "Actions", "S" "Search", "Del" "Remove", "Esc" "Cancel"
```

**Test data**

- typed “Hello from the clipboard” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied the text "Hello from the clipboard" with the Copy text desktop tool

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello from the clipboard” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello from the clipboard” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="while Ctrl is held: the final screen">
