# PreviewCard · the path of an image, on Linux

❌ **Does not hold.** not decided after 60 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the path of an image, on Linux
Given the text "/tmp/pictures/sunset.png" was copied and that file exists
When the user moves the choice to it
Then the card shows that image, with a text icon and the path over its darkened bottom, and the strip shows a folder icon and "/tmp/pictures"
```

**Test data**

- chose “Save a picture file” in “Tool to run”
- typed “/tmp/pictures/sunset.png” into “File name, such as red.png”
- typed “orange” into “Colour, such as red”
- chose “Save a file in a folder” in “Tool to run”
- chose “Open a terminal” in “Tool to run”
- typed “mkdir -p /tmp/pictures &amp;&amp; convert -size…” into “Window: XTerm: another app's window, re…”

**Steps** (58)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture file” in “Tool to run”">

3. after: type “/tmp/pictures/sunset.png” into “File name, such as red.png”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “/tmp/pictures/sunset.png” into “File name, such as red.png”">

4. after: type “orange” into “Colour, such as red”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “orange” into “Colour, such as red”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Save a file in a folder” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Save a file in a folder” in “Tool to run”">

7. after: choose “Open a terminal” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Open a terminal” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: press m on “Window: XTerm: another app's window, re…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press m on “Window: XTerm: another app's window, re…”">

10. after: press Control+u on “Window: XTerm: another app's window, re…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Control+u on “Window: XTerm: another app's window, re…”">

11. after: press m on “Window: XTerm: another app's window, re…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press m on “Window: XTerm: another app's window, re…”">

12. after: press k on “Window: XTerm: another app's window, re…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press k on “Window: XTerm: another app's window, re…”">

13. after: press d on “Window: XTerm: another app's window, re…”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press d on “Window: XTerm: another app's window, re…”">

14. after: press i on “Window: XTerm: another app's window, re…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press i on “Window: XTerm: another app's window, re…”">

15. after: press r on “Window: XTerm: another app's window, re…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press r on “Window: XTerm: another app's window, re…”">

16. after: press Space on “Window: XTerm: another app's window, re…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Space on “Window: XTerm: another app's window, re…”">

17. after: press Slash on “Window: XTerm: another app's window, re…”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Slash on “Window: XTerm: another app's window, re…”">

18. after: press t on “Window: XTerm: another app's window, re…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: press t on “Window: XTerm: another app's window, re…”">

19. after: press m on “Window: XTerm: another app's window, re…”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press m on “Window: XTerm: another app's window, re…”">

20. after: press p on “Window: XTerm: another app's window, re…”<br>
   <img src="step-20.png" width="512" alt="step 20: after: press p on “Window: XTerm: another app's window, re…”">

21. after: press Slash on “Window: XTerm: another app's window, re…”<br>
   <img src="step-21.png" width="512" alt="step 21: after: press Slash on “Window: XTerm: another app's window, re…”">

22. after: press p on “Window: XTerm: another app's window, re…”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press p on “Window: XTerm: another app's window, re…”">

23. after: press i on “Window: XTerm: another app's window, re…”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press i on “Window: XTerm: another app's window, re…”">

24. after: press c on “Window: XTerm: another app's window, re…”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press c on “Window: XTerm: another app's window, re…”">

25. after: press t on “Window: XTerm: another app's window, re…”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press t on “Window: XTerm: another app's window, re…”">

26. after: press u on “Window: XTerm: another app's window, re…”<br>
   <img src="step-26.png" width="512" alt="step 26: after: press u on “Window: XTerm: another app's window, re…”">

27. after: press r on “Window: XTerm: another app's window, re…”<br>
   <img src="step-27.png" width="512" alt="step 27: after: press r on “Window: XTerm: another app's window, re…”">

28. after: press e on “Window: XTerm: another app's window, re…”<br>
   <img src="step-28.png" width="512" alt="step 28: after: press e on “Window: XTerm: another app's window, re…”">

29. after: press s on “Window: XTerm: another app's window, re…”<br>
   <img src="step-29.png" width="512" alt="step 29: after: press s on “Window: XTerm: another app's window, re…”">

30. after: press Semicolon on “Window: XTerm: another app's window, re…”<br>
   <img src="step-30.png" width="512" alt="step 30: after: press Semicolon on “Window: XTerm: another app's window, re…”">

31. after: press c on “Window: XTerm: another app's window, re…”<br>
   <img src="step-31.png" width="512" alt="step 31: after: press c on “Window: XTerm: another app's window, re…”">

32. after: press o on “Window: XTerm: another app's window, re…”<br>
   <img src="step-32.png" width="512" alt="step 32: after: press o on “Window: XTerm: another app's window, re…”">

33. after: press n on “Window: XTerm: another app's window, re…”<br>
   <img src="step-33.png" width="512" alt="step 33: after: press n on “Window: XTerm: another app's window, re…”">

34. after: press v on “Window: XTerm: another app's window, re…”<br>
   <img src="step-34.png" width="512" alt="step 34: after: press v on “Window: XTerm: another app's window, re…”">

35. after: press e on “Window: XTerm: another app's window, re…”<br>
   <img src="step-35.png" width="512" alt="step 35: after: press e on “Window: XTerm: another app's window, re…”">

36. after: press r on “Window: XTerm: another app's window, re…”<br>
   <img src="step-36.png" width="512" alt="step 36: after: press r on “Window: XTerm: another app's window, re…”">

37. after: press t on “Window: XTerm: another app's window, re…”<br>
   <img src="step-37.png" width="512" alt="step 37: after: press t on “Window: XTerm: another app's window, re…”">

38. after: press Space on “Window: XTerm: another app's window, re…”<br>
   <img src="step-38.png" width="512" alt="step 38: after: press Space on “Window: XTerm: another app's window, re…”">

39. after: press Minus on “Window: XTerm: another app's window, re…”<br>
   <img src="step-39.png" width="512" alt="step 39: after: press Minus on “Window: XTerm: another app's window, re…”">

40. after: press s on “Window: XTerm: another app's window, re…”<br>
   <img src="step-40.png" width="512" alt="step 40: after: press s on “Window: XTerm: another app's window, re…”">

41. after: press i on “Window: XTerm: another app's window, re…”<br>
   <img src="step-41.png" width="512" alt="step 41: after: press i on “Window: XTerm: another app's window, re…”">

42. after: press z on “Window: XTerm: another app's window, re…”<br>
   <img src="step-42.png" width="512" alt="step 42: after: press z on “Window: XTerm: another app's window, re…”">

43. after: press e on “Window: XTerm: another app's window, re…”<br>
   <img src="step-43.png" width="512" alt="step 43: after: press e on “Window: XTerm: another app's window, re…”">

44. after: press Space on “Window: XTerm: another app's window, re…”<br>
   <img src="step-44.png" width="512" alt="step 44: after: press Space on “Window: XTerm: another app's window, re…”">

45. after: press 3 on “Window: XTerm: another app's window, re…”<br>
   <img src="step-45.png" width="512" alt="step 45: after: press 3 on “Window: XTerm: another app's window, re…”">

46. after: press 2 on “Window: XTerm: another app's window, re…”<br>
   <img src="step-46.png" width="512" alt="step 46: after: press 2 on “Window: XTerm: another app's window, re…”">

47. after: press 0 on “Window: XTerm: another app's window, re…”<br>
   <img src="step-47.png" width="512" alt="step 47: after: press 0 on “Window: XTerm: another app's window, re…”">

48. after: press x on “Window: XTerm: another app's window, re…”<br>
   <img src="step-48.png" width="512" alt="step 48: after: press x on “Window: XTerm: another app's window, re…”">

49. after: press 2 on “Window: XTerm: another app's window, re…”<br>
   <img src="step-49.png" width="512" alt="step 49: after: press 2 on “Window: XTerm: another app's window, re…”">

50. after: press 0 on “Window: XTerm: another app's window, re…”<br>
   <img src="step-50.png" width="512" alt="step 50: after: press 0 on “Window: XTerm: another app's window, re…”">

51. after: press 0 on “Window: XTerm: another app's window, re…”<br>
   <img src="step-51.png" width="512" alt="step 51: after: press 0 on “Window: XTerm: another app's window, re…”">

52. after: press Space on “Window: XTerm: another app's window, re…”<br>
   <img src="step-52.png" width="512" alt="step 52: after: press Space on “Window: XTerm: another app's window, re…”">

53. after: press x on “Window: XTerm: another app's window, re…”<br>
   <img src="step-53.png" width="512" alt="step 53: after: press x on “Window: XTerm: another app's window, re…”">

54. after: press c on “Window: XTerm: another app's window, re…”<br>
   <img src="step-54.png" width="512" alt="step 54: after: press c on “Window: XTerm: another app's window, re…”">

55. after: press Shift+Semicolon on “Window: XTerm: another app's window, re…”<br>
   <img src="step-55.png" width="512" alt="step 55: after: press Shift+Semicolon on “Window: XTerm: another app's window, re…”">

56. after: press o on “Window: XTerm: another app's window, re…”<br>
   <img src="step-56.png" width="512" alt="step 56: after: press o on “Window: XTerm: another app's window, re…”">

57. after: press r on “Window: XTerm: another app's window, re…”<br>
   <img src="step-57.png" width="512" alt="step 57: after: press r on “Window: XTerm: another app's window, re…”">

58. after: press a on “Window: XTerm: another app's window, re…”<br>
   <img src="step-58.png" width="512" alt="step 58: after: press a on “Window: XTerm: another app's window, re…”">

**The screen it ended on**, after: press n on “Window: XTerm: another app's window, re…”

<img src="final.png" width="512" alt="the path of an image, on Linux: the final screen">
