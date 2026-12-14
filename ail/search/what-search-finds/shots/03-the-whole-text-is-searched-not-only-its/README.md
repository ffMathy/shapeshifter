# WhatSearchFinds · the whole text is searched, not only its first line

✅ **Holds.** The text editor was emptied first. After searching "saffron" in the picker and pressing Enter, it shows the whole list on separate lines: "eggs", "flour", "milk", "saffron". So the item was found by its last line and pasted whole.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the whole text is searched, not only its first line
Given a shopping list was copied whose last line says "saffron"
When the user searches for "saffron" and taps Enter
Then the whole list is pasted, every line of it
```

**Test data**

- typed “eggs
flour
milk
saffron” into “Text field of Avalonia Application”
- chose “Empty the text editor” in “Tool to run”
- typed “eggs” into “Text field of Avalonia Application”
- typed “flour” into “Text field of Avalonia Application”
- typed “flour”
- chose “Copy text” in “Tool to run”
- typed “eggs
flour
milk
saffron” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “saffron” into “Text field of Shapeshifter”
- a 4-line shopping list "eggs / flour / milk / saffron" copied with the Copy text tool

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “eggs
flour
milk
saffron” into “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “eggs
flour
milk
saffron” into “Text field of Avalonia Application”">

3. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Empty the text editor” in “Tool to run”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “eggs” into “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “eggs” into “Text field of Avalonia Application”">

6. after: type “flour”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “flour”">

7. after: press Enter on “flour”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Enter on “flour”">

8. after: press End<br>
   <img src="step-08.png" width="512" alt="step 8: after: press End">

9. after: press Enter<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Enter">

10. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Copy text” in “Tool to run”">

11. after: type “eggs
flour
milk
saffron” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “eggs
flour
milk
saffron” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Empty the text editor” in “Tool to run”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: click “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Avalonia Application”">

16. after: click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tray icon”">

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Hold down”">

20. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Hold down”">

21. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Hold down”">

22. after: click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Hold down”">

23. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “space” into “Keys to hold, such as ctrl+v”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

27. after: click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Let go”">

28. after: press s<br>
   <img src="step-28.png" width="512" alt="step 28: after: press s">

29. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “saffron” into “Text field of Shapeshifter”">

**The screen it ended on**, after: press Enter on “Text field of Shapeshifter”

<img src="final.png" width="512" alt="the whole text is searched, not only its first line: the final screen">
