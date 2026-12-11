# MicaSheets · light

✅ **Holds.** While Ctrl+V is held the Windows light-look picker is open. Its header reads "Clipboard history" with "3 items" at its right end. The chosen row "Second copied item" has a light grey fill and a short blue accent pill at its left edge. The actions panel is headed "Actions for this text", and the "Paste" entry shows "Default" at its end.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: light
Given the Windows look in light mode and three items copied
When the user holds Ctrl+V until the picker appears
Then the header says "Clipboard history" and "3 items" at its end
And the chosen row has a light grey fill and a 3 × 16 accent pill at its start edge
And the actions panel says "Actions for this text", with "Default" at the end of "Paste"
```

**Test data**

- typed “First copied item” into “Text”
- typed “Second copied item” into “Text”
- typed “Third copied item” into “Text”
- chose “Start Shapeshifter again” in “Tool to run”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- typed “light” into “Theme of the Windows look: light or dar…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy text” in “Tool to run”
- Shapeshifter restarted with look=windows, theme=light
- three texts copied: "First copied item", "Third copied item", "Second copied item"

**Steps** (36)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “First copied item” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “First copied item” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “Second copied item” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Second copied item” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Third copied item” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Third copied item” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Start Shapeshifter again” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Start Shapeshifter again” in “Tool to run”">

9. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

10. after: type “light” into “Theme of the Windows look: light or dar…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “light” into “Theme of the Windows look: light or dar…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: click “Text field of Avalonia Application”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Text field of Avalonia Application”">

17. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Hold down”">

18. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Hold down”">

19. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Hold down”">

20. 👁 watched, click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, click “Let go”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-22.png" width="512" alt="step 22: after: choose “Copy text” in “Tool to run”">

23. after: type “First copied item” into “Text”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “First copied item” into “Text”">

24. after: click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Run tool”">

25. after: type “Second copied item” into “Text”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “Second copied item” into “Text”">

26. after: type “Third copied item” into “Text”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “Third copied item” into “Text”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: type “Second copied item” into “Text”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “Second copied item” into “Text”">

29. after: click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Run tool”">

30. after: click “Text field of Avalonia Application”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Text field of Avalonia Application”">

31. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.5 s after click “Hold down”">

32. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.1 s after click “Hold down”">

33. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Hold down”">

34. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.1 s after click “Hold down”">

35. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.5 s after click “Hold down”">

36. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="light: the final screen">
