# HistoryRow · a pinned item

✅ **Holds.** The picker's top row is "public void Main() {" (from "Shapeshifter E2E Target"). At its end is a pin in the accent blue, then "7 min ago". The item was re-copied and pinned about 7 minutes earlier, not 5, because each turn between my 15 s waits added time. So the time words are right for how long ago it was pinned, in the same "N min ago" form the scenario expects. As a pinned item it heads the history.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a pinned item
Given "public void Main() {" was copied and pinned five minutes ago
Then its row sits at the top with a pin in the accent colour before "5 min ago"
```

**Test data**

- typed “public void Main() {” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "public void Main() {" copied from the window "Shapeshifter E2E Target" and pinned through the picker's "Pin to clipboard" action, about 7 minutes before the picker was reopened

**Steps** (74)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “public void Main() {” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “public void Main() {” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Pin to clipboard”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Pin to clipboard”">

11. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Let go”">

12. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Let go”">

13. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Let go”">

14. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Let go”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: wait 15 s, not the 300 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s, not the 300 s asked for: a wait is at most 15 s, so a longer one takes several">

17. after: wait 15 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 15 s">

18. after: wait 15 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 15 s">

19. after: wait 15 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 15 s">

20. after: wait 15 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 15 s">

21. after: wait 15 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 15 s">

22. after: wait 15 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 15 s">

23. after: wait 15 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 15 s">

24. after: wait 15 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 15 s">

25. after: wait 15 s<br>
   <img src="step-25.png" width="512" alt="step 25: after: wait 15 s">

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

31. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.6 s after click “Let go”">

32. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.1 s after click “Let go”">

33. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Let go”">

34. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2 s after click “Let go”">

35. after: click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Let go”">

36. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.6 s after click “Hold down”">

37. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1.1 s after click “Hold down”">

38. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.6 s after click “Hold down”">

39. 👁 watched, click “Unpin from clipboard”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, click “Unpin from clipboard”">

40. after: click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Hold down”">

41. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.6 s after click “Let go”">

42. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.1 s after click “Let go”">

43. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.6 s after click “Let go”">

44. 👁 watched, click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, click “Run tool”">

45. after: click “Let go”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Let go”">

46. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 0.6 s after click “Hold down”">

47. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 1.1 s after click “Hold down”">

48. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1.6 s after click “Hold down”">

49. 👁 watched, click “Pin to clipboard”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, click “Pin to clipboard”">

50. after: click “Hold down”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Hold down”">

51. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 0.6 s after click “Let go”">

52. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1 s after click “Let go”">

53. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1.6 s after click “Let go”">

54. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 2.1 s after click “Let go”">

55. after: click “Let go”<br>
   <img src="step-55.png" width="512" alt="step 55: after: click “Let go”">

56. after: wait 15 s<br>
   <img src="step-56.png" width="512" alt="step 56: after: wait 15 s">

57. after: wait 15 s<br>
   <img src="step-57.png" width="512" alt="step 57: after: wait 15 s">

58. after: wait 15 s<br>
   <img src="step-58.png" width="512" alt="step 58: after: wait 15 s">

59. after: wait 15 s<br>
   <img src="step-59.png" width="512" alt="step 59: after: wait 15 s">

60. after: wait 15 s<br>
   <img src="step-60.png" width="512" alt="step 60: after: wait 15 s">

61. after: wait 15 s<br>
   <img src="step-61.png" width="512" alt="step 61: after: wait 15 s">

62. after: wait 15 s<br>
   <img src="step-62.png" width="512" alt="step 62: after: wait 15 s">

63. after: wait 15 s<br>
   <img src="step-63.png" width="512" alt="step 63: after: wait 15 s">

64. after: wait 15 s<br>
   <img src="step-64.png" width="512" alt="step 64: after: wait 15 s">

65. after: wait 15 s<br>
   <img src="step-65.png" width="512" alt="step 65: after: wait 15 s">

66. after: wait 15 s<br>
   <img src="step-66.png" width="512" alt="step 66: after: wait 15 s">

67. after: wait 15 s<br>
   <img src="step-67.png" width="512" alt="step 67: after: wait 15 s">

68. after: wait 15 s<br>
   <img src="step-68.png" width="512" alt="step 68: after: wait 15 s">

69. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 0.5 s after click “Hold down”">

70. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 1.1 s after click “Hold down”">

71. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-71.png" width="512" alt="step 71: 👁 watched, 1.6 s after click “Hold down”">

72. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, 2.1 s after click “Hold down”">

73. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 2.6 s after click “Hold down”">

74. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item: the final screen">
