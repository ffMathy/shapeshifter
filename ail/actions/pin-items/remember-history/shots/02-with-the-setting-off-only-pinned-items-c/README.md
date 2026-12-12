# RememberHistory · with the setting off, only pinned items come back

✅ **Holds.** After restarting Shapeshifter (with the setting confirmed off), holding Ctrl+V showed a history with only "current" (1 item) and no "lost". Listing the data folder shows only ./config/, ./data/instance.json, ./data/instance.lock, ./logs/… and ./temp/, so no saved history (no History folder or order.json) is there. Note: clicking "Quit Shapeshifter" in the tray menu three times left the Settings window open, so the restart was done with the "Start Shapeshifter again" tool.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: with the setting off, only pinned items come back
Given the setting was never turned on, and "lost" and then "current" were copied
When the user quits Shapeshifter and starts it again
Then the history shows "current", which is still on the clipboard, but not "lost"
And no saved history is in Shapeshifter's data folder
```

**Test data**

- typed “lost” into “Text”
- typed “current” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “List Shapeshifter's data folder” in “Tool to run”
- copied "lost" and then "current" with the Copy text tool, with "Remember history after restart" left off

**Steps** (47)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “lost” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “lost” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “current” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “current” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “right” into “Button: left (empty) or right”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Quit Shapeshifter”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Quit Shapeshifter”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. 👁 watched, 0.6 s after click “Quit Shapeshifter”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Quit Shapeshifter”">

16. 👁 watched, 1.1 s after click “Quit Shapeshifter”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Quit Shapeshifter”">

17. 👁 watched, 1.5 s after click “Quit Shapeshifter”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Quit Shapeshifter”">

18. 👁 watched, click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, click “Run tool”">

19. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Run tool”">

20. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Run tool”">

21. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Run tool”">

22. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Run tool”">

23. after: click “Quit Shapeshifter”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Quit Shapeshifter”">

24. after: wait 1.5 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 1.5 s">

25. 👁 watched, 0.8 s after click “Quit Shapeshifter”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.8 s after click “Quit Shapeshifter”">

26. 👁 watched, 1.5 s after click “Quit Shapeshifter”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.5 s after click “Quit Shapeshifter”">

27. 👁 watched, 2.3 s after click “Quit Shapeshifter”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.3 s after click “Quit Shapeshifter”">

28. 👁 watched, 3 s after click “Quit Shapeshifter”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after click “Quit Shapeshifter”">

29. after: click “Quit Shapeshifter”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Quit Shapeshifter”">

30. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-30.png" width="512" alt="step 30: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

31. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after click “Run tool”">

32. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2 s after click “Run tool”">

33. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 3 s after click “Run tool”">

34. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 4 s after click “Run tool”">

35. after: click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Run tool”">

36. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

37. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.5 s after click “Hold down”">

38. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.1 s after click “Hold down”">

39. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.5 s after click “Hold down”">

40. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2 s after click “Hold down”">

41. after: click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: after: click “Hold down”">

42. after: click “Let go”<br>
   <img src="step-42.png" width="512" alt="step 42: after: click “Let go”">

43. after: choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-43.png" width="512" alt="step 43: after: choose “List Shapeshifter's data folder” in “Tool to run”">

44. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 0.5 s after click “Run tool”">

45. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 1 s after click “Run tool”">

46. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1.5 s after click “Run tool”">

47. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 2 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="with the setting off, only pinned items come back: the final screen">
