# SearchHistory · clicking another window cancels the search

✅ **Holds.** With the picker open showing "apricot" in its search box and "No matches", clicking the text editor's text box closed the picker within a second. The editor's text box stays empty, so nothing was pasted. Its caret blinks in the box, so the clicked window kept the focus.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: clicking another window cancels the search
When the user starts a search, types "apricot" and clicks the text box of the other app
Then the picker closes, nothing is pasted, and the clicked window keeps the focus
```

**Test data**

- typed “banana” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “apricot” into “Text field of Shapeshifter”
- chose “Click the text editor's text box” in “Tool to run”
- "banana" copied with the Copy text tool, so the history had an item

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “banana” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “banana” into “Text”">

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

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: type “apricot” into “Text field of Shapeshifter”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “apricot” into “Text field of Shapeshifter”">

13. after: click “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Text field of Avalonia Application”">

14. after: wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1.5 s">

15. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Click the text editor's text box” in “Tool to run”">

16. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Run tool”">

17. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Run tool”">

18. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Run tool”">

19. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="clicking another window cancels the search: the final screen">
