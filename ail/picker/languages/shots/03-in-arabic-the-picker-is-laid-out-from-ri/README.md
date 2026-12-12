# Languages · in Arabic the picker is laid out from right to left

✅ **Holds.** Started with SHAPESHIFTER_LANGUAGE=ar, holding Ctrl+V opened the picker with a mirrored footer whose first item, at the right, was the "Ctrl" cap. Restarted with "de", the footer now starts at the left with "Strg" ("Strg Loslassen zum Einfügen", then "Leertaste Offen halten"), reading left to right.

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

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “ar” into “Display language, such as de (empty: th…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ar” into “Display language, such as de (empty: th…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Hold down”">

9. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Hold down”">

10. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Hold down”">

11. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “de” into “Display language, such as de (empty: th…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “de” into “Display language, such as de (empty: th…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Hold down”">

17. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Hold down”">

18. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Hold down”">

19. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “Hold down”">

20. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.5 s after click “Hold down”">

21. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="in Arabic the picker is laid out from right to left: the final screen">
