# PinItems · pinned items come back after a restart, the rest does not

✅ **Holds.** After quitting from the tray menu and starting Shapeshifter again, holding Ctrl+V opened the picker. It listed "pinned" (with "current") but not "gone". Tapping 1 and letting go of Ctrl closed the picker, and the text editor now shows "pinned".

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
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “1” into “Keys to hold, such as ctrl+v”
- "pinned" copied and pinned through the picker (Right, Up, let go)
- "gone" then "current" copied after it
- Shapeshifter quit through the tray menu's "Quit Shapeshifter" and started again

**Steps** (57)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “pinned” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “pinned” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “right” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “up” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Let go”">

15. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Let go”">

16. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Let go”">

17. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Let go”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Let go”">

21. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Let go”">

22. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Let go”">

23. 👁 watched, type “gone” into “Text”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, type “gone” into “Text”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. after: type “current” into “Text”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “current” into “Text”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: click “Tray icon”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tray icon”">

29. after: click “Right-click the next click”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Right-click the next click”">

30. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-30.png" width="512" alt="step 30: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

31. after: click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Run tool”">

32. 👁 watched, 0.6 s after click “Tray icon”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.6 s after click “Tray icon”">

33. 👁 watched, 1.1 s after click “Tray icon”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Tray icon”">

34. 👁 watched, 1.6 s after click “Tray icon”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.6 s after click “Tray icon”">

35. after: click “Tray icon”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tray icon”">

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

41. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1 s after click “Hold down”">

42. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.6 s after click “Hold down”">

43. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 2.1 s after click “Hold down”">

44. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.6 s after click “Hold down”">

45. after: click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Hold down”">

46. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “1” into “Keys to hold, such as ctrl+v”">

47. after: click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Tap”">

48. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 0.6 s after click “Let go”">

49. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.1 s after click “Let go”">

50. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.6 s after click “Let go”">

51. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 2.1 s after click “Let go”">

52. after: click “Let go”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Let go”">

53. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-53.png" width="512" alt="step 53: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

54. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 0.5 s after click “Let go”">

55. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 1 s after click “Let go”">

56. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 1.5 s after click “Let go”">

57. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 2.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="pinned items come back after a restart, the rest does not: the final screen">
