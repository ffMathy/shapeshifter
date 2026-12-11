# TrayMenu · Clear history forgets what was copied before

❌ **Does not hold.** After Clear history, holding Ctrl+V until the history appeared (it showed "Nothing copied yet"), tapping V and releasing Ctrl, the E2E target text field is still empty: only the caret shows, more than 3 s after letting go. The spec says "latest", still on the clipboard, is pasted. Clear history should keep the current clipboard, but here nothing was pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Clear history forgets what was copied before
Given "older" and then "latest" were copied
When the user chooses "Clear history"
And holds Ctrl and V until the history appears, presses V again and lets go of Ctrl
Then "latest", still on the clipboard, is pasted, not "older"
```

**Test data**

- typed “older” into “Text”
- typed “latest” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- copied "older", then "latest", with the desktop Copy text tool before choosing Clear history in the tray menu

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “older” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “older” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “latest” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “latest” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: click “Right-click the next click”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Right-click the next click”">

8. after: click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tray icon”">

9. after: click “Clear history”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Clear history”">

10. after: click “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Text field of Avalonia Application”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “v” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Let go”">

20. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Let go”">

21. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Let go”">

22. after: click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Let go”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Clear history forgets what was copied before: the final screen">
