# PinItems · a deleted pinned item does not come back

✅ **Holds.** After deleting the pinned "doomed" in the picker and restarting Shapeshifter, holding Ctrl+V opens the picker on "Nothing copied yet" with no items listed. "doomed" is not shown, as the Then requires. "other" is also gone, as expected for unpinned history after a restart.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a deleted pinned item does not come back
Given "doomed" was pinned and "other" was copied after it
When the user chooses "doomed" in the picker and taps Delete, then quits and starts Shapeshifter again
Then the history does not show "doomed"
```

**Test data**

- typed “doomed” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “other” into “Text”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “delete” into “Keys to hold, such as ctrl+v”
- chose “Start Shapeshifter again” in “Tool to run”
- "doomed" copied and pinned with the picker's Pin to clipboard action
- "other" copied after it
- "doomed" then deleted in the picker with Delete before restarting

**Steps** (50)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “doomed” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “doomed” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “down” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Let go”">

17. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Let go”">

18. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Let go”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.6 s after click “Let go”">

22. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Let go”">

23. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Let go”">

24. 👁 watched, type “other” into “Text”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, type “other” into “Text”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Run tool”">

27. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after click “Hold down”">

28. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.1 s after click “Hold down”">

29. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.6 s after click “Hold down”">

30. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.1 s after click “Hold down”">

31. after: click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Hold down”">

32. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “up” into “Keys to hold, such as ctrl+v”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: type “delete” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “delete” into “Keys to hold, such as ctrl+v”">

35. after: click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tap”">

36. after: click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Let go”">

37. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

38. 👁 watched, 0.7 s after click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.7 s after click “Let go”">

39. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.1 s after click “Let go”">

40. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.6 s after click “Let go”">

41. after: click “Let go”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Let go”">

42. after: choose “Start Shapeshifter again” in “Tool to run”<br>
   <img src="step-42.png" width="512" alt="step 42: after: choose “Start Shapeshifter again” in “Tool to run”">

43. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.1 s after click “Run tool”">

44. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2.1 s after click “Run tool”">

45. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 3 s after click “Run tool”">

46. after: click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: after: click “Run tool”">

47. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.8 s after click “Hold down”">

48. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1.6 s after click “Hold down”">

49. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 2.3 s after click “Hold down”">

50. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a deleted pinned item does not come back: the final screen">
