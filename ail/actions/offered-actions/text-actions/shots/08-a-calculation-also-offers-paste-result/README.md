# TextActions · a calculation also offers Paste result

✅ **Holds.** With Ctrl+V held, the history opened with "12*7+3" selected. Its Actions list reads, in order: "Paste", "Paste as file", "Upload and paste link", "Paste result" ("Calculates this and pastes 87."), "Search the web", "Pin to clipboard". That matches the scenario exactly. The → key in the sequence was ignored (unknown key name), but the item's actions were already shown beside the selected item.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a calculation also offers Paste result
Given the text "12*7+3" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste result", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “12*7+3” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 1000, v up, wai…” into “Steps, such as: ctrl down, v down, wait…”
- copied the text "12*7+3" as the only history item

**Steps** (42)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “12*7+3” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “12*7+3” into “Text”">

3. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1.1 s after click “Run tool”">

4. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 2.1 s after click “Run tool”">

5. 👁 watched, choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, choose “Click Shapeshifter's tray icon” in “Tool to run”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Run tool”">

8. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Run tool”">

9. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Run tool”">

10. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Run tool”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Text field of Avalonia Application”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Hold down”">

15. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Hold down”">

16. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Hold down”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: wait 1 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 1 s">

19. 👁 watched, 0.6 s after wait 1.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after wait 1.5 s">

20. 👁 watched, 1.1 s after wait 1.5 s<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after wait 1.5 s">

21. 👁 watched, 1.6 s after wait 1.5 s<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after wait 1.5 s">

22. 👁 watched, 2.1 s after wait 1.5 s<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after wait 1.5 s">

23. after: wait 1.5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 1.5 s">

24. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.6 s after click “Let go”">

25. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.1 s after click “Let go”">

26. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Let go”">

27. after: click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Let go”">

28. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-28.png" width="512" alt="step 28: after: choose “Play a timed key sequence” in “Tool to run”">

29. after: type “ctrl down, v down, wait 1000, v up, wai…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “ctrl down, v down, wait 1000, v up, wai…” into “Steps, such as: ctrl down, v down, wait…”">

30. after: click “Text field of Avalonia Application”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Text field of Avalonia Application”">

31. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.6 s after click “Run tool”">

32. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.1 s after click “Run tool”">

33. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Run tool”">

34. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.1 s after click “Run tool”">

35. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.6 s after click “Run tool”">

36. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 3.1 s after click “Run tool”">

37. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 3.6 s after click “Run tool”">

38. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 4.1 s after click “Run tool”">

39. 👁 watched, 4.6 s after click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 4.6 s after click “Run tool”">

40. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 5.1 s after click “Run tool”">

41. 👁 watched, 5.6 s after click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 5.6 s after click “Run tool”">

42. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 6.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a calculation also offers Paste result: the final screen">
