# PinItems · a deleted pinned item does not come back

✅ **Holds.** After deleting the pinned "doomed" in the picker, quitting via the tray's "Quit Shapeshifter" and starting Shapeshifter again, holding Ctrl+V opens the picker with "Nothing copied yet" and no "doomed" listed.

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
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- copied "doomed" and pinned it with Ctrl+V, Right, Up (Pin to clipboard), let go
- copied "other" after it
- in the picker chose "doomed", tapped Delete, then quit from the tray and restarted

**Steps** (50)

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

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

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

13. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Let go”">

14. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Let go”">

15. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Let go”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Let go”">

19. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Let go”">

20. 👁 watched, type “other” into “Text”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, type “other” into “Text”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Hold down”">

24. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Hold down”">

25. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.6 s after click “Hold down”">

26. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Hold down”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

28. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “up” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “delete” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “delete” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.5 s after click “Let go”">

33. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Let go”">

34. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

35. after: click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Let go”">

36. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.5 s after click “Let go”">

37. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1 s after click “Let go”">

38. 👁 watched, click “Tray icon”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, click “Tray icon”">

39. after: click “Let go”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Let go”">

40. after: click “Right-click the next click”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Right-click the next click”">

41. after: click “Tray icon”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tray icon”">

42. after: click “Quit Shapeshifter”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Quit Shapeshifter”">

43. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-43.png" width="512" alt="step 43: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

44. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.1 s after click “Run tool”">

45. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 2 s after click “Run tool”">

46. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 3 s after click “Run tool”">

47. 👁 watched, click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, click “Hold down”">

48. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1 s after click “Hold down”">

49. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 2.1 s after click “Hold down”">

50. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a deleted pinned item does not come back: the final screen">
