# WhatSearchFinds · the whole text is searched, not only its first line

✅ **Holds.** After searching "saffron" and pressing Enter, the empty editor now holds the whole list on three lines: "milk", "eggs", "saffron". Every line was pasted, not just the one that matched.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the whole text is searched, not only its first line
Given a shopping list was copied whose last line says "saffron"
When the user searches for "saffron" and taps Enter
Then the whole list is pasted, every line of it
```

**Test data**

- typed “milk
eggs
saffron” into “Text field of Avalonia Application”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”
- typed “milk” into “Text field of Avalonia Application”
- typed “enter” into “Keys to hold, such as ctrl+v”
- typed “eggs” into “milk”
- typed “eggs” into “Text field of Avalonia Application”
- typed “eggs”
- typed “milk
eggs
saffron” into “Text”
- chose “Read the clipboard” in “Tool to run”
- chose “Empty the text editor” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “saffron”
- typed “saffron” into “Text field of Shapeshifter”
- a three-line shopping list "milk / eggs / saffron" copied with the desktop's Copy text tool (checked with Read the clipboard)

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “milk
eggs
saffron” into “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “milk
eggs
saffron” into “Text field of Avalonia Application”">

3. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

4. after: click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tap”">

5. after: type “milk” into “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “milk” into “Text field of Avalonia Application”">

6. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “enter” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. after: type “eggs” into “milk”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “eggs” into “milk”">

9. after: type “eggs” into “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “eggs” into “Text field of Avalonia Application”">

10. after: type “eggs”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “eggs”">

11. after: press End on “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press End on “Text field of Avalonia Application”">

12. after: type “milk
eggs
saffron” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “milk
eggs
saffron” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Read the clipboard” in “Tool to run”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: choose “Empty the text editor” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Empty the text editor” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: click “Text field of Avalonia Application”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Text field of Avalonia Application”">

19. after: click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tray icon”">

20. after: click “Text field of Avalonia Application”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Text field of Avalonia Application”">

21. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

22. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.5 s after click “Hold down”">

23. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.9 s after click “Hold down”">

24. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.3 s after click “Hold down”">

25. after: click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Hold down”">

26. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “space” into “Keys to hold, such as ctrl+v”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

30. after: click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Let go”">

31. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “s” into “Keys to hold, such as ctrl+v”">

32. after: click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Tap”">

33. after: type “saffron”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “saffron”">

34. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-34.png" width="512" alt="step 34: after: type “saffron” into “Text field of Shapeshifter”">

35. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-35.png" width="512" alt="step 35: after: type “enter” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the whole text is searched, not only its first line: the final screen">
