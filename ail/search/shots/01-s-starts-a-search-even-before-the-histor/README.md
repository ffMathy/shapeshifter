# SearchHistory · S starts a search, even before the history appears

✅ **Holds.** After holding Ctrl+V and tapping S at once, the Shapeshifter picker appeared with an empty search box showing the placeholder "Search everything you copied". The picker has the keyboard focus: a tapped "x" went into the search box, not the editor, and Backspace cleared it again. The other app's text box shows no "s".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: S starts a search, even before the history appears
Given "pear" was copied
And a text box in another app has the focus
When the user holds Ctrl and V, taps S at once and lets go of V and Ctrl
Then the picker appears with an empty search box showing "Search everything you copied"
And the picker has the keyboard focus
And no "s" reaches the text box
```

**Test data**

- typed “pear” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, v down, s down, wait 50, s u…” into “Steps, such as: ctrl down, v down, wait…”
- typed “x” into “Keys to hold, such as ctrl+v”
- typed “backspace” into “Keys to hold, such as ctrl+v”
- the text "pear" copied from the Shapeshifter E2E Target window

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “pear” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “pear” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Click the text editor's text box” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. after: click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Hold down”">

8. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “escape” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Play a timed key sequence” in “Tool to run”">

14. after: type “ctrl down, v down, s down, wait 50, s u…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl down, v down, s down, wait 50, s u…” into “Steps, such as: ctrl down, v down, wait…”">

15. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Run tool”">

16. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Run tool”">

17. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Run tool”">

18. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Run tool”">

19. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.6 s after click “Run tool”">

20. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.1 s after click “Run tool”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: type “x” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “x” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.6 s after click “Tap”">

24. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Tap”">

25. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Tap”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: type “backspace” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “backspace” into “Keys to hold, such as ctrl+v”">

28. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.6 s after click “Tap”">

29. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after click “Tap”">

30. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="S starts a search, even before the history appears: the final screen">
