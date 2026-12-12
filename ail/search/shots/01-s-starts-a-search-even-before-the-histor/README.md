# SearchHistory · S starts a search, even before the history appears

✅ **Holds.** After holding Ctrl+V, tapping S and letting go, the Shapeshifter picker appeared with an empty search box showing the "Search everything you copied" placeholder (seen at step 10). A letter tapped afterwards ("x") landed in the picker's search box ("Nothing you copied contains “x”"), so the picker has the keyboard focus. The text box of the other app (Shapeshifter E2E Target) stays empty, so no "s" reached it.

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “x” into “Keys to hold, such as ctrl+v”
- "pear" copied to the clipboard with the Copy text tool

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “pear” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “pear” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “s” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: type “x” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “x” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="S starts a search, even before the history appears: the final screen">
