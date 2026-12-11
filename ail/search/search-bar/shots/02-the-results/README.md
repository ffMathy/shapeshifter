# SearchBar · the results

✅ **Holds.** After typing "zebra" in the search box, the history pane lists only "zebra unique phrase", highlighted as the chosen row, and its count reads "1 item". The preview beside it shows "zebra unique phrase" with "19 characters". The Actions list (Paste, Paste as file, Upload and paste link, Search the web, Pin to clipboard) is the one for that text item.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the results
When the query matches one item
Then the history pane lists only it, chosen, and its count reads "1 item"
And the preview and the actions beside it are those of the chosen result
```

**Test data**

- typed “zebra unique phrase” into “Text”
- typed “apple pie recipe” into “Text”
- typed “banana split dessert” into “Text”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “zebra” into “Text field of Shapeshifter”
- clipboard history of three copied texts: "zebra unique phrase", "apple pie recipe", "banana split dessert"
- picker opened by holding Ctrl+V; search started with S; query "zebra"

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “zebra unique phrase” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “zebra unique phrase” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “apple pie recipe” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “apple pie recipe” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “banana split dessert” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “banana split dessert” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “v” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “Tap”">

14. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Tap”">

15. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after click “Tap”">

16. 👁 watched, click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, click “Let go”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Hold down”">

19. 👁 watched, 2.2 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.2 s after click “Hold down”">

20. 👁 watched, click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, click “Let go”">

21. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Let go”">

22. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Let go”">

23. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.6 s after click “Let go”">

24. after: click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Hold down”">

25. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “s” into “Keys to hold, such as ctrl+v”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: type “zebra” into “Text field of Shapeshifter”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “zebra” into “Text field of Shapeshifter”">

**The screen it ended on**, after: wait 0.8 s

<img src="final.png" width="512" alt="the results: the final screen">
