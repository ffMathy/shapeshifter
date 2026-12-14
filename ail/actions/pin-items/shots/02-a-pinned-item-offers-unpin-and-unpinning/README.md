# PinItems · a pinned item offers Unpin, and unpinning lets it move down again

✅ **Holds.** Tapping Right on the pinned "sticky" listed Paste, Paste as file, Upload and paste link, Search the web and Unpin from clipboard. Tapping Up and letting go of Ctrl unpinned it. After copying "newest", the picker listed "newest" above "sticky". Tapping 1 and letting go of Ctrl pasted "newest": the target window's text field now reads "newest" and the picker is closed.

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
- typed “Right” into “Keys to hold, such as ctrl+v”
- typed “Up” into “Keys to hold, such as ctrl+v”
- typed “next” into “Text”
- typed “newest” into “Text”
- typed “1” into “Keys to hold, such as ctrl+v”
- copied "sticky" and pinned it from the picker, then copied "next"
- unpinned "sticky" from the picker, then copied "newest"

**Steps** (51)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “sticky” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “sticky” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Right” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: type “Up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Up” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: type “next” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “next” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Hold down”">

20. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Hold down”">

21. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Hold down”">

22. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Hold down”">

23. after: click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Hold down”">

24. after: type “Up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “Up” into “Keys to hold, such as ctrl+v”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. after: type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “Right” into “Keys to hold, such as ctrl+v”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. after: type “Up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “Up” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. after: click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Let go”">

32. after: type “newest” into “Text”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “newest” into “Text”">

33. after: click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Run tool”">

34. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.5 s after click “Hold down”">

35. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.1 s after click “Hold down”">

36. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1.5 s after click “Hold down”">

37. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2 s after click “Hold down”">

38. after: click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Hold down”">

39. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “1” into “Keys to hold, such as ctrl+v”">

40. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 0.6 s after click “Tap”">

41. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1.1 s after click “Tap”">

42. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.5 s after click “Tap”">

43. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 2.1 s after click “Tap”">

44. after: click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Tap”">

45. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-45.png" width="512" alt="step 45: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

46. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 0.6 s after click “Let go”">

47. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1 s after click “Let go”">

48. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1.5 s after click “Let go”">

49. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 2 s after click “Let go”">

50. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 2.5 s after click “Let go”">

51. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 3.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="a pinned item offers Unpin, and unpinning lets it move down again: the final screen">
