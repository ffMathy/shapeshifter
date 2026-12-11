# PinItems · a pinned item offers Unpin, and unpinning lets it move down again

✅ **Holds.** With sticky pinned and chosen, Right showed the actions Paste, Paste as file, Upload and paste link, Search the web, Unpin from clipboard. Up then letting go of Ctrl unpinned it. After copying "newest" the picker listed newest, then sticky (now offering "Pin to clipboard"), then next. Tapping 1 and letting go of Ctrl pasted "newest" into the target text field, which now shows "newest".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a pinned item offers Unpin, and unpinning lets it move down again
Given "sticky" was pinned and "next" was copied after it
When the user chooses "sticky" and taps Right
Then its actions are "Paste", "Paste as file", "Upload and paste link", "Search the web", "Unpin from clipboard"
When the user taps Up and lets go of Ctrl, then copies "newest"
Then "newest" is listed above "sticky", and tapping 1 pastes "newest"
```

**Test data**

- typed “sticky” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “next” into “Text”
- typed “newest” into “Text”
- typed “1” into “Keys to hold, such as ctrl+v”
- "sticky" copied and pinned through the picker's Pin to clipboard action
- "next" copied after it
- "newest" copied after unpinning sticky

**Steps** (50)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “sticky” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “sticky” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1.5 s">

7. after: click “Let go”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Let go”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “right” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “up” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “next” into “Text”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “next” into “Text”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: click “Text field of Avalonia Application”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Text field of Avalonia Application”">

23. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.1 s after click “Hold down”">

24. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Hold down”">

25. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3 s after click “Hold down”">

26. after: click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Hold down”">

27. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “up” into “Keys to hold, such as ctrl+v”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “right” into “Keys to hold, such as ctrl+v”">

30. after: click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Tap”">

31. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “up” into “Keys to hold, such as ctrl+v”">

32. after: click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Tap”">

33. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

34. after: click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Let go”">

35. after: type “newest” into “Text”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “newest” into “Text”">

36. after: click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Run tool”">

37. after: click “Text field of Avalonia Application”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Text field of Avalonia Application”">

38. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1 s after click “Hold down”">

39. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 2.1 s after click “Hold down”">

40. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 3.1 s after click “Hold down”">

41. after: click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Hold down”">

42. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-42.png" width="512" alt="step 42: after: type “1” into “Keys to hold, such as ctrl+v”">

43. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.1 s after click “Tap”">

44. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.1 s after click “Tap”">

45. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

46. after: click “Tap”<br>
   <img src="step-46.png" width="512" alt="step 46: after: click “Tap”">

47. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.6 s after click “Let go”">

48. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1 s after click “Let go”">

49. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.6 s after click “Let go”">

50. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 2.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="a pinned item offers Unpin, and unpinning lets it move down again: the final screen">
