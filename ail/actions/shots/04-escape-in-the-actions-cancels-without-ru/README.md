# Actions · Escape in the actions cancels without running anything

✅ **Holds.** After tapping Right, Down (Paste as file chosen) and Escape, then letting go of Ctrl+V, the picker is gone and the text box is still empty: nothing was pasted. Reading the clipboard gives "Text: calm" in plain-text formats only (TARGETS, UTF8_STRING, text/plain…), not a file, so the clipboard is unchanged.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Escape in the actions cancels without running anything
Given "calm" was copied
When the user holds Ctrl+V until the picker appears, taps Right, Down and Escape
And lets go of Ctrl
Then nothing is pasted and the clipboard is unchanged
```

**Test data**

- typed “calm” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- copied the text "calm" with the desktop's Copy text tool

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “calm” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “calm” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after click “Hold down”">

8. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Hold down”">

9. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “down” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “escape” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Tap”">

16. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Tap”">

17. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Tap”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Let go”">

20. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Let go”">

21. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Let go”">

22. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.5 s after click “Let go”">

25. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1 s after click “Let go”">

26. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.5 s after click “Let go”">

27. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after click “Let go”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-29.png" width="512" alt="step 29: after: choose “Read the clipboard” in “Tool to run”">

30. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Run tool”">

31. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after click “Run tool”">

32. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Escape in the actions cancels without running anything: the final screen">
