# Languages · in Arabic the picker is laid out from right to left

✅ **Holds.** With SHAPESHIFTER_LANGUAGE=ar, holding Ctrl+V opened the picker, and its footer started on the right with the "Ctrl" key cap (mirrored layout). After restarting with "de" and holding Ctrl+V again, the footer's first row starts on the left with "Strg" ("Loslassen zum Einfügen"), followed by "Leertaste Offen halten" to its right.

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
- Shapeshifter restarted with display language ar, then again with de; nothing copied

**Steps** (16)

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

9. 👁 watched, click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, click “Let go”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “de” into “Display language, such as de (empty: th…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “de” into “Display language, such as de (empty: th…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.8 s after click “Hold down”">

14. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Hold down”">

15. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.3 s after click “Hold down”">

16. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="in Arabic the picker is laid out from right to left: the final screen">
