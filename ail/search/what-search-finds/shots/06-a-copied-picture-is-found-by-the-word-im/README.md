# WhatSearchFinds · a copied picture is found by the word image

✅ **Holds.** After searching "image album" the history shows "1 item": only "Image · 24 × 24" (from window "album") remains, and the caption copied in the same window is gone.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copied picture is found by the word image
Given a picture and then a caption were copied in a window titled "album"
When the user searches for "image album"
Then only the picture is left, titled "Image · 24 × 24"
```

**Test data**

- chose “Title the text editor's window” in “Tool to run”
- typed “album” into “Title, such as album”
- chose “Copy a picture” in “Tool to run”
- typed “24” into “Width in pixels (empty: 4)”
- typed “24” into “Height in pixels (empty: 3)”
- chose “Copy text” in “Tool to run”
- typed “a sunny beach caption” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “image album” into “Text field of Shapeshifter”
- the text editor's window titled "album"
- a 24 × 24 picture copied in that window
- then the text "a sunny beach caption" copied in that window

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Title the text editor's window” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Title the text editor's window” in “Tool to run”">

3. after: type “album” into “Title, such as album”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “album” into “Title, such as album”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy a picture” in “Tool to run”">

6. after: type “24” into “Width in pixels (empty: 4)”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “24” into “Width in pixels (empty: 4)”">

7. after: type “24” into “Height in pixels (empty: 3)”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “24” into “Height in pixels (empty: 3)”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Copy text” in “Tool to run”">

10. after: type “a sunny beach caption” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “a sunny beach caption” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1.5 s">

15. after: click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tray icon”">

16. after: click “Text field of Avalonia Application”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Text field of Avalonia Application”">

17. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Hold down”">

19. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Hold down”">

20. 👁 watched, 1.8 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.8 s after click “Hold down”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “space” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

26. after: click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Let go”">

27. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “s” into “Keys to hold, such as ctrl+v”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: type “image album” into “Text field of Shapeshifter”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “image album” into “Text field of Shapeshifter”">

**The screen it ended on**, after: type “image album” into “Text field of Shapeshifter”

<img src="final.png" width="512" alt="a copied picture is found by the word image: the final screen">
