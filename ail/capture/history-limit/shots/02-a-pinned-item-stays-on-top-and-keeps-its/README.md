# HistoryLimit · a pinned item stays on top and keeps its place

✅ **Holds.** Holding Ctrl+V opened the picker on "newest" with the pinned "pinned" above it. A quick release (Tap ctrl+v) pasted "newest" into the target, and Up while holding chose "pinned". After "pinned" was copied again (Run 5 OK), the picker still lists "pinned" on top (with its pin mark), and the history below it starts "newest", "newer" (then "filler").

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
- typed “newer” into “Text”
- typed “newest” into “Text”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- copied "filler", then "pinned", pinned "pinned" with the picker's "Pin to clipboard" action
- copied "newer" and then "newest" after it
- copied "pinned" again at the end

**Steps** (48)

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

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Hold down”">

10. 👁 watched, click “Pin to clipboard”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Pin to clipboard”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Let go”">

13. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Let go”">

14. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Let go”">

15. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Let go”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: type “newer” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “newer” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: type “newest” into “Text”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “newest” into “Text”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Hold down”">

22. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Hold down”">

25. after: click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Hold down”">

26. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “up” into “Keys to hold, such as ctrl+v”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “escape” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Let go”">

31. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after click “Let go”">

32. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Let go”">

33. after: click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Let go”">

34. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

35. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 0.5 s after click “Let go”">

36. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1 s after click “Let go”">

37. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1.5 s after click “Let go”">

38. after: click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Let go”">

39. after: click “Text field of Avalonia Application”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Text field of Avalonia Application”">

40. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 0.6 s after click “Tap”">

41. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1 s after click “Tap”">

42. 👁 watched, type “pinned” into “Text”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, type “pinned” into “Text”">

43. after: click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Tap”">

44. after: click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Run tool”">

45. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 0.5 s after click “Hold down”">

46. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1 s after click “Hold down”">

47. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1.5 s after click “Hold down”">

48. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item stays on top and keeps its place: the final screen">
