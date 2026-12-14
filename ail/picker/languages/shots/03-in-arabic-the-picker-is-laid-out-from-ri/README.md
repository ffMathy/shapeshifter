# Languages · in Arabic the picker is laid out from right to left

✅ **Holds.** With SHAPESHIFTER_LANGUAGE=ar, the picker's footer had the "Ctrl" key cap as the rightmost item of its first row, so it starts on the right. Restarted with "de", the footer starts at its left edge with the "Strg" cap followed by "Loslassen zum Einfügen", then "Leertaste Offen halten", read left to right.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: in Arabic the picker is laid out from right to left
Given Shapeshifter was started with SHAPESHIFTER_LANGUAGE set to "ar"
When the user holds Ctrl+V until the picker appears
Then the footer starts on the right with "Ctrl"
And in German, by contrast, it starts on the left with "Strg"
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “ar” into “Display language, such as de (empty: th…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “de” into “Display language, such as de (empty: th…”

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “ar” into “Display language, such as de (empty: th…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ar” into “Display language, such as de (empty: th…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 2 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 2 s">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. after: click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Hold down”">

8. after: click “Let go”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Let go”">

9. after: type “de” into “Display language, such as de (empty: th…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “de” into “Display language, such as de (empty: th…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="in Arabic the picker is laid out from right to left: the final screen">
