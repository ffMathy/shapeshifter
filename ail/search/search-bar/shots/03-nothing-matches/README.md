# SearchBar · nothing matches

✅ **Holds.** With the query "z", the history pane shows "No matches" and "Nothing you copied contains “z”." in place of the list; the "History" heading and the "1 item" count are gone. The "Actions" heading ("→ to choose") stays in the right pane, and the picker keeps its width (same left and right edges as when it listed the one item). Above "Actions" the preview is an empty card with grey shading at its bottom and a small text icon in its lower left.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: nothing matches
When the query matches nothing
Then the history pane shows "No matches" and "Nothing you copied contains “…”." in place of the list, without the "History" heading or the count
And the actions pane keeps its place, so the picker keeps its width
And the preview above "Actions" is an empty card, grey shading at its bottom, with a small text icon
```

**Test data**

- typed “Grocery list: apples, bread” into “Text”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “zzqx” into “Text field of Shapeshifter”
- typed “z” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- one copied text, "Grocery list: apples, bread", in the history

**Steps** (47)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Grocery list: apples, bread” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Grocery list: apples, bread” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Tap”">

9. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Tap”">

10. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Tap”">

11. 👁 watched, click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, click “Tap”">

12. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Tap”">

13. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Tap”">

14. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Tap”">

15. 👁 watched, click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, click “Hold down”">

16. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Hold down”">

17. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Hold down”">

18. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Hold down”">

19. 👁 watched, type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, type “s” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.6 s after click “Tap”">

22. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Tap”">

23. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after click “Tap”">

24. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Tap”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. 👁 watched, 0.5 s after type “zzqx” into “Text field of Shapeshifter”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.5 s after type “zzqx” into “Text field of Shapeshifter”">

27. 👁 watched, 1 s after type “zzqx” into “Text field of Shapeshifter”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after type “zzqx” into “Text field of Shapeshifter”">

28. 👁 watched, type “z” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, type “z” into “Keys to hold, such as ctrl+v”">

29. after: type “zzqx” into “Text field of Shapeshifter”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “zzqx” into “Text field of Shapeshifter”">

30. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Tap”">

31. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.1 s after click “Tap”">

32. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Tap”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

34. after: click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Let go”">

35. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 0.5 s after click “Tap”">

36. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1 s after click “Tap”">

37. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1.6 s after click “Tap”">

38. after: click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Tap”">

39. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

40. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 0.6 s after click “Let go”">

41. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1.1 s after click “Let go”">

42. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.5 s after click “Let go”">

43. after: click “Let go”<br>
   <img src="step-43.png" width="512" alt="step 43: after: click “Let go”">

44. after: type “z” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-44.png" width="512" alt="step 44: after: type “z” into “Keys to hold, such as ctrl+v”">

45. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 0.6 s after click “Tap”">

46. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1 s after click “Tap”">

47. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1.5 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="nothing matches: the final screen">
