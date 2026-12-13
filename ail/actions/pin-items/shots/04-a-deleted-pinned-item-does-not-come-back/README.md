# PinItems · a deleted pinned item does not come back

✅ **Holds.** After deleting the pinned "doomed" in the picker, quitting Shapeshifter from its tray menu and starting it again, holding Ctrl+V opens the picker with History "1 item": only "other" is listed, and "doomed" is not shown.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a deleted pinned item does not come back
Given "doomed" was pinned and "other" was copied after it
When the user chooses "doomed" in the picker and taps Delete, then quits and starts Shapeshifter again
Then the history does not show "doomed"
```

**Test data**

- typed “doomed” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “other” into “Text”
- typed “delete” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- copied "doomed" and pinned it with the picker's "Pin to clipboard" action
- copied "other" after it
- chose "doomed" in the picker and tapped Delete, then quit via the tray's "Quit Shapeshifter" and restarted Shapeshifter

**Steps** (44)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “doomed” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “doomed” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “up” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “other” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “other” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Hold down”">

18. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Hold down”">

19. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Hold down”">

20. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Hold down”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “up” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: type “delete” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “delete” into “Keys to hold, such as ctrl+v”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “escape” into “Keys to hold, such as ctrl+v”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

29. after: click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Let go”">

30. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-30.png" width="512" alt="step 30: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

31. after: click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Run tool”">

32. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “right” into “Button: left (empty) or right”">

33. after: click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Run tool”">

34. after: wait 1.5 s<br>
   <img src="step-34.png" width="512" alt="step 34: after: wait 1.5 s">

35. after: click “Right-click the next click”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Right-click the next click”">

36. after: click “Quit Shapeshifter”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Quit Shapeshifter”">

37. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-37.png" width="512" alt="step 37: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

38. after: click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Run tool”">

39. after: wait 2 s<br>
   <img src="step-39.png" width="512" alt="step 39: after: wait 2 s">

40. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 0.5 s after click “Hold down”">

41. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1.1 s after click “Hold down”">

42. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.6 s after click “Hold down”">

43. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 2.1 s after click “Hold down”">

44. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a deleted pinned item does not come back: the final screen">
