# SearchBar · nothing matches

✅ **Holds.** After typing the query "zqxwv" (which matches nothing in the history), the history pane shows "No matches" (bold) and "Nothing you copied contains “zqxwv”.", with no "History" heading or count. The actions pane ("Actions", "→ to choose") is still on the right, so the picker keeps its width. Above "Actions" is an empty preview card with grey shading at its bottom and a small text icon.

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

- typed “Grocery list: apples, bread” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “z” into “Keys to hold, such as ctrl+v”
- typed “zqxwv” into “Text field of Shapeshifter”
- a copied text "Grocery list: apples, bread" in the history, made with the Copy text tool

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Grocery list: apples, bread” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Grocery list: apples, bread” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “s” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. after: type “z” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “z” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: type “zqxwv” into “Text field of Shapeshifter”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “zqxwv” into “Text field of Shapeshifter”">

**The screen it ended on**, after: type “zqxwv” into “Text field of Shapeshifter”

<img src="final.png" width="512" alt="nothing matches: the final screen">
