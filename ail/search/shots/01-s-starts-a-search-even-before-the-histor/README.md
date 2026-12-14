# SearchHistory · S starts a search, even before the history appears

✅ **Holds.** After holding Ctrl+V, tapping S and letting go, the Shapeshifter picker appeared with an empty search box showing the placeholder "Search everything you copied" and "pear" listed. The search box has the keyboard focus: its caret blinks on watched screens 3 and 5, and the target's text box no longer shows its caret once the sequence is over. The target's text box stays empty, so no "s" reached it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: S starts a search, even before the history appears
Given "pear" was copied
And a text box in another app has the focus
When the user holds Ctrl and V, taps S at once and lets go of V and Ctrl
Then the picker appears with an empty search box showing "Search everything you copied"
And the picker has the keyboard focus
And no "s" reaches the text box
```

**Test data**

- typed “pear” into “Text”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 30, s down, wai…” into “Steps, such as: ctrl down, v down, wait…”
- copied the text "pear" from the Shapeshifter E2E Target window, then focused its text box

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “pear” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “pear” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Play a timed key sequence” in “Tool to run”">

6. after: type “ctrl down, v down, wait 30, s down, wai…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl down, v down, wait 30, s down, wai…” into “Steps, such as: ctrl down, v down, wait…”">

7. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Run tool”">

8. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Run tool”">

9. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Run tool”">

10. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Run tool”">

11. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.6 s after click “Run tool”">

12. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="S starts a search, even before the history appears: the final screen">
