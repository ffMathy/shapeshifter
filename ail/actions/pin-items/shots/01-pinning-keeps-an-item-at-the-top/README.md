# PinItems · pinning keeps an item at the top

✅ **Holds.** Choosing Pin with Down, Right, Up and letting go closed the picker and left the target editor empty. After copying "even later", the picker listed "keep" above "even later" with a pin. Letting go of Ctrl pasted "even later". In the emptied editor, holding Ctrl+V, tapping 1 and letting go pasted "keep", which the target text box shows now.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pinning keeps an item at the top
Given "keep" and then "later" were copied
When the user holds Ctrl+V until the picker appears, taps Down, Right and Up, and lets go of Ctrl
Then the picker closes and nothing is pasted
When "even later" is copied and the user holds Ctrl+V until the picker appears
Then "keep" is listed above "even later", with a pin
And letting go of Ctrl pastes "even later", while tapping 1 instead pastes "keep"
```

**Test data**

- typed “keep” into “Text”
- typed “later” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “even later” into “Text”
- chose “Empty the text editor” in “Tool to run”
- chose “Click the text editor's text box” in “Tool to run”
- typed “1” into “Keys to hold, such as ctrl+v”
- copied "keep", then "later"
- pinned "keep" from the picker (Down, Right, Up, let go)
- copied "even later" after the pin

**Steps** (61)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “keep” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “keep” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “later” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “later” into “Text”">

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

10. 👁 watched, type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, type “down” into “Keys to hold, such as ctrl+v”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “right” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “up” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Let go”">

18. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Let go”">

19. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Let go”">

20. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Let go”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Let go”">

24. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after click “Let go”">

25. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Let go”">

26. 👁 watched, type “even later” into “Text”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, type “even later” into “Text”">

27. after: click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Let go”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

29. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 0.8 s after click “Hold down”">

30. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.5 s after click “Hold down”">

31. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.3 s after click “Hold down”">

32. 👁 watched, click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, click “Let go”">

33. 👁 watched, 0.8 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 0.8 s after click “Let go”">

34. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.5 s after click “Let go”">

35. 👁 watched, 2.3 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.3 s after click “Let go”">

36. 👁 watched, choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, choose “Empty the text editor” in “Tool to run”">

37. after: click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Hold down”">

38. after: click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Run tool”">

39. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-39.png" width="512" alt="step 39: after: choose “Click the text editor's text box” in “Tool to run”">

40. after: click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Run tool”">

41. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.5 s after click “Hold down”">

42. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1 s after click “Hold down”">

43. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.5 s after click “Hold down”">

44. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 2 s after click “Hold down”">

45. after: click “Hold down”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Hold down”">

46. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-46.png" width="512" alt="step 46: after: type “1” into “Keys to hold, such as ctrl+v”">

47. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.5 s after click “Tap”">

48. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1.1 s after click “Tap”">

49. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.5 s after click “Tap”">

50. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 2 s after click “Tap”">

51. after: click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: after: click “Tap”">

52. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 0.5 s after click “Let go”">

53. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1 s after click “Let go”">

54. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1.5 s after click “Let go”">

55. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 2 s after click “Let go”">

56. after: click “Let go”<br>
   <img src="step-56.png" width="512" alt="step 56: after: click “Let go”">

57. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-57.png" width="512" alt="step 57: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

58. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 0.5 s after click “Let go”">

59. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1 s after click “Let go”">

60. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.5 s after click “Let go”">

61. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="pinning keeps an item at the top: the final screen">
