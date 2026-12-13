# OpenPicker · on a 1000 × 1000 screen the picker shows whole, with its preview

✅ **Holds.** On the 1000 × 1000 screen, all four pickers opened entirely on the desktop with nothing cut off at any edge: twice after copying the three-line text (preview "51 characters"), and twice after copying the 640 × 400 image. The image pickers showed the preview "Image · 640 × 400" above the actions. Every time, the footer was there and ended with "Esc Cancel".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: on a 1000 × 1000 screen the picker shows whole, with its preview
Given a screen 1000 × 1000 pixels, and Shapeshifter was just started on it
When a text of three lines is copied and the user holds Ctrl+V until the picker appears, twice
And then a 640 × 400 image is copied and the user does the same, twice
Then every time the picker is entirely on the screen, with its preview ("51 characters", "640 × 400") and its footer with "Esc"
```

**Test data**

- chose “Set the screen size” in “Tool to run”
- typed “1000” into “Width in pixels, such as 1000”
- typed “1000” into “Height in pixels, such as 1000”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “First line of text
Second line here
Thi…” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy a picture” in “Tool to run”
- typed “640” into “Width in pixels (empty: 4)”
- typed “400” into “Height in pixels (empty: 3)”
- the screen set to 1000 × 1000 and Shapeshifter restarted on it
- a three-line text of 51 characters copied: "First line of text / Second line here / Third line here"
- a 640 × 400 picture copied

**Steps** (45)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Set the screen size” in “Tool to run”">

3. after: type “1000” into “Width in pixels, such as 1000”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “1000” into “Width in pixels, such as 1000”">

4. after: type “1000” into “Height in pixels, such as 1000”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “1000” into “Height in pixels, such as 1000”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 2 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 2 s">

10. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Copy text” in “Tool to run”">

11. after: type “First line of text
Second line here
Thi…” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “First line of text
Second line here
Thi…” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Hold down”">

15. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Hold down”">

16. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Hold down”">

17. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after click “Hold down”">

18. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.6 s after click “Hold down”">

19. 👁 watched, click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, click “Let go”">

20. after: click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Hold down”">

21. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.6 s after click “Hold down”">

22. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Hold down”">

23. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after click “Hold down”">

24. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after click “Hold down”">

25. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.5 s after click “Hold down”">

26. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3.1 s after click “Hold down”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-29.png" width="512" alt="step 29: after: choose “Copy a picture” in “Tool to run”">

30. after: type “640” into “Width in pixels (empty: 4)”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “640” into “Width in pixels (empty: 4)”">

31. after: type “400” into “Height in pixels (empty: 3)”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “400” into “Height in pixels (empty: 3)”">

32. after: click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Run tool”">

33. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 0.5 s after click “Hold down”">

34. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.1 s after click “Hold down”">

35. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.6 s after click “Hold down”">

36. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2 s after click “Hold down”">

37. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2.5 s after click “Hold down”">

38. 👁 watched, click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, click “Let go”">

39. after: click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: after: click “Hold down”">

40. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 0.5 s after click “Hold down”">

41. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1.1 s after click “Hold down”">

42. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.5 s after click “Hold down”">

43. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 2 s after click “Hold down”">

44. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.5 s after click “Hold down”">

45. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="on a 1000 × 1000 screen the picker shows whole, with its preview: the final screen">
