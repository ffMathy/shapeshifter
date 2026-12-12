# WhatSearchFinds · an item is found by the window it was copied from

✅ **Holds.** The editor was emptied first. I opened the picker, searched for "notes" and pressed Enter. The picker closed and the editor (window titled "notes") now reads "sunny weather". The text itself doesn't contain "notes", so the item was found by the window it was copied from, and it was pasted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an item is found by the window it was copied from
Given "sunny weather" was copied in a window titled "notes"
When the user searches for "notes" and taps Enter
Then "sunny weather" is pasted
```

**Test data**

- chose “Title the text editor's window” in “Tool to run”
- typed “notes” into “Title, such as album”
- chose “Copy text” in “Tool to run”
- typed “sunny weather” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “notes” into “Text field of Shapeshifter”
- chose “Empty the text editor” in “Tool to run”
- the text editor's window titled "notes"
- "sunny weather" copied while the "notes" window was active

**Steps** (41)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Title the text editor's window” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Title the text editor's window” in “Tool to run”">

3. after: type “notes” into “Title, such as album”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes” into “Title, such as album”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy text” in “Tool to run”">

6. after: type “sunny weather” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “sunny weather” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Click the text editor's text box” in “Tool to run”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Text field of Avalonia Application”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Hold down”">

15. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Hold down”">

16. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Hold down”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “space” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

22. after: click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Let go”">

23. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “s” into “Keys to hold, such as ctrl+v”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. after: type “notes” into “Text field of Shapeshifter”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “notes” into “Text field of Shapeshifter”">

26. after: press Enter on “Text field of Shapeshifter”<br>
   <img src="step-26.png" width="512" alt="step 26: after: press Enter on “Text field of Shapeshifter”">

27. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-27.png" width="512" alt="step 27: after: choose “Empty the text editor” in “Tool to run”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

29. after: click “Text field of Avalonia Application”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Text field of Avalonia Application”">

30. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.5 s after click “Hold down”">

32. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1 s after click “Hold down”">

33. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.5 s after click “Hold down”">

34. after: click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Hold down”">

35. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “space” into “Keys to hold, such as ctrl+v”">

36. after: click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Tap”">

37. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-37.png" width="512" alt="step 37: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

38. after: click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Let go”">

39. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-39.png" width="512" alt="step 39: after: type “s” into “Keys to hold, such as ctrl+v”">

40. after: click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Tap”">

41. after: type “notes” into “Text field of Shapeshifter”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “notes” into “Text field of Shapeshifter”">

**The screen it ended on**, after: press Enter on “Text field of Shapeshifter”

<img src="final.png" width="512" alt="an item is found by the window it was copied from: the final screen">
