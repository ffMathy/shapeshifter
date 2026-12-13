# SearchHistory · clicking another window cancels the search

✅ **Holds.** After typing "apricot" into the search box and clicking the other app's text box, the Shapeshifter picker closed. The target text box stayed empty: no "banana" or "apricot" was pasted. Tapping x then put "x" in that text box, so the clicked window kept the focus.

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
- typed “x” into “Keys to hold, such as ctrl+v”
- copied "banana" with the desktop tool so the history had an item to search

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

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: type “apricot” into “Text field of Shapeshifter”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “apricot” into “Text field of Shapeshifter”">

12. after: click “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Text field of Avalonia Application”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Click the text editor's text box” in “Tool to run”">

15. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Run tool”">

16. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Run tool”">

17. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Run tool”">

18. 👁 watched, type “x” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, type “x” into “Keys to hold, such as ctrl+v”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="clicking another window cancels the search: the final screen">
