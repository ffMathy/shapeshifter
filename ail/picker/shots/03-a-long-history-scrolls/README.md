# Picker · a long history scrolls

✅ **Holds.** With 8 items on an 800-pixel-high screen, the picker showed seven whole rows (item 9 to item 3) and "8 items". After moving the choice to the eighth row, the list scrolled: item 9 left the top and item 1 now shows in full, chosen and highlighted, with "item 1" in its preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a long history scrolls
Given eight items were copied, on a screen 800 pixels high
When the user holds Ctrl+V until the picker appears
Then seven whole rows show and the count says "8 items"
When the user moves the choice to the eighth
Then the list scrolls so the chosen row shows
```

**Test data**

- chose “Set the screen size” in “Tool to run”
- typed “1280” into “Width in pixels, such as 1000”
- typed “800” into “Height in pixels, such as 1000”
- chose “Copy text” in “Tool to run”
- typed “item 1” into “Text”
- typed “item 2” into “Text”
- typed “item 3” into “Text”
- typed “item 4” into “Text”
- typed “item 5” into “Text”
- typed “item 6” into “Text”
- typed “item 7” into “Text”
- typed “item 8” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “item 9” into “Text”
- typed “8” into “Keys to hold, such as ctrl+v”
- a screen set to 1280x800
- eight copied texts: item 1, item 3, item 4, item 5, item 6, item 7, item 8, item 9 (item 2's copy didn't register)

**Steps** (44)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Set the screen size” in “Tool to run”">

3. after: type “1280” into “Width in pixels, such as 1000”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “1280” into “Width in pixels, such as 1000”">

4. after: type “800” into “Height in pixels, such as 1000”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “800” into “Height in pixels, such as 1000”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy text” in “Tool to run”">

8. after: type “item 1” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “item 1” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “item 2” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “item 2” into “Text”">

11. after: type “item 3” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “item 3” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “item 4” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “item 4” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “item 5” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “item 5” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: type “item 6” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “item 6” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: type “item 7” into “Text”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “item 7” into “Text”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: type “item 8” into “Text”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “item 8” into “Text”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

24. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.6 s after click “Hold down”">

25. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.1 s after click “Hold down”">

26. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Hold down”">

27. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.1 s after click “Hold down”">

28. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.6 s after click “Hold down”">

29. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 3.1 s after click “Hold down”">

30. after: click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Hold down”">

31. after: click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Let go”">

32. after: type “item 9” into “Text”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “item 9” into “Text”">

33. after: click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Run tool”">

34. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.5 s after click “Hold down”">

35. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.1 s after click “Hold down”">

36. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1.6 s after click “Hold down”">

37. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2.1 s after click “Hold down”">

38. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 2.6 s after click “Hold down”">

39. 👁 watched, type “8” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, type “8” into “Keys to hold, such as ctrl+v”">

40. after: click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Hold down”">

41. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.6 s after click “Tap”">

42. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.1 s after click “Tap”">

43. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.6 s after click “Tap”">

44. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a long history scrolls: the final screen">
