# ChangeSettings · a longer delay keeps the history hidden for longer

✅ **Holds.** With the delay typed as 1500, a 2000 ms Ctrl+V hold showed no history at about 1 s into the hold (screens 6–9, 1.6–2.3 s, plain settings window). The history panel ('Nothing copied yet' with the key hints) appeared on screen 10 at 2.6 s, 1.4 to 2.0 s into the hold. That fits a 1.5 s delay, and it closed when Ctrl was released.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a longer delay keeps the history hidden for longer
Given the user types 1500 as the delay before the history appears
When the user holds Ctrl and V for one second
Then the history has not appeared yet
When the user keeps holding them for another half second
Then the history appears
```

**Test data**

- typed “1500” into “Text field of Shapeshifter”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, wait 2000, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”

**Steps** (43)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: type “1500” into “Text field of Shapeshifter”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “1500” into “Text field of Shapeshifter”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: click “Window: Shapeshifter E2E Target”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Window: Shapeshifter E2E Target”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.3 s after click “Hold down”">

8. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Hold down”">

9. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.8 s after click “Hold down”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 1.3 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.3 s after click “Hold down”">

12. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Hold down”">

13. 👁 watched, 1.9 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.9 s after click “Hold down”">

14. 👁 watched, 2.2 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.2 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “Play a timed key sequence” in “Tool to run”">

18. after: type “ctrl down, v down, wait 2000, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl down, v down, wait 2000, v up, ctr…” into “Steps, such as: ctrl down, v down, wait…”">

19. 👁 watched, 0.3 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.3 s after click “Run tool”">

20. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Run tool”">

21. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.8 s after click “Run tool”">

22. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Run tool”">

23. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.3 s after click “Run tool”">

24. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.6 s after click “Run tool”">

25. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.8 s after click “Run tool”">

26. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.1 s after click “Run tool”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.5 s after click “Run tool”">

29. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 0.6 s after click “Run tool”">

30. 👁 watched, 0.9 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.9 s after click “Run tool”">

31. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.1 s after click “Run tool”">

32. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.3 s after click “Run tool”">

33. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Run tool”">

34. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.8 s after click “Run tool”">

35. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.1 s after click “Run tool”">

36. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.3 s after click “Run tool”">

37. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2.6 s after click “Run tool”">

38. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 2.9 s after click “Run tool”">

39. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 3.1 s after click “Run tool”">

40. 👁 watched, 3.3 s after click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 3.3 s after click “Run tool”">

41. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 3.6 s after click “Run tool”">

42. 👁 watched, 3.8 s after click “Run tool”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 3.8 s after click “Run tool”">

43. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 4.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a longer delay keeps the history hidden for longer: the final screen">
