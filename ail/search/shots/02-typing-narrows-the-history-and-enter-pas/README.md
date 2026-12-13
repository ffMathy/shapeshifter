# SearchHistory · typing narrows the history, and Enter pastes into the app the user came from

✅ **Holds.** After the query "fig" was typed into Shapeshifter's search box, the editor's text box stayed empty. After the Enter tap, the picker window is gone from the desktop. The Shapeshifter E2E Target window is active again, with its frame highlighted and the caret in its text box. The text box holds "fig" exactly once, and it stayed that way over 2 s of watching.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: typing narrows the history, and Enter pastes into the app the user came from
Given "plum", "fig" and "lime" were copied
When the user starts a search and types "fig"
Then nothing reaches the text box while typing
When the user taps Enter
Then the picker closes, the other app has the focus again, and "fig" is pasted, once
```

**Test data**

- typed “plum” into “Text”
- typed “fig” into “Text”
- typed “lime” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “fig” into “Text field of Shapeshifter”
- typed “enter” into “Keys to hold, such as ctrl+v”
- "plum", "fig" and "lime" copied in that order with the Copy text tool

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “plum” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “plum” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “fig” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “fig” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “lime” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “lime” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Click the text editor's text box” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “s” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: type “fig” into “Text field of Shapeshifter”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “fig” into “Text field of Shapeshifter”">

18. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “enter” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Tap”">

20. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Tap”">

21. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Tap”">

22. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="typing narrows the history, and Enter pastes into the app the user came from: the final screen">
