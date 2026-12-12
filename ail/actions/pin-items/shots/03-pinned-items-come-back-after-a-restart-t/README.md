# PinItems · pinned items come back after a restart, the rest does not

✅ **Holds.** After quitting from the tray menu ("Quit Shapeshifter") and starting Shapeshifter again, holding Ctrl+V opened the picker. It listed "pinned" and "current" but not "gone". Tapping 1 and letting go of Ctrl+V left the picker closed, and the E2E Target editor now shows "pinned".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pinned items come back after a restart, the rest does not
Given "pinned" was pinned, and "gone" and "current" were copied after it
When the user quits Shapeshifter from its tray menu and starts it again
And holds Ctrl+V until the picker appears
Then the history shows "pinned" but not "gone"
And tapping 1 and letting go of Ctrl pastes "pinned"
```

**Test data**

- typed “pinned” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “gone” into “Text”
- typed “current” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “1” into “Keys to hold, such as ctrl+v”
- "pinned" copied, then pinned through the picker (Right, Up to "Pin to clipboard", let go)
- "gone" copied after it
- "current" copied after that

**Steps** (39)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “pinned” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “pinned” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “right” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “up” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: type “gone” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “gone” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “current” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “current” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tray icon”">

18. after: wait 1 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 1 s">

19. after: click “Right-click the next click”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Right-click the next click”">

20. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

21. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “right” into “Button: left (empty) or right”">

22. after: click “Right-click the next click”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Right-click the next click”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: click “Quit Shapeshifter”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Quit Shapeshifter”">

25. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-25.png" width="512" alt="step 25: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

26. after: click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Run tool”">

27. after: wait 3 s<br>
   <img src="step-27.png" width="512" alt="step 27: after: wait 3 s">

28. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.6 s after click “Hold down”">

29. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after click “Hold down”">

30. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.5 s after click “Hold down”">

31. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2 s after click “Hold down”">

32. after: click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Hold down”">

33. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “1” into “Keys to hold, such as ctrl+v”">

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

35. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

36. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.5 s after click “Let go”">

37. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1 s after click “Let go”">

38. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.5 s after click “Let go”">

39. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="pinned items come back after a restart, the rest does not: the final screen">
