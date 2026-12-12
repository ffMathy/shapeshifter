# Capture · an app that writes the clipboard several times at once adds one item

✅ **Holds.** With Ctrl+V held, the history shows "2 items": "final" first, then "steady". "draft" is not in it, so the two quick writes added a single item.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an app that writes the clipboard several times at once adds one item
Given "steady" was copied
When an app puts "draft" and then "final" on the clipboard a moment apart
Then the history starts "final", "steady"
```

**Test data**

- typed “steady” into “Text”
- chose “Copy two texts quickly” in “Tool to run”
- typed “draft” into “First text”
- typed “final” into “Second text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- "steady" copied in the E2E Target text editor
- "draft" then "final" put on the clipboard a moment apart with the 'Copy two texts quickly' tool

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “steady” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “steady” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Copy two texts quickly” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Copy two texts quickly” in “Tool to run”">

5. after: type “draft” into “First text”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “draft” into “First text”">

6. after: type “final” into “Second text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “final” into “Second text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tray icon”">

9. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: click “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Text field of Avalonia Application”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “Hold down”">

14. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Hold down”">

15. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an app that writes the clipboard several times at once adds one item: the final screen">
