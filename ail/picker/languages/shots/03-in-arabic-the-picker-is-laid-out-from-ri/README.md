# Languages · in Arabic the picker is laid out from right to left

✅ **Holds.** With SHAPESHIFTER_LANGUAGE="ar", the picker's footer was mirrored. Its first row started at the far right with the "Ctrl" key cap, followed by the space hint, and the V/↑↓ hints sat on the left (seen while holding Ctrl+V in step 9). After restarting with "de" and holding Ctrl+V, the footer starts on the left with the "Strg" cap and "Loslassen zum Einfügen", followed by "Leertaste – Offen halten" to its right.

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

- chose “Start Shapeshifter again” in “Tool to run”
- typed “ar” into “Display language, such as de (empty: th…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “de” into “Display language, such as de (empty: th…”

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again” in “Tool to run”">

3. after: type “ar” into “Display language, such as de (empty: th…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ar” into “Display language, such as de (empty: th…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after click “Hold down”">

8. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: click “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Text field of Avalonia Application”">

12. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.9 s after click “Hold down”">

13. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Hold down”">

14. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.3 s after click “Hold down”">

15. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3.1 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “de” into “Display language, such as de (empty: th…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “de” into “Display language, such as de (empty: th…”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 2 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 2 s">

21. after: click “Text field of Avalonia Application”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Text field of Avalonia Application”">

22. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.8 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.3 s after click “Hold down”">

25. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="in Arabic the picker is laid out from right to left: the final screen">
