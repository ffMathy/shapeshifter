# ChangeSettings · Clear history forgets older copies but keeps the clipboard

✅ **Holds.** After Clear history, holding Ctrl+V showed a history with only "current". Tapping V and letting go of Ctrl pasted "current", not "before". It went into the focused field, the settings window's delay box, which now reads "current300". The cleared history still pasted what the clipboard held.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Clear history forgets older copies but keeps the clipboard
Given "before" and then "current" were copied
When the user presses "Clear history" in the settings
And holds Ctrl and V until the history appears, presses V again and lets go of Ctrl
Then "current", still on the clipboard, is pasted, not "before"
```

**Test data**

- typed “before” into “Text”
- typed “current” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- copied "before" and then "current" with the Copy text tool, then cleared the history from the settings window

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “before” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “before” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “current” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “current” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Page down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Page down”">

10. after: click “Clear history”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Clear history”">

11. after: click<br>
   <img src="step-11.png" width="512" alt="step 11: after: click">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “Hold down”">

14. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Hold down”">

15. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “v” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Clear history forgets older copies but keeps the clipboard: the final screen">
