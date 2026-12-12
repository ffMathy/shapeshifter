# Refraction · kept open

✅ **Holds.** After tapping Space with the picker open (Mac look), the header shows "Clipboard", "5 items" and at its end the hint "Press Enter to paste"; the picker stays open.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: kept open
When the user taps Space
Then the header's hint says "Press Enter to paste"
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “macos” into “Look: linux, windows or macos (empty: l…”
- typed “cmd” into “Paste shortcut shown as: ctrl or cmd (e…”
- chose “Copy text” in “Tool to run”
- typed “First item” into “Text”
- typed “Second item” into “Text”
- typed “Third item” into “Text”
- typed “Fourth item” into “Text”
- typed “Fifth item” into “Text”
- typed “Sixth item” into “Text”
- typed “cmd+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with the macos look and the paste shortcut shown as cmd
- five texts copied: "First item", "Second item", "Fourth item", "Fifth item", "Sixth item"
- picker opened by holding ctrl+v (super+v typed v's instead of opening it)

**Steps** (36)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “macos” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “macos” into “Look: linux, windows or macos (empty: l…”">

4. after: type “cmd” into “Paste shortcut shown as: ctrl or cmd (e…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “cmd” into “Paste shortcut shown as: ctrl or cmd (e…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy text” in “Tool to run”">

8. after: type “First item” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “First item” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Second item” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Second item” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “Third item” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Third item” into “Text”">

13. after: type “Fourth item” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Fourth item” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Fifth item” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Fifth item” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: type “Sixth item” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “Sixth item” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: type “cmd+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “cmd+v” into “Keys to hold, such as ctrl+v”">

20. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Hold down”">

21. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Hold down”">

22. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Hold down”">

23. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Hold down”">

24. after: click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Hold down”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

27. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.8 s after click “Hold down”">

28. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Hold down”">

29. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.3 s after click “Hold down”">

30. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3.1 s after click “Hold down”">

31. after: click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Hold down”">

32. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “space” into “Keys to hold, such as ctrl+v”">

33. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 0.5 s after click “Tap”">

34. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1 s after click “Tap”">

35. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.5 s after click “Tap”">

36. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="kept open: the final screen">
