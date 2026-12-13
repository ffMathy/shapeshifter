# TrayUpdateCheck · Check for updates… opens the releases page when this copy cannot update itself

✅ **Holds.** After choosing "Check for updates…" in the tray menu, the desktop tools report "Opened by the app: https://github.com/ffMathy/Shapeshifter/releases", which is the project's releases page. On the watched screens (0.5 to 2 s) and the screen now, only the E2E target window is open: no Shapeshifter Settings window opened. The settings window had been closed before the action, so its absence can be judged.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Check for updates… opens the releases page when this copy cannot update itself
Given this copy cannot update itself, as a build from source cannot
When the user chooses "Check for updates…"
Then the browser opens the project's releases page
And the settings window does not open
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “alt+F4” into “Keys to hold, such as ctrl+v”
- typed “right” into “Button: left (empty) or right”

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

4. after: press Escape on “Window: Shapeshifter Settings”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press Escape on “Window: Shapeshifter Settings”">

5. after: type “alt+F4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “alt+F4” into “Keys to hold, such as ctrl+v”">

6. after: click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tap”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. 👁 watched, 0.6 s after click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Tray icon”">

9. 👁 watched, 1.1 s after click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Tray icon”">

10. 👁 watched, 1.6 s after click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Tray icon”">

11. 👁 watched, 2.1 s after click “Tray icon”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Tray icon”">

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

13. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “right” into “Button: left (empty) or right”">

14. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Run tool”">

15. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Run tool”">

16. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Run tool”">

17. 👁 watched, click “Right-click the next click”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, click “Right-click the next click”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. 👁 watched, 0.6 s after click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Tray icon”">

20. 👁 watched, 1.1 s after click “Tray icon”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Tray icon”">

21. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Tray icon”">

22. 👁 watched, click “Behaviour”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, click “Behaviour”">

23. after: click “Tray icon”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tray icon”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.6 s after click “Run tool”">

26. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after click “Run tool”">

27. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after click “Run tool”">

28. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2 s after click “Run tool”">

29. after: click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Run tool”">

30. 👁 watched, 0.5 s after click “Check for updates...”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Check for updates...”">

31. 👁 watched, 1.1 s after click “Check for updates...”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.1 s after click “Check for updates...”">

32. 👁 watched, 1.6 s after click “Check for updates...”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.6 s after click “Check for updates...”">

33. 👁 watched, 2 s after click “Check for updates...”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Check for updates...”">

**The screen it ended on**, after: click “Check for updates...”

<img src="final.png" width="512" alt="Check for updates… opens the releases page when this copy cannot update itself: the final screen">
