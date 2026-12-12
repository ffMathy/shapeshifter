# TrayUpdateCheck · Check for updates… opens the releases page when this copy cannot update itself

✅ **Holds.** With updates off (SHAPESHIFTER_NO_UPDATE) and Settings closed after a restart, choosing "Check for updates…" from the tray menu added a second https://github.com/ffMathy/Shapeshifter/releases to the "Opened by the app" status. The status now lists it twice, so the browser was asked to open the project's releases page. In the 3 s watched after the click, and on the screen now, no Settings window appeared; only the text editor and the desktop show.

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
- typed “right” into “Button: left (empty) or right”
- typed “alt+f4” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- Shapeshifter restarted as a normal (non-store) copy with automatic updates off via SHAPESHIFTER_NO_UPDATE, standing in for a copy that cannot update itself

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “right” into “Button: left (empty) or right”">

6. after: click “History”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “History”">

7. after: click “Behaviour”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Behaviour”">

8. after: type “alt+f4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “alt+f4” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: click “Behaviour”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Behaviour”">

11. after: click “Behaviour”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Behaviour”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “escape” into “Keys to hold, such as ctrl+v”">

14. after: click “Tips”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tips”">

15. after: click “Suggest when the history could have sav…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Suggest when the history could have sav…”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. 👁 watched, 1.1 s after click “Check for updates...”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Check for updates...”">

19. 👁 watched, 2 s after click “Check for updates...”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Check for updates...”">

20. 👁 watched, 3.1 s after click “Check for updates...”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.1 s after click “Check for updates...”">

21. 👁 watched, choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

22. after: click “Check for updates...”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Check for updates...”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-24.png" width="512" alt="step 24: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

25. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “right” into “Button: left (empty) or right”">

26. after: click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Run tool”">

27. 👁 watched, 0.5 s after click “Check for updates...”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after click “Check for updates...”">

28. 👁 watched, 1 s after click “Check for updates...”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1 s after click “Check for updates...”">

29. 👁 watched, 1.5 s after click “Check for updates...”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.5 s after click “Check for updates...”">

30. 👁 watched, 2 s after click “Check for updates...”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2 s after click “Check for updates...”">

31. 👁 watched, 2.5 s after click “Check for updates...”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.5 s after click “Check for updates...”">

32. 👁 watched, 3 s after click “Check for updates...”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 3 s after click “Check for updates...”">

**The screen it ended on**, after: click “Check for updates...”

<img src="final.png" width="512" alt="Check for updates… opens the releases page when this copy cannot update itself: the final screen">
