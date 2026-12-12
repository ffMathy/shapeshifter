# HistoryLimit · the history keeps the newest items, up to Items to remember

✅ **Holds.** With Items to remember set to 3 and first, second, third and fourth copied in that order: holding Ctrl+V, tapping 4 and letting go chose nothing (the picker only listed fourth, third, second) and the target showed "fourth". After emptying the target, holding Ctrl+V, tapping 3 and letting go pasted "second", so "first" was dropped from the history.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the history keeps the newest items, up to Items to remember
Given "Items to remember" is set to 3 in the settings
And "first", "second", "third" and "fourth" were copied, in that order
When the user holds Ctrl+V and taps 4
Then nothing is chosen and "fourth" is pasted as usual
When the user holds Ctrl+V and taps 3
Then "second" is pasted: "first" was dropped
```

**Test data**

- typed “3” into “Text field of Shapeshifter”
- typed “first” into “Text”
- typed “second” into “Text”
- typed “third” into “Text”
- typed “fourth” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “4” into “Keys to hold, such as ctrl+v”
- chose “Empty the text editor” in “Tool to run”
- typed “3” into “Keys to hold, such as ctrl+v”
- Items to remember set to 3 in Shapeshifter settings
- copied "first", "second", "third", "fourth" in order with the Copy text tool

**Steps** (50)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: type “3” into “Text field of Shapeshifter”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “3” into “Text field of Shapeshifter”">

4. after: press Tab on “Items to remember”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press Tab on “Items to remember”">

5. after: press Tab on “Text field of Shapeshifter”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Tab on “Text field of Shapeshifter”">

6. after: type “first” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “first” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “second” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “second” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “third” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “third” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “fourth” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “fourth” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: click “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Text field of Avalonia Application”">

15. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

16. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Hold down”">

17. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Hold down”">

18. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Hold down”">

19. after: click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Hold down”">

20. after: type “4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “4” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Tap”">

22. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Tap”">

23. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Tap”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Let go”">

26. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Let go”">

27. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after click “Let go”">

28. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

29. after: click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Let go”">

30. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.6 s after click “Let go”">

31. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.1 s after click “Let go”">

32. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.6 s after click “Let go”">

33. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Let go”">

34. after: click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Let go”">

35. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-35.png" width="512" alt="step 35: after: choose “Empty the text editor” in “Tool to run”">

36. after: click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Run tool”">

37. after: click “Text field of Avalonia Application”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Text field of Avalonia Application”">

38. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.5 s after click “Hold down”">

39. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1 s after click “Hold down”">

40. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.5 s after click “Hold down”">

41. after: click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Hold down”">

42. after: type “3” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “3” into “Keys to hold, such as ctrl+v”">

43. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 0.5 s after click “Tap”">

44. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1 s after click “Tap”">

45. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

46. after: click “Tap”<br>
   <img src="step-46.png" width="512" alt="step 46: after: click “Tap”">

47. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.5 s after click “Let go”">

48. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1 s after click “Let go”">

49. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.5 s after click “Let go”">

50. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="the history keeps the newest items, up to Items to remember: the final screen">
