# WhatSearchFinds · a copied picture is found by the word image

✅ **Holds.** With "image album" in the search box, the history shows only 1 item: "Image · 24 × 24" from window "album" (preview: Image · 24 × 24). The caption "sunset caption", copied after it in the same window, is not listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copied picture is found by the word image
Given a picture and then a caption were copied in a window titled "album"
When the user searches for "image album"
Then only the picture is left, titled "Image · 24 × 24"
```

**Test data**

- chose “Title the text editor's window” in “Tool to run”
- typed “album” into “Title, such as album”
- chose “Copy a picture” in “Tool to run”
- typed “24” into “Width in pixels (empty: 4)”
- typed “24” into “Height in pixels (empty: 3)”
- chose “Copy text” in “Tool to run”
- typed “sunset caption” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “image album” into “Text field of Shapeshifter”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “i” into “Keys to hold, such as ctrl+v”
- typed “m” into “Keys to hold, such as ctrl+v”
- typed “a” into “Keys to hold, such as ctrl+v”
- typed “g” into “Keys to hold, such as ctrl+v”
- typed “e” into “Keys to hold, such as ctrl+v”
- typed “l” into “Keys to hold, such as ctrl+v”
- typed “b” into “Keys to hold, such as ctrl+v”
- typed “u” into “Keys to hold, such as ctrl+v”
- the text editor's window titled "album"
- a 24 × 24 picture copied, then the text "sunset caption" copied, both in that window

**Steps** (48)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Title the text editor's window” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Title the text editor's window” in “Tool to run”">

3. after: type “album” into “Title, such as album”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “album” into “Title, such as album”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy a picture” in “Tool to run”">

6. after: type “24” into “Width in pixels (empty: 4)”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “24” into “Width in pixels (empty: 4)”">

7. after: type “24” into “Height in pixels (empty: 3)”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “24” into “Height in pixels (empty: 3)”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Copy text” in “Tool to run”">

10. after: type “sunset caption” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “sunset caption” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

13. after: click “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Text field of Avalonia Application”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. after: click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Hold down”">

19. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “s” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “image album” into “Text field of Shapeshifter”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “image album” into “Text field of Shapeshifter”">

22. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “space” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

26. after: press i on “Text field of Shapeshifter”<br>
   <img src="step-26.png" width="512" alt="step 26: after: press i on “Text field of Shapeshifter”">

27. after: click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Let go”">

28. after: type “i” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “i” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “m” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “m” into “Keys to hold, such as ctrl+v”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “a” into “Keys to hold, such as ctrl+v”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: type “g” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “g” into “Keys to hold, such as ctrl+v”">

35. after: click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tap”">

36. after: type “e” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “e” into “Keys to hold, such as ctrl+v”">

37. after: click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Tap”">

38. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “space” into “Keys to hold, such as ctrl+v”">

39. after: click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Tap”">

40. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-40.png" width="512" alt="step 40: after: type “a” into “Keys to hold, such as ctrl+v”">

41. after: click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Tap”">

42. after: type “l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “l” into “Keys to hold, such as ctrl+v”">

43. after: click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Tap”">

44. after: type “b” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-44.png" width="512" alt="step 44: after: type “b” into “Keys to hold, such as ctrl+v”">

45. after: click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Tap”">

46. after: type “u” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “u” into “Keys to hold, such as ctrl+v”">

47. after: click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: after: click “Tap”">

48. after: type “m” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-48.png" width="512" alt="step 48: after: type “m” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a copied picture is found by the word image: the final screen">
