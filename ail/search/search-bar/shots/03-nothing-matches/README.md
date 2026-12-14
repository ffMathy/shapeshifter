# SearchBar · nothing matches

✅ **Holds.** After typing "zqx" in the search, the history pane shows "No matches" and "Nothing you copied contains “zqx”." with no "History" heading or count. The "Actions" pane stays on the right and the picker keeps its width (210–814 px, as before the search). The preview above "Actions" is an empty card with grey shading at its bottom and a small text icon.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: nothing matches
When the query matches nothing
Then the history pane shows "No matches" and "Nothing you copied contains “…”." in place of the list, without the "History" heading or the count
And the actions pane keeps its place, so the picker keeps its width
And the preview above "Actions" is an empty card, grey shading at its bottom, with a small text icon
```

**Test data**

- typed “hello world” into “Text”
- typed “ctrl+shift” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, shift down, v down, wait 100…” into “Steps, such as: ctrl down, v down, wait…”
- typed “ctrl down, v down, wait 1200, s down, s…” into “Steps, such as: ctrl down, v down, wait…”
- copied "hello world" from the E2E Target window, so the history has one item
- opened the picker with ctrl+v held, pressed S, and typed the query "zqx"

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “hello world” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “hello world” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “v” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Tap”">

10. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Tap”">

11. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Tap”">

12. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Tap”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Play a timed key sequence” in “Tool to run”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “ctrl down, shift down, v down, wait 100…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl down, shift down, v down, wait 100…” into “Steps, such as: ctrl down, v down, wait…”">

19. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Run tool”">

20. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Run tool”">

21. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Run tool”">

22. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Run tool”">

23. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.6 s after click “Run tool”">

24. 👁 watched, type “ctrl down, v down, wait 1200, s down, s…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, type “ctrl down, v down, wait 1200, s down, s…” into “Steps, such as: ctrl down, v down, wait…”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Run tool”">

27. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.3 s after click “Run tool”">

28. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.8 s after click “Run tool”">

29. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.5 s after click “Run tool”">

30. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3.1 s after click “Run tool”">

31. 👁 watched, 3.7 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3.7 s after click “Run tool”">

32. 👁 watched, 4.3 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 4.3 s after click “Run tool”">

33. 👁 watched, 4.9 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 4.9 s after click “Run tool”">

34. 👁 watched, 5.5 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 5.5 s after click “Run tool”">

35. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 6 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="nothing matches: the final screen">
