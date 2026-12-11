# DeleteItems · Delete removes the chosen item

✅ **Holds.** After Down then Delete in the picker, "drop" was gone from the list and the count went from 3 to 2 items (top, keep). After Escape and letting go of Ctrl, I held Ctrl+V again, tapped Down ("keep" chosen) and let go of Ctrl. The picker closed and the target's text field shows "keep".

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
- three copied texts in order: "keep", "drop", "top"

**Steps** (47)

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

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Hold down”">

12. 👁 watched, click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, click “Let go”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: click “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Text field of Avalonia Application”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Hold down”">

19. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after click “Hold down”">

20. 👁 watched, type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, type “down” into “Keys to hold, such as ctrl+v”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: tap<br>
   <img src="step-22.png" width="512" alt="step 22: after: tap">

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

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

30. after: click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Let go”">

31. after: click “Text field of Avalonia Application”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Text field of Avalonia Application”">

32. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.6 s after click “Hold down”">

33. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Hold down”">

34. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.6 s after click “Hold down”">

35. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.1 s after click “Hold down”">

36. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.6 s after click “Hold down”">

37. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 3.1 s after click “Hold down”">

38. after: click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Hold down”">

39. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “down” into “Keys to hold, such as ctrl+v”">

40. after: click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Tap”">

41. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

42. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 0.6 s after click “Let go”">

43. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.1 s after click “Let go”">

44. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.6 s after click “Let go”">

45. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 2.1 s after click “Let go”">

46. 👁 watched, 2.6 s after click “Let go”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 2.6 s after click “Let go”">

47. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 3.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Delete removes the chosen item: the final screen">
