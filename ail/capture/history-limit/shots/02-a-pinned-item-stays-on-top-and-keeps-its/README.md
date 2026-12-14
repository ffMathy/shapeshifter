# HistoryLimit · a pinned item stays on top and keeps its place

✅ **Holds.** Holding Ctrl+V opened the picker on "newest", with the pinned item "pinned" (pin mark) above it. Tapping Up chose "pinned". A quick Ctrl+V tap pasted "newest" into the editor. After "pinned" was copied again (toast: "Already in your history"), the picker still shows "pinned" on top with its pin mark, and the list below it is "newest", "newer", "filler".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a pinned item stays on top and keeps its place
Given "filler" and then "pinned" were copied, and "pinned" was pinned
And "newer" and then "newest" were copied after it
When the user holds Ctrl+V
Then the picker starts on "newest", and a quick release pastes it
And Up from there chooses "pinned", above it
When "pinned" is copied again
Then it stays on top and the history below it starts "newest", "newer"
```

**Test data**

- typed “filler” into “Text”
- typed “pinned” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “newer” into “Text”
- typed “newest” into “Text”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- copied "filler", then "pinned", in the test editor
- pinned "pinned" through the picker's "Pin to clipboard" action
- copied "newer", then "newest"
- copied "pinned" again at the end

**Steps** (58)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “filler” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “filler” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “pinned” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “pinned” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: click “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Text field of Avalonia Application”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.6 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “right” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “down” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Let go”">

21. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Let go”">

22. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Let go”">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

25. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.6 s after click “Let go”">

26. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after click “Let go”">

27. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.6 s after click “Let go”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: type “newer” into “Text”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “newer” into “Text”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

31. after: type “newest” into “Text”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “newest” into “Text”">

32. after: click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Run tool”">

33. after: click “Text field of Avalonia Application”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Text field of Avalonia Application”">

34. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.6 s after click “Hold down”">

35. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.1 s after click “Hold down”">

36. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1.6 s after click “Hold down”">

37. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2.1 s after click “Hold down”">

38. after: click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Hold down”">

39. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “up” into “Keys to hold, such as ctrl+v”">

40. after: click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Tap”">

41. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “escape” into “Keys to hold, such as ctrl+v”">

42. after: click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Tap”">

43. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-43.png" width="512" alt="step 43: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

44. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 0.6 s after click “Let go”">

45. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1.1 s after click “Let go”">

46. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1.6 s after click “Let go”">

47. after: click “Let go”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Let go”">

48. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 0.6 s after click “Tap”">

49. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.1 s after click “Tap”">

50. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.6 s after click “Tap”">

51. after: click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: after: click “Tap”">

52. after: type “pinned” into “Text”<br>
   <img src="step-52.png" width="512" alt="step 52: after: type “pinned” into “Text”">

53. after: click “Run tool”<br>
   <img src="step-53.png" width="512" alt="step 53: after: click “Run tool”">

54. after: click “Text field of Avalonia Application”<br>
   <img src="step-54.png" width="512" alt="step 54: after: click “Text field of Avalonia Application”">

55. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 0.6 s after click “Hold down”">

56. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 1 s after click “Hold down”">

57. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 1.6 s after click “Hold down”">

58. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item stays on top and keeps its place: the final screen">
