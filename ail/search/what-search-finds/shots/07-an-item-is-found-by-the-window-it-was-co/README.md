# WhatSearchFinds · an item is found by the window it was copied from

✅ **Holds.** After searching "notes" and pressing Enter, the notes editor went from empty (watched screen 1) to showing "sunny weather" (screen 2 onward). A search with no match would do nothing on Enter, so the item was found by its window title and pasted.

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “notes” into “Text field of Shapeshifter”
- the text editor's window titled "notes"
- "sunny weather" copied in that window

**Steps** (22)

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

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: click “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Text field of Avalonia Application”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “s” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “notes” into “Text field of Shapeshifter”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “notes” into “Text field of Shapeshifter”">

19. 👁 watched, 0.5 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after press Enter on “Text field of Shapeshifter”">

20. 👁 watched, 1 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after press Enter on “Text field of Shapeshifter”">

21. 👁 watched, 1.6 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after press Enter on “Text field of Shapeshifter”">

22. 👁 watched, 2 s after press Enter on “Text field of Shapeshifter”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after press Enter on “Text field of Shapeshifter”">

**The screen it ended on**, after: press Enter on “Text field of Shapeshifter”

<img src="final.png" width="512" alt="an item is found by the window it was copied from: the final screen">
