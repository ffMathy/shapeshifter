# ActionsList · the heading in the Windows look

✅ **Holds.** With Shapeshifter restarted in the Windows look and the text "dotnet run --project src/App" chosen, the picker's actions pane heading says "Actions for this text". The first entry, "Paste", has "Default" written at its end, on the right of its title.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the heading in the Windows look
Given the Windows look and a text chosen
Then the heading says "Actions for this text", and "Default" is written at the end of "Paste"
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- chose “Copy text” in “Tool to run”
- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+shift” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with the Windows look
- copied the text "dotnet run --project src/App" so it is the only item in the history

**Steps** (40)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy text” in “Tool to run”">

6. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “dotnet run --project src/App” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “v” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 1.5 s">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “v” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Tap”">

24. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after click “Tap”">

25. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Tap”">

26. 👁 watched, click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, click “Let go”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-28.png" width="512" alt="step 28: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

29. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

30. after: click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Let go”">

31. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.5 s after click “Run tool”">

32. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1 s after click “Run tool”">

33. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.5 s after click “Run tool”">

34. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2 s after click “Run tool”">

35. after: click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Run tool”">

36. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-36.png" width="512" alt="step 36: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

37. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.5 s after click “Hold down”">

38. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.1 s after click “Hold down”">

39. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.5 s after click “Hold down”">

40. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the heading in the Windows look: the final screen">
