# ChangeSettings · a longer delay keeps the history hidden for longer

✅ **Holds.** Delay set to 1500. Ctrl+V was held from just after the click on "Run tool". On watched screens 1–8 (0.3–1.6 s after the click, so at least 1 s of holding) the history is not shown. On screen 9 (1.8 s after the click, about 1.5 s of holding) the Shapeshifter history window appears, listing "first copy".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a longer delay keeps the history hidden for longer
Given the user types 1500 as the delay before the history appears
When the user holds Ctrl and V for one second
Then the history has not appeared yet
When the user keeps holding them for another half second
Then the history appears
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “1500” into “Text field of Shapeshifter”
- chose “Click the text editor's text box” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “first copy” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 2000, v up, key…” into “Steps, such as: ctrl down, v down, wait…”
- typed “ctrl down, v down, wait 2500, v up, esc…” into “Steps, such as: ctrl down, v down, wait…”
- typed “ctrl down, v down, wait 2500, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”
- copied "first copy" so the history has an item

**Steps** (54)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “1500” into “Text field of Shapeshifter”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “1500” into “Text field of Shapeshifter”">

5. after: press Tab on “1500”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Tab on “1500”">

6. after: press Tab on “Delay before the history appears, in mi…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press Tab on “Delay before the history appears, in mi…”">

7. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Click the text editor's text box” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Copy text” in “Tool to run”">

10. after: type “first copy” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “first copy” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Click the text editor's text box” in “Tool to run”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.3 s after click “Hold down”">

16. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Hold down”">

17. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.8 s after click “Hold down”">

18. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Hold down”">

19. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.3 s after click “Hold down”">

20. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Hold down”">

21. 👁 watched, 1.8 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.8 s after click “Hold down”">

22. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Hold down”">

23. after: click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Hold down”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-25.png" width="512" alt="step 25: after: choose “Play a timed key sequence” in “Tool to run”">

26. after: type “ctrl down, v down, wait 2000, v up, key…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl down, v down, wait 2000, v up, key…” into “Steps, such as: ctrl down, v down, wait…”">

27. 👁 watched, 0.3 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.3 s after click “Run tool”">

28. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.5 s after click “Run tool”">

29. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 0.8 s after click “Run tool”">

30. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1 s after click “Run tool”">

31. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.3 s after click “Run tool”">

32. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.6 s after click “Run tool”">

33. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.8 s after click “Run tool”">

34. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.1 s after click “Run tool”">

35. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.3 s after click “Run tool”">

36. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.5 s after click “Run tool”">

37. after: click “Run tool”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Run tool”">

38. after: type “ctrl down, v down, wait 2500, v up, esc…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-38.png" width="512" alt="step 38: after: type “ctrl down, v down, wait 2500, v up, esc…” into “Steps, such as: ctrl down, v down, wait…”">

39. after: type “ctrl down, v down, wait 2500, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “ctrl down, v down, wait 2500, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”">

40. 👁 watched, 0.3 s after click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 0.3 s after click “Run tool”">

41. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.5 s after click “Run tool”">

42. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 0.6 s after click “Run tool”">

43. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 0.8 s after click “Run tool”">

44. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.1 s after click “Run tool”">

45. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1.2 s after click “Run tool”">

46. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1.5 s after click “Run tool”">

47. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1.6 s after click “Run tool”">

48. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1.8 s after click “Run tool”">

49. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 2.1 s after click “Run tool”">

50. 👁 watched, 2.2 s after click “Run tool”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 2.2 s after click “Run tool”">

51. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 2.5 s after click “Run tool”">

52. 👁 watched, 2.7 s after click “Run tool”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 2.7 s after click “Run tool”">

53. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 2.9 s after click “Run tool”">

54. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 3.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a longer delay keeps the history hidden for longer: the final screen">
