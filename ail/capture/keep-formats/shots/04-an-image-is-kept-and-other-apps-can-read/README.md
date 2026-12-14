# KeepFormats · an image is kept, and other apps can read it back

✅ **Holds.** After picking the "Image · 4 × 3" item and pasting it, I read the clipboard twice. Both reads (runs 3 and 4) returned image/png at 4×3. My notes don't show the readout comparing the pixel bytes, so "the same pixels" rests on matching format and size, not a byte-level comparison. Afterwards I copied "after image paste". The history now shows it as the newest item ("Just now"), above the image and "plain after image", so Shapeshifter is still running and capturing copies.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an image is kept, and other apps can read it back
Given an image was copied
And some text was copied after it
When the user picks the image from the history and pastes it
Then any app that asks for the image gets the same pixels, every time it asks
And Shapeshifter keeps running and capturing copies
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “plain after image” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- typed “after image paste” into “Text”
- a 4×3 picture copied with the "Copy a picture" tool, then the text "plain after image" copied after it
- the text "after image paste" copied after pasting the image, to check capture still works

**Steps** (41)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Copy text” in “Tool to run”">

5. after: type “plain after image” into “Text”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “plain after image” into “Text”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.6 s after click “Hold down”">

11. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Hold down”">

12. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Hold down”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “down” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Let go”">

17. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Let go”">

18. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Let go”">

19. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.6 s after click “Let go”">

22. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Let go”">

23. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Let go”">

24. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after click “Let go”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “Read the clipboard” in “Tool to run”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: wait 1.5 s<br>
   <img src="step-28.png" width="512" alt="step 28: after: wait 1.5 s">

29. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after click “Run tool”">

30. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.1 s after click “Run tool”">

31. after: click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Run tool”">

32. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-32.png" width="512" alt="step 32: after: choose “Copy text” in “Tool to run”">

33. after: type “after image paste” into “Text”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “after image paste” into “Text”">

34. after: click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Run tool”">

35. after: click “Tray icon”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Tray icon”">

36. after: click “Text field of Avalonia Application”<br>
   <img src="step-36.png" width="512" alt="step 36: after: click “Text field of Avalonia Application”">

37. after: click<br>
   <img src="step-37.png" width="512" alt="step 37: after: click">

38. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 0.6 s after click “Hold down”">

39. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.1 s after click “Hold down”">

40. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1.6 s after click “Hold down”">

41. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="an image is kept, and other apps can read it back: the final screen">
