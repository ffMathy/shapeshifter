# SearchBar · the results

✅ **Holds.** With the query "blu" the history pane lists only "Blueberry pancakes recipe". It is highlighted as the chosen row, and the count reads "1 item". Beside it, the preview shows "Blueberry pancakes recipe" with "25 characters", and the Actions are that text's actions: Paste (checked), Paste as file, Upload and paste link, Search the web, Pin to clipboard.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the results
When the query matches one item
Then the history pane lists only it, chosen, and its count reads "1 item"
And the preview and the actions beside it are those of the chosen result
```

**Test data**

- typed “Blueberry pancakes recipe” into “Text”
- typed “Meeting notes for Monday” into “Text”
- typed “Invoice 4471 for March” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “blueberry” into “Text field of Shapeshifter”
- typed “b” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl up, wait 50, v up, wait 200, b dow…” into “Steps, such as: ctrl down, v down, wait…”
- three copied texts in the history: "Blueberry pancakes recipe", "Meeting notes for Monday", "Invoice 4471 for March"
- picker opened by holding ctrl+v, search started with S, query "blu" typed

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Blueberry pancakes recipe” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Blueberry pancakes recipe” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “Meeting notes for Monday” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Meeting notes for Monday” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Invoice 4471 for March” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Invoice 4471 for March” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “s” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: wait 1 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1 s">

13. after: type “b” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “b” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Play a timed key sequence” in “Tool to run”">

16. after: type “ctrl up, wait 50, v up, wait 200, b dow…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl up, wait 50, v up, wait 200, b dow…” into “Steps, such as: ctrl down, v down, wait…”">

17. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Run tool”">

18. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Run tool”">

19. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the results: the final screen">
