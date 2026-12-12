# PreviewCard · an image

✅ **Holds.** With Ctrl+V held, the picker shows its only row, "Image · 320 × 200", as chosen. The preview card shows the red-to-blue 320 × 200 picture filling the card's full width with no padding. The strip below it has an image icon and the caption "Image · 320 × 200". The choice was already on the image because it is the only item, so no move was needed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an image
Given a 320 × 200 image was copied
When the user moves the choice to it
Then the image fills the card and the strip says "Image · 320 × 200"
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “320” into “Width in pixels (empty: 4)”
- typed “200” into “Height in pixels (empty: 3)”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “List Shapeshifter's data folder” in “Tool to run”
- a 320 × 200 red-to-blue gradient picture copied with the desktop tool "Copy a picture"

**Steps** (52)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: type “320” into “Width in pixels (empty: 4)”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “320” into “Width in pixels (empty: 4)”">

4. after: type “200” into “Height in pixels (empty: 3)”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “200” into “Height in pixels (empty: 3)”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, wait 1.5 s">

11. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after wait 1.5 s">

12. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after wait 1.5 s">

13. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after wait 1.5 s">

14. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after wait 1.5 s">

15. 👁 watched, 2.5 s after wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after wait 1.5 s">

16. 👁 watched, 3 s after wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after wait 1.5 s">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. 👁 watched, 0.5 s after wait 2 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.5 s after wait 2 s">

19. 👁 watched, 1 s after wait 2 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after wait 2 s">

20. 👁 watched, 1.5 s after wait 2 s<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after wait 2 s">

21. 👁 watched, 2 s after wait 2 s<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after wait 2 s">

22. 👁 watched, 2.5 s after wait 2 s<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.5 s after wait 2 s">

23. 👁 watched, 3 s after wait 2 s<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3 s after wait 2 s">

24. after: wait 2 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 2 s">

25. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Let go”">

26. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Let go”">

27. 👁 watched, choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, choose “List Shapeshifter's data folder” in “Tool to run”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Run tool”">

30. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Tray icon”">

31. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after click “Tray icon”">

32. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Tray icon”">

33. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Tray icon”">

34. 👁 watched, 2.5 s after click “Tray icon”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.5 s after click “Tray icon”">

35. 👁 watched, 3 s after click “Tray icon”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 3 s after click “Tray icon”">

36. after: click “Tray icon”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Tray icon”">

37. after: click “Text field of Avalonia Application”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Text field of Avalonia Application”">

38. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-38.png" width="512" alt="step 38: after: choose “Copy a picture” in “Tool to run”">

39. after: type “320” into “Width in pixels (empty: 4)”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “320” into “Width in pixels (empty: 4)”">

40. after: type “200” into “Height in pixels (empty: 3)”<br>
   <img src="step-40.png" width="512" alt="step 40: after: type “200” into “Height in pixels (empty: 3)”">

41. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.8 s after click “Run tool”">

42. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.5 s after click “Run tool”">

43. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 2.3 s after click “Run tool”">

44. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 3 s after click “Run tool”">

45. after: click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Run tool”">

46. after: click<br>
   <img src="step-46.png" width="512" alt="step 46: after: click">

47. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.5 s after click “Hold down”">

48. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1 s after click “Hold down”">

49. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.5 s after click “Hold down”">

50. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 2 s after click “Hold down”">

51. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 2.5 s after click “Hold down”">

52. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an image: the final screen">
