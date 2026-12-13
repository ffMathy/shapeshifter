# ChangeSettings · Items to remember limits how much is kept

✅ **Holds.** With Items to remember set to 1, I copied "dropped" and then "kept". Holding Ctrl+V showed a history with only one item, "kept": "dropped" was no longer in it. After pressing V again and letting go of Ctrl, the target text box reads "kept", not "dropped".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Items to remember limits how much is kept
Given the user types 1 as the number of items to remember
And "dropped" and then "kept" were copied
When the user holds Ctrl and V until the history appears, presses V again and lets go of Ctrl
Then "kept" is pasted, not "dropped", which is no longer in the history
```

**Test data**

- typed “1” into “Text field of Shapeshifter”
- typed “dropped” into “Text”
- typed “kept” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- Items to remember set to 1 in Settings
- copied "dropped" and then "kept" with the Copy text tool

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: type “1” into “Text field of Shapeshifter”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “1” into “Text field of Shapeshifter”">

4. after: press Tab on “Text field of Shapeshifter”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press Tab on “Text field of Shapeshifter”">

5. after: click<br>
   <img src="step-05.png" width="512" alt="step 5: after: click">

6. after: type “dropped” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “dropped” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “kept” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “kept” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Text field of Avalonia Application”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “v” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Let go”">

19. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Let go”">

20. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Let go”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Let go”">

24. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Let go”">

25. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Let go”">

26. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Items to remember limits how much is kept: the final screen">
