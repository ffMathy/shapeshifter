# ChangeSettings · Items to remember limits how much is kept

❌ **Does not hold.** not decided after 60 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Items to remember limits how much is kept
Given the user types 1 as the number of items to remember
And "dropped" and then "kept" were copied
When the user holds Ctrl and V until the history appears, presses V again and lets go of Ctrl
Then "kept" is pasted, not "dropped", which is no longer in the history
```

**Test data**

- typed “1” into “Text field of Shapeshifter”
- typed “1” into “Items to remember”
- typed “5” into “Text field of Shapeshifter”
- typed “1” into “Keys to hold, such as ctrl+v”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “dropped” into “Text”
- typed “kept” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”

**Steps** (61)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: type “1” into “Text field of Shapeshifter”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “1” into “Text field of Shapeshifter”">

4. after: press Tab on “Text field of Shapeshifter”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press Tab on “Text field of Shapeshifter”">

5. after: press Tab on “Items to remember”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Tab on “Items to remember”">

6. after: type “1” into “Items to remember”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “1” into “Items to remember”">

7. after: press 1 on “Items to remember”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press 1 on “Items to remember”">

8. after: click “50”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “50”">

9. after: click “Items to remember”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Items to remember”">

10. after: press 1 on “Items to remember”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press 1 on “Items to remember”">

11. after: press Backspace on “Items to remember”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Backspace on “Items to remember”">

12. after: type “1” into “Text field of Shapeshifter”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “1” into “Text field of Shapeshifter”">

13. after: type “5” into “Text field of Shapeshifter”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “5” into “Text field of Shapeshifter”">

14. after: press Tab on “Items to remember”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press Tab on “Items to remember”">

15. after: type “5” into “Text field of Shapeshifter”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “5” into “Text field of Shapeshifter”">

16. after: press Backspace on “Text field of Shapeshifter”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Backspace on “Text field of Shapeshifter”">

17. after: press Tab on “Items to remember”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Tab on “Items to remember”">

18. after: click “+”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “+”">

19. after: press Digit1 on “Items to remember”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press Digit1 on “Items to remember”">

20. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “1” into “Keys to hold, such as ctrl+v”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: press Shift+Digit1 on “Items to remember”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Shift+Digit1 on “Items to remember”">

23. after: press ArrowUp on “Items to remember”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press ArrowUp on “Items to remember”">

24. after: click “+”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “+”">

25. after: press Numpad1 on “Items to remember”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press Numpad1 on “Items to remember”">

26. after: click<br>
   <img src="step-26.png" width="512" alt="step 26: after: click">

27. after: click “Items to remember”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Items to remember”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-29.png" width="512" alt="step 29: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

31. after: click “Tray icon”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tray icon”">

32. after: press ArrowDown on “Items to remember”<br>
   <img src="step-32.png" width="512" alt="step 32: after: press ArrowDown on “Items to remember”">

33. after: click<br>
   <img src="step-33.png" width="512" alt="step 33: after: click">

34. after: click<br>
   <img src="step-34.png" width="512" alt="step 34: after: click">

35. after: click<br>
   <img src="step-35.png" width="512" alt="step 35: after: click">

36. after: click<br>
   <img src="step-36.png" width="512" alt="step 36: after: click">

37. after: click<br>
   <img src="step-37.png" width="512" alt="step 37: after: click">

38. after: click<br>
   <img src="step-38.png" width="512" alt="step 38: after: click">

39. after: click<br>
   <img src="step-39.png" width="512" alt="step 39: after: click">

40. after: click<br>
   <img src="step-40.png" width="512" alt="step 40: after: click">

41. after: click<br>
   <img src="step-41.png" width="512" alt="step 41: after: click">

42. after: click<br>
   <img src="step-42.png" width="512" alt="step 42: after: click">

43. after: click<br>
   <img src="step-43.png" width="512" alt="step 43: after: click">

44. after: click<br>
   <img src="step-44.png" width="512" alt="step 44: after: click">

45. after: click<br>
   <img src="step-45.png" width="512" alt="step 45: after: click">

46. after: click<br>
   <img src="step-46.png" width="512" alt="step 46: after: click">

47. after: click<br>
   <img src="step-47.png" width="512" alt="step 47: after: click">

48. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-48.png" width="512" alt="step 48: after: choose “Copy text” in “Tool to run”">

49. after: type “dropped” into “Text”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “dropped” into “Text”">

50. after: click “Run tool”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Run tool”">

51. after: type “kept” into “Text”<br>
   <img src="step-51.png" width="512" alt="step 51: after: type “kept” into “Text”">

52. after: click “Run tool”<br>
   <img src="step-52.png" width="512" alt="step 52: after: click “Run tool”">

53. after: click “Shapeshifter E2E Target”<br>
   <img src="step-53.png" width="512" alt="step 53: after: click “Shapeshifter E2E Target”">

54. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-54.png" width="512" alt="step 54: after: choose “Click the text editor's text box” in “Tool to run”">

55. after: click “Run tool”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Run tool”">

56. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-56.png" width="512" alt="step 56: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

57. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 0.3 s after click “Hold down”">

58. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 0.6 s after click “Hold down”">

59. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 0.8 s after click “Hold down”">

60. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1 s after click “Hold down”">

61. after: click “Hold down”<br>
   <img src="step-61.png" width="512" alt="step 61: after: click “Hold down”">

**The screen it ended on**, after: type “v” into “Keys to hold, such as ctrl+v”

<img src="final.png" width="512" alt="Items to remember limits how much is kept: the final screen">
