# TrayMenu · Clear history forgets what was copied before

✅ **Holds.** After Clear history in the tray menu, I held Ctrl+V until the history appeared, tapped V again and let go of Ctrl. The text editor's box now shows "latest", the text still on the clipboard, and not "older".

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
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "older" and then "latest" with the Copy text tool before clearing the history

**Steps** (25)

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

6. after: click “Right-click the next click”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Right-click the next click”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Clear history”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Clear history”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Hold down”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Hold down”">

13. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “v” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Let go”">

18. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Let go”">

19. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Let go”">

20. 👁 watched, type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, type “ctrl” into “Keys to hold, such as ctrl+v”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.5 s after click “Let go”">

23. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1 s after click “Let go”">

24. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.6 s after click “Let go”">

25. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Clear history forgets what was copied before: the final screen">
