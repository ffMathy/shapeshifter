# HistoryLimit · a pinned item stays on top and keeps its place

❌ **Does not hold.** Holding Ctrl+V, the picker started on "newest", with "pinned" listed on top above it. A quick release pasted "newest" (the target shows "newest"). But one Up from "newest" did not choose "pinned": the picker highlights "filler", the last item in the list, and the preview shows "filler, 6 characters". The spec says "Up from there chooses 'pinned', above it". I did not test the second When (copying "pinned" again).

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
- a history built by copying "filler", then "pinned", which was pinned through the picker's "Pin to clipboard" action, then "newer" and "newest"

**Steps** (42)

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

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Hold down”">

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: press ArrowRight<br>
   <img src="step-12.png" width="512" alt="step 12: after: press ArrowRight">

13. after: press ArrowDown<br>
   <img src="step-13.png" width="512" alt="step 13: after: press ArrowDown">

14. after: press ArrowDown<br>
   <img src="step-14.png" width="512" alt="step 14: after: press ArrowDown">

15. after: press ArrowDown<br>
   <img src="step-15.png" width="512" alt="step 15: after: press ArrowDown">

16. after: press ArrowDown<br>
   <img src="step-16.png" width="512" alt="step 16: after: press ArrowDown">

17. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Let go”">

18. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Let go”">

19. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Let go”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “newer” into “Text”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “newer” into “Text”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. after: type “newest” into “Text”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “newest” into “Text”">

24. after: click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Run tool”">

25. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.6 s after click “Hold down”">

26. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after click “Hold down”">

27. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.6 s after click “Hold down”">

28. after: click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Hold down”">

29. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 0.6 s after click “Let go”">

30. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.1 s after click “Let go”">

31. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.6 s after click “Let go”">

32. after: click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Let go”">

33. after: click “Text field of Avalonia Application”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Text field of Avalonia Application”">

34. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.6 s after click “Tap”">

35. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.1 s after click “Tap”">

36. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1.6 s after click “Tap”">

37. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2.1 s after click “Tap”">

38. after: click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Tap”">

39. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 0.6 s after click “Hold down”">

40. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.1 s after click “Hold down”">

41. 👁 watched, press ArrowUp<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, press ArrowUp">

42. after: click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Hold down”">

**The screen it ended on**, after: wait 0.8 s

<img src="final.png" width="512" alt="a pinned item stays on top and keeps its place: the final screen">
