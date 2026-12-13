# PinItems · pinning keeps an item at the top

✅ **Holds.** Choosing Pin and letting go of Ctrl closed the picker with nothing pasted; the editor stayed empty. After copying "even later", the picker listed "keep" above "even later" with a pin. Letting go pasted "even later". With the editor emptied, tapping 1 and letting go pasted "keep", which the editor shows now.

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
- typed “1” into “Keys to hold, such as ctrl+v”
- copied "keep", then "later"; pinned "keep" from the picker (Down, Right, Up, let go)
- copied "even later" after the pin

**Steps** (53)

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

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “down” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “right” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “up” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Let go”">

20. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Let go”">

21. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Let go”">

22. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Let go”">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. after: type “even later” into “Text”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “even later” into “Text”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.8 s after click “Hold down”">

27. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.6 s after click “Hold down”">

28. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.3 s after click “Hold down”">

29. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 3.1 s after click “Hold down”">

30. after: click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Hold down”">

31. 👁 watched, 0.8 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.8 s after click “Let go”">

32. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Let go”">

33. 👁 watched, 2.3 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2.3 s after click “Let go”">

34. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 3.1 s after click “Let go”">

35. after: click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Let go”">

36. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-36.png" width="512" alt="step 36: after: choose “Empty the text editor” in “Tool to run”">

37. after: click “Run tool”<br>
   <img src="step-37.png" width="512" alt="step 37: after: click “Run tool”">

38. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.6 s after click “Hold down”">

39. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.1 s after click “Hold down”">

40. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.6 s after click “Hold down”">

41. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 2 s after click “Hold down”">

42. after: click “Hold down”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Hold down”">

43. after: type “1” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-43.png" width="512" alt="step 43: after: type “1” into “Keys to hold, such as ctrl+v”">

44. 👁 watched, 0.8 s after click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 0.8 s after click “Tap”">

45. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1.6 s after click “Tap”">

46. 👁 watched, 2.3 s after click “Tap”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 2.3 s after click “Tap”">

47. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 3 s after click “Tap”">

48. after: click “Tap”<br>
   <img src="step-48.png" width="512" alt="step 48: after: click “Tap”">

49. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-49.png" width="512" alt="step 49: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

50. 👁 watched, 0.8 s after click “Let go”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 0.8 s after click “Let go”">

51. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 1.6 s after click “Let go”">

52. 👁 watched, 2.3 s after click “Let go”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 2.3 s after click “Let go”">

53. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 3.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="pinning keeps an item at the top: the final screen">
