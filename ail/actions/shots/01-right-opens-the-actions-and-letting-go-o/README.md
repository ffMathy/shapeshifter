# Actions · Right opens the actions, and letting go of Ctrl runs the chosen one

✅ **Holds.** After letting go of Ctrl the picker is gone and the target's text box is still empty, so nothing was typed. Reading the clipboard reports formats TARGETS/MULTIPLE/text/uri-list and the file "Text 2026-12-13 18.56.48.txt" with contents "memo", which matches "Text &lt;date&gt; &lt;time&gt;.txt" containing "memo".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Right opens the actions, and letting go of Ctrl runs the chosen one
Given "memo" was copied
When the user holds Ctrl+V until the picker appears, taps Right and Down
And lets go of Ctrl
Then the picker closes, nothing is typed into the text box
And the clipboard holds a file "Text <date> <time>.txt" that contains "memo"
```

**Test data**

- typed “memo” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- the text "memo" copied to the clipboard with the Copy text tool

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “memo” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “memo” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.6 s after click “Hold down”">

7. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after click “Hold down”">

8. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Hold down”">

9. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “right” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “down” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Let go”">

16. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Let go”">

17. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Let go”">

18. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Let go”">

19. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after click “Let go”">

20. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.1 s after click “Let go”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.6 s after click “Let go”">

24. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Let go”">

25. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Let go”">

26. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Let go”">

27. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.5 s after click “Let go”">

28. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after click “Let go”">

29. after: click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Let go”">

30. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-30.png" width="512" alt="step 30: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Right opens the actions, and letting go of Ctrl runs the chosen one: the final screen">
