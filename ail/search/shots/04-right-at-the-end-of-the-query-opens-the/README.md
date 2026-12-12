# SearchHistory · Right at the end of the query opens the actions

✅ **Holds.** I searched "memo" in the picker, then tapped Right, which opened the actions with "Paste" chosen, and Down, which chose "Paste as file". After Enter the picker closed. Reading the clipboard shows formats "TARGETS MULTIPLE text/uri-list", a file "Text 2026-12-12 06.08.56.txt" (7 bytes, likely "memo" plus a UTF-8 byte-order mark) and "Contents: memo". So the clipboard holds a .txt file containing "memo".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Right at the end of the query opens the actions
Given "memo" was copied
When the user searches for "memo", taps Right, Down and Enter
Then the second action, "Paste as file", runs: the clipboard holds a .txt file containing "memo"
```

**Test data**

- typed “memo” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “memo” into “Text field of Shapeshifter”
- typed “Right” into “Keys to hold, such as ctrl+v”
- typed “Down” into “Keys to hold, such as ctrl+v”
- typed “Enter” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- "memo" copied as text through the desktop tools before the search

**Steps** (20)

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

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “s” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Let go”">

10. after: type “memo” into “Text field of Shapeshifter”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “memo” into “Text field of Shapeshifter”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: type “memo” into “Text field of Shapeshifter”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “memo” into “Text field of Shapeshifter”">

14. after: type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Right” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “Down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “Down” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “Enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “Enter” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Right at the end of the query opens the actions: the final screen">
