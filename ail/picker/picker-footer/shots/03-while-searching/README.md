# PickerFooter · while searching

✅ **Holds.** After tapping S with the picker open, the search box has the caret. The footer shows the key caps and labels "Enter" "Paste", "↑↓" "Move", "←→" "Actions", "Esc" "Cancel", in that order and nothing else.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while searching
When the user taps S
Then the footer shows "Enter" "Paste", "↑↓" "Move", "←→" "Actions", "Esc" "Cancel"
```

**Test data**

- typed “Hello search” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- a copied text "Hello search" in the history, with the picker opened by holding Ctrl+V

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello search” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello search” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, type “s” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Tap”">

11. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Tap”">

12. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Tap”">

13. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="while searching: the final screen">
