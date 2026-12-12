# PinItems · a deleted pinned item does not come back

✅ **Holds.** After deleting the pinned "doomed" in the picker, quitting Shapeshifter from its tray menu and starting it again, holding Ctrl+V opens the picker. It shows "Nothing copied yet" with no items, so "doomed" is not in the history.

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
- typed “Right” into “Keys to hold, such as ctrl+v”
- typed “Up” into “Keys to hold, such as ctrl+v”
- typed “other” into “Text”
- typed “Delete” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- typed “End” into “Keys to hold, such as ctrl+v”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- "doomed" copied and pinned through the picker's Pin to clipboard action
- "other" copied after it
- "doomed" removed with Delete in the picker, then Shapeshifter quit from the tray and started again

**Steps** (45)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “doomed” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “doomed” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Right” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “Up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Up” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “other” into “Text”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “other” into “Text”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: click “Text field of Avalonia Application”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Text field of Avalonia Application”">

21. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Hold down”">

22. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, type “Up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, type “Up” into “Keys to hold, such as ctrl+v”">

25. after: click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Hold down”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: type “Delete” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “Delete” into “Keys to hold, such as ctrl+v”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Let go”">

30. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. after: click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Let go”">

32. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-32.png" width="512" alt="step 32: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

33. after: click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Run tool”">

34. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “right” into “Button: left (empty) or right”">

35. after: click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Run tool”">

36. after: wait 1.5 s<br>
   <img src="step-36.png" width="512" alt="step 36: after: wait 1.5 s">

37. after: type “End” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “End” into “Keys to hold, such as ctrl+v”">

38. after: click “Quit Shapeshifter”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Quit Shapeshifter”">

39. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-39.png" width="512" alt="step 39: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

40. after: click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Run tool”">

41. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

42. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 0.8 s after click “Hold down”">

43. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.5 s after click “Hold down”">

44. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.3 s after click “Hold down”">

45. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a deleted pinned item does not come back: the final screen">
