# DeleteItems · Delete removes the chosen item

✅ **Holds.** After the Delete tap the picker no longer listed "drop" and showed 2 items instead of 3. After Escape, letting go, holding Ctrl+V again, tapping Down and letting go of Ctrl, the picker closed and the target text field "Text field of Avalonia Application" shows "keep". So "keep" was pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Delete removes the chosen item
Given "keep", "drop" and "top" were copied, in that order
When the user holds Ctrl+V until the picker appears, taps Down and taps Delete
Then "drop" is gone from the history and the item count is one less
When the user taps Escape, lets go of Ctrl, and holds Ctrl+V again and taps Down
And lets go of Ctrl
Then "keep" is pasted
```

**Test data**

- typed “keep” into “Text”
- typed “drop” into “Text”
- typed “top” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “delete” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- copied "keep", then "drop", then "top" with the Copy text tool

**Steps** (56)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “keep” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “keep” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “drop” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “drop” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “top” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “top” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.6 s after click “Hold down”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Hold down”">

13. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after wait 1.5 s">

16. 👁 watched, 1.1 s after wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after wait 1.5 s">

17. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after wait 1.5 s">

18. 👁 watched, wait 1.5 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, wait 1.5 s">

19. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after wait 1.5 s">

20. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after wait 1.5 s">

21. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after wait 1.5 s">

22. 👁 watched, click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, click “Let go”">

23. after: wait 1.5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 1.5 s">

24. after: click “Text field of Avalonia Application”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Text field of Avalonia Application”">

25. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Hold down”">

26. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Hold down”">

27. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.6 s after click “Hold down”">

28. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2 s after click “Hold down”">

29. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.5 s after click “Hold down”">

30. 👁 watched, type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, type “down” into “Keys to hold, such as ctrl+v”">

31. after: click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Hold down”">

32. after: click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Tap”">

33. after: type “delete” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “delete” into “Keys to hold, such as ctrl+v”">

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

35. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “escape” into “Keys to hold, such as ctrl+v”">

36. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.5 s after click “Tap”">

37. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1 s after click “Tap”">

38. 👁 watched, click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, click “Let go”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-40.png" width="512" alt="step 40: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

41. after: click “Let go”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Let go”">

42. after: click “Text field of Avalonia Application”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Text field of Avalonia Application”">

43. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 0.6 s after click “Hold down”">

44. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1 s after click “Hold down”">

45. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1.6 s after click “Hold down”">

46. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 2 s after click “Hold down”">

47. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 2.6 s after click “Hold down”">

48. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 3.1 s after click “Hold down”">

49. after: click “Hold down”<br>
   <img src="step-49.png" width="512" alt="step 49: after: click “Hold down”">

50. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-50.png" width="512" alt="step 50: after: type “down” into “Keys to hold, such as ctrl+v”">

51. after: click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: after: click “Tap”">

52. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-52.png" width="512" alt="step 52: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

53. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 0.5 s after click “Let go”">

54. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1 s after click “Let go”">

55. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 1.5 s after click “Let go”">

56. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Delete removes the chosen item: the final screen">
